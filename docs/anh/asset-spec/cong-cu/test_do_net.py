import contextlib
import io
import struct
import sys
import tempfile
import unittest
import zlib
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import do_net

INK = (126, 63, 60, 255)
FILL = (120, 160, 150, 255)
LIGHT = (245, 240, 235, 255)
CLEAR = (0, 0, 0, 0)
SIZE = 160
RADIUS = 70
RABBITS = (2 * RADIUS + 1) / do_net.DENSITY
RABBIT_B = HERE.parent / "_chuan" / "tho-b-448.png"
PHA0 = HERE.parents[1] / "pha0"
PALE_FILL = (200, 220, 210, 255)
WARM_LINE = (190, 110, 100, 255)


def frame(ring=3, band=0, second=False, half=False, radius=RADIUS, outer=0, ink=INK, fill=FILL):
    c = SIZE // 2
    rows = []
    for y in range(SIZE):
        row = []
        for x in range(SIZE):
            d = max(abs(x - c), abs(y - c))
            depth = radius - d
            if depth < 0:
                row.append(CLEAR)
            elif depth < outer:
                row.append(LIGHT)
            elif depth < outer + ring and not (half and x < c):
                row.append(ink)
            elif outer + ring <= depth < outer + ring + band:
                row.append(LIGHT)
            elif second and outer + ring + 2 <= depth < outer + ring + 4:
                row.append(ink)
            else:
                row.append(fill)
        rows.append(row)
    return rows


def sided(ink_share, band_share, ring=3, band=3):
    c = SIZE // 2
    perimeter = 4.0

    def position(x, y):
        dx, dy = x - c, y - c
        if abs(dx) >= abs(dy):
            side = 0 if dx < 0 else 2
            along = (dy + RADIUS) / (2 * RADIUS)
        else:
            side = 1 if dy < 0 else 3
            along = (dx + RADIUS) / (2 * RADIUS)
        return (side + min(max(along, 0.0), 1.0)) / perimeter

    rows = []
    for y in range(SIZE):
        row = []
        for x in range(SIZE):
            depth = RADIUS - max(abs(x - c), abs(y - c))
            t = position(x, y)
            if depth < 0:
                row.append(CLEAR)
            elif depth < ring and t < ink_share:
                row.append(INK)
            elif ring <= depth < ring + band and t < band_share:
                row.append(LIGHT)
            else:
                row.append(FILL)
        rows.append(row)
    return rows


def encode(pixels, kind):
    bpp = 4
    out = bytearray()
    prev = bytearray(len(pixels[0]) * bpp)
    for row in pixels:
        line = bytearray(b for px in row for b in px)
        enc = bytearray(len(line))
        for x in range(len(line)):
            a = line[x - bpp] if x >= bpp else 0
            b = prev[x]
            cc = prev[x - bpp] if x >= bpp else 0
            if kind == 0:
                pred = 0
            elif kind == 1:
                pred = a
            elif kind == 2:
                pred = b
            elif kind == 3:
                pred = (a + b) >> 1
            else:
                p = a + b - cc
                pa, pb, pc = abs(p - a), abs(p - b), abs(p - cc)
                pred = a if pa <= pb and pa <= pc else (b if pb <= pc else cc)
            enc[x] = (line[x] - pred) & 255
        out.append(kind)
        out.extend(enc)
        prev = line

    def chunk(k, body):
        return struct.pack(">I", len(body)) + k + body + struct.pack(">I", zlib.crc32(k + body) & 0xFFFFFFFF)

    h = len(pixels)
    w = len(pixels[0])
    return b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0)) + chunk(b"IDAT", zlib.compress(bytes(out))) + chunk(b"IEND", b"")


class Png(unittest.TestCase):
    def test_every_filter_decodes_to_the_same_pixels(self):
        pixels = [[((x * 37 + y * 11) % 256, (x * 5) % 256, (y * 13) % 256, (x + y) % 256) for x in range(9)] for y in range(7)]
        with tempfile.TemporaryDirectory() as tmp:
            for kind in range(5):
                path = Path(tmp) / f"f{kind}.png"
                path.write_bytes(encode(pixels, kind))
                self.assertEqual(do_net.read_png(path), pixels, f"filter {kind}")

    def test_write_then_read_round_trips(self):
        pixels = frame()
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / "d.png"
            do_net.write_png(path, pixels)
            self.assertEqual(do_net.read_png(path), pixels)

    def test_rejects_a_file_that_is_not_png(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / "x.png"
            path.write_bytes(b"not a png")
            with self.assertRaises(do_net.PngError):
                do_net.read_png(path)


class Measure(unittest.TestCase):
    def test_thin_full_ring_passes_at_its_width(self):
        m = do_net.measure(frame(ring=3), RABBITS)
        self.assertTrue(m["passed"], m["reasons"])
        self.assertAlmostEqual(m["line_px_at_448"], 3, delta=0.5)
        self.assertGreater(m["coverage"], 0.9)

    def test_no_line_fails_on_coverage(self):
        m = do_net.measure(frame(ring=0), RABBITS)
        self.assertFalse(m["passed"])
        self.assertTrue(any("coverage" in r for r in m["reasons"]))

    def test_thick_line_fails(self):
        m = do_net.measure(frame(ring=7), RABBITS)
        self.assertFalse(m["passed"])
        self.assertTrue(any("> 4.5" in r for r in m["reasons"]))

    def test_hairline_fails(self):
        m = do_net.measure(frame(ring=1), RABBITS)
        self.assertFalse(m["passed"])
        self.assertTrue(any("< 2.5" in r for r in m["reasons"]))

    def test_light_band_inside_the_line_is_a_sticker_border(self):
        m = do_net.measure(frame(ring=3, band=3), RABBITS)
        self.assertFalse(m["passed"])
        self.assertTrue(any("sticker" in r for r in m["reasons"]))

    def test_doubled_line_is_a_sticker_border(self):
        m = do_net.measure(frame(ring=3, second=True), RABBITS)
        self.assertFalse(m["passed"])
        self.assertTrue(any("sticker" in r for r in m["reasons"]))

    def test_line_on_half_the_outline_fails_on_coverage(self):
        m = do_net.measure(frame(ring=3, half=True), RABBITS)
        self.assertFalse(m["passed"])
        self.assertTrue(any("coverage" in r for r in m["reasons"]))

    def test_image_below_source_height_fails(self):
        m = do_net.measure(frame(ring=3), RABBITS * 1.2)
        self.assertFalse(m["passed"])
        self.assertTrue(any("height" in r for r in m["reasons"]))

    def test_width_is_normalised_to_448_px_per_rabbit(self):
        m = do_net.measure(frame(ring=3), RABBITS / 2)
        self.assertAlmostEqual(m["line_px_at_448"], 1.5, delta=0.3)

    def test_light_rim_outside_the_line_is_a_sticker_border(self):
        m = do_net.measure(frame(ring=3, outer=2), RABBITS)
        self.assertFalse(m["passed"])
        self.assertTrue(any("sticker" in r for r in m["reasons"]))

    def test_lighter_warm_line_is_found_by_its_hue(self):
        m = do_net.measure(frame(ring=3, ink=WARM_LINE, fill=PALE_FILL), RABBITS)
        self.assertTrue(m["passed"], m["reasons"])
        self.assertAlmostEqual(m["line_px_at_448"], 3, delta=0.5)

    def test_very_thick_outline_says_so(self):
        m = do_net.measure(frame(ring=20), RABBITS)
        self.assertFalse(m["passed"])
        self.assertTrue(any("wider than" in r for r in m["reasons"]), m["reasons"])

    def test_band_threshold_is_30_percent(self):
        below = do_net.measure(sided(1.0, 0.22), RABBITS)
        above = do_net.measure(sided(1.0, 0.38), RABBITS)
        self.assertTrue(below["passed"], below["reasons"])
        self.assertLess(below["halo"], 0.3)
        self.assertFalse(above["passed"])
        self.assertGreater(above["halo"], 0.3)
        self.assertLess(above["halo"], 0.45)

    def test_coverage_threshold_is_60_percent(self):
        below = do_net.measure(sided(0.61, 0.0), RABBITS)
        above = do_net.measure(sided(0.64, 0.0), RABBITS)
        self.assertFalse(below["passed"])
        self.assertGreater(below["coverage"], 0.55)
        self.assertLess(below["coverage"], 0.6)
        self.assertTrue(above["passed"], above["reasons"])

    def test_rabbit_b_is_the_reference_and_passes_at_3_px(self):
        m = do_net.measure(do_net.read_png(RABBIT_B), 1.0)
        self.assertTrue(m["passed"], m["reasons"])
        self.assertEqual(m["line_px_at_448"], 3.0)
        self.assertGreater(m["coverage"], 0.95)


class RealImages(unittest.TestCase):
    def gate(self, rel, rabbits):
        return do_net.measure(do_net.read_png(PHA0 / rel), rabbits)

    def test_traced_lantern_passes_just_under_the_band_limit(self):
        m = self.gate("luot2/chon/den-da_B_143001.png", 0.8)
        self.assertTrue(m["passed"], m["reasons"])
        self.assertGreater(m["halo"], 0.25)

    def test_untraced_sdxl_lantern_fails(self):
        m = self.gate("luot2/chon/den-da_A_143001.png", 0.8)
        self.assertFalse(m["passed"])

    def test_tree_with_a_pale_band_inside_the_line_fails_as_a_sticker(self):
        m = self.gate("luot2/chon/cay_B_142004.png", 3.0)
        self.assertFalse(m["passed"])
        self.assertTrue(any("sticker" in r for r in m["reasons"]), m["reasons"])

    def test_round_3_picks_pass(self):
        for rel, rabbits in (("luot3/chon/tram-am-tra_B_141003.png", 1.0), ("luot3/chon/den-da_B_143001_recolour_75003.png", 0.8), ("luot3/chon/cay_B_142109_xanh.png", 2.8)):
            m = self.gate(rel, rabbits)
            self.assertTrue(m["passed"], (rel, m["reasons"]))


class Cli(unittest.TestCase):
    def run_cli(self, *args):
        buf = io.StringIO()
        with contextlib.redirect_stdout(buf), contextlib.redirect_stderr(io.StringIO()):
            code = do_net.main(list(args))
        return code, buf.getvalue()

    def test_exit_codes(self):
        with tempfile.TemporaryDirectory() as tmp:
            good = Path(tmp) / "good.png"
            bad = Path(tmp) / "bad.png"
            junk = Path(tmp) / "junk.png"
            do_net.write_png(good, frame(ring=3))
            do_net.write_png(bad, frame(ring=8))
            junk.write_bytes(b"junk")
            r = str(RABBITS)
            self.assertEqual(self.run_cli(str(good), "--rabbits", r)[0], 0)
            code, out = self.run_cli(str(good), str(bad), "--rabbits", r)
            self.assertEqual(code, 1)
            self.assertIn("FAIL", out)
            self.assertEqual(self.run_cli(str(junk), "--rabbits", r)[0], 2)


if __name__ == "__main__":
    unittest.main()
