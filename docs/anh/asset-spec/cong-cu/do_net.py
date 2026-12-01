import argparse
import json
import struct
import sys
import zlib
from pathlib import Path

DENSITY = 448
INK = (126, 63, 60)
MIN_PX = 2.5
MAX_PX = 4.5
MIN_COVERAGE = 0.6
HEIGHT_SLACK = 4
OPAQUE = 64
PROFILE = 24
START_WINDOW = 4
MAX_RUN = 15
MIN_SPAN = 30
HALO_LIGHTER = 1.12
BAND = 3
MAX_HALO = 0.3


class PngError(ValueError):
    pass


def read_png(path):
    data = Path(path).read_bytes()
    if data[:8] != b"\x89PNG\r\n\x1a\n":
        raise PngError(f"{path}: not a PNG")
    pos = 8
    idat = []
    width = height = None
    while pos < len(data):
        length, kind = struct.unpack(">I4s", data[pos:pos + 8])
        body = data[pos + 8:pos + 8 + length]
        pos += 12 + length
        if kind == b"IHDR":
            width, height, depth, color, _, _, interlace = struct.unpack(">IIBBBBB", body)
            if depth != 8 or color not in (2, 6) or interlace:
                raise PngError(f"{path}: needs 8-bit RGB or RGBA, not interlaced")
            channels = 4 if color == 6 else 3
        elif kind == b"IDAT":
            idat.append(body)
        elif kind == b"IEND":
            break
    if width is None:
        raise PngError(f"{path}: no IHDR")
    raw = zlib.decompress(b"".join(idat))
    stride = width * channels
    rows = []
    prev = bytearray(stride)
    i = 0
    for _ in range(height):
        kind = raw[i]
        line = bytearray(raw[i + 1:i + 1 + stride])
        i += 1 + stride
        unfilter(kind, line, prev, channels)
        rows.append(line)
        prev = line
    pixels = []
    for line in rows:
        if channels == 4:
            pixels.append([tuple(line[x:x + 4]) for x in range(0, stride, 4)])
        else:
            pixels.append([tuple(line[x:x + 3]) + (255,) for x in range(0, stride, 3)])
    return pixels


def unfilter(kind, line, prev, bpp):
    n = len(line)
    if kind == 0:
        return
    if kind == 1:
        for x in range(bpp, n):
            line[x] = (line[x] + line[x - bpp]) & 255
    elif kind == 2:
        for x in range(n):
            line[x] = (line[x] + prev[x]) & 255
    elif kind == 3:
        for x in range(n):
            left = line[x - bpp] if x >= bpp else 0
            line[x] = (line[x] + ((left + prev[x]) >> 1)) & 255
    elif kind == 4:
        for x in range(n):
            a = line[x - bpp] if x >= bpp else 0
            b = prev[x]
            c = prev[x - bpp] if x >= bpp else 0
            p = a + b - c
            pa, pb, pc = abs(p - a), abs(p - b), abs(p - c)
            pred = a if pa <= pb and pa <= pc else (b if pb <= pc else c)
            line[x] = (line[x] + pred) & 255
    else:
        raise PngError(f"unknown PNG filter {kind}")


def write_png(path, pixels):
    height = len(pixels)
    width = len(pixels[0])
    raw = bytearray()
    for row in pixels:
        raw.append(0)
        for px in row:
            raw.extend(px)

    def chunk(kind, body):
        return struct.pack(">I", len(body)) + kind + body + struct.pack(">I", zlib.crc32(kind + body) & 0xFFFFFFFF)

    Path(path).write_bytes(b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(bytes(raw), 6)) + chunk(b"IEND", b""))


def lum(px):
    return 0.299 * px[0] + 0.587 * px[1] + 0.114 * px[2]


def is_line(px, ref):
    r, g, b, a = px
    if a <= OPAQUE:
        return False
    if (r - INK[0]) ** 2 + (g - INK[1]) ** 2 + (b - INK[2]) ** 2 < 75 ** 2:
        return True
    return r - g >= 35 and r - b >= 5 and lum(px) < 0.75 * ref


def scan(line):
    opaque = [i for i, px in enumerate(line) if px[3] > OPAQUE]
    if len(opaque) < MIN_SPAN:
        return []
    found = []
    for start, step in ((opaque[0], 1), (opaque[-1], -1)):
        prof = []
        p = start
        while len(prof) < PROFILE and 0 <= p < len(line) and line[p][3] > OPAQUE:
            prof.append(line[p])
            p += step
        if len(prof) < PROFILE:
            found.append(None)
            continue
        inner = sorted(lum(px) for px in prof[14:])
        ref = inner[len(inner) // 2]
        marks = [is_line(px, ref) for px in prof]
        first = next((i for i in range(START_WINDOW) if marks[i]), None)
        if first is None:
            found.append((0, False))
            continue
        run = 0
        i = first
        while i < len(marks) and marks[i]:
            run += 1
            i += 1
        after = prof[i:i + BAND]
        light_band = sum(lum(px) > HALO_LIGHTER * ref for px in after) >= 2
        double = any(marks[i + 1:i + 1 + BAND * 2])
        halo = any(lum(px) > HALO_LIGHTER * ref for px in prof[:first]) or light_band or double
        found.append((run, halo))
    return found


def measure(pixels, rabbits):
    rows = pixels
    cols = [list(c) for c in zip(*pixels)]
    runs = []
    scans = 0
    halos = 0
    thick = 0
    for line in rows + cols:
        for r in scan(line):
            if r is None:
                continue
            scans += 1
            run, halo = r
            if run > MAX_RUN:
                thick += 1
            elif run:
                runs.append(run)
                halos += halo
    ys = [y for y, row in enumerate(pixels) if any(px[3] > OPAQUE for px in row)]
    height = ys[-1] - ys[0] + 1 if ys else 0
    target = round(rabbits * DENSITY)
    runs.sort()
    median = runs[len(runs) // 2] if runs else 0.0
    width = median * target / height if height else 0.0
    coverage = len(runs) / scans if scans else 0.0
    halo_share = halos / len(runs) if runs else 0.0
    reasons = []
    if thick > len(runs):
        reasons.append(f"outline wider than {MAX_RUN} px on {thick / scans:.1%} of the outline (thick sticker border)")
    if width < MIN_PX and not thick > len(runs):
        reasons.append(f"line {width:.2f} px < {MIN_PX}")
    if width > MAX_PX:
        reasons.append(f"line {width:.2f} px > {MAX_PX}")
    if coverage < MIN_COVERAGE:
        reasons.append(f"outline coverage {coverage:.0%} < {MIN_COVERAGE:.0%}")
    if halo_share > MAX_HALO:
        reasons.append(f"light band or second line beside the outline on {halo_share:.1%} of it > {MAX_HALO:.0%} (sticker border)")
    if height < target - HEIGHT_SLACK:
        reasons.append(f"height {height} px < {target} px ({rabbits} rabbit x {DENSITY})")
    return {
        "line_px_at_448": round(width, 2),
        "line_px_measured": median,
        "coverage": round(coverage, 3),
        "halo": round(halo_share, 3),
        "height": height,
        "target_height": target,
        "passed": not reasons,
        "reasons": reasons,
    }


def main(argv=None):
    ap = argparse.ArgumentParser(description="Line test for 2.5D art (art bible items 9 and 21): outer line 2.5-4.5 px at 448 px per rabbit height, around at least 60%% of the outline, no light band or doubled line beside it, image at full source height.")
    ap.add_argument("png", nargs="+", type=Path)
    ap.add_argument("--rabbits", type=float, required=True, help="object height in rabbit heights, from the asset spec (1.0 = 448 px)")
    ap.add_argument("--json", action="store_true")
    args = ap.parse_args(argv)
    failed = False
    out = {}
    for path in args.png:
        try:
            m = measure(read_png(path), args.rabbits)
        except (PngError, zlib.error, OSError) as e:
            print(f"ERROR {path}: {e}", file=sys.stderr)
            return 2
        out[str(path)] = m
        failed |= not m["passed"]
        if not args.json:
            verdict = "PASS" if m["passed"] else "FAIL"
            print(f"{verdict} {path}: line {m['line_px_at_448']} px at 448, coverage {m['coverage']:.0%}, rim {m['halo']:.1%}, height {m['height']}/{m['target_height']}" + ("" if m["passed"] else " - " + "; ".join(m["reasons"])))
    if args.json:
        print(json.dumps(out, indent=2))
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
