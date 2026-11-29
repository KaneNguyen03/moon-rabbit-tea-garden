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


def frame(ring=3, band=0, second=False, half=False, radius=RADIUS):
    c = SIZE // 2
    rows = []
    for y in range(SIZE):
        row = []
        for x in range(SIZE):
            d = max(abs(x - c), abs(y - c))
            depth = radius - d
            if depth < 0:
                row.append(CLEAR)
            elif depth < ring and not (half and x < c):
                row.append(INK)
            elif ring <= depth < ring + band:
                row.append(LIGHT)
            elif second and ring + 2 <= depth < ring + 4:
                row.append(INK)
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

    def test_rabbit_b_is_the_reference_and_passes_at_3_px(self):
        m = do_net.measure(do_net.read_png(RABBIT_B), 1.0)
        self.assertTrue(m["passed"], m["reasons"])
        self.assertEqual(m["line_px_at_448"], 3.0)
        self.assertGreater(m["coverage"], 0.95)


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
