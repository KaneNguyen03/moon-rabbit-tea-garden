import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import den_roi
from do_net import read_png


def alphas(pixels):
    return [[px[3] for px in row] for row in pixels]


class CommittedPictures(unittest.TestCase):
    def test_they_are_what_the_script_draws(self):
        for name, size, alpha in ((den_roi.LIGHT_NAME, den_roi.LIGHT_SIZE, den_roi.light_alpha), (den_roi.RING_NAME, den_roi.RING_SIZE, den_roi.ring_alpha)):
            kept = [[tuple(px) for px in row] for row in read_png(den_roi.OUT / name)]
            self.assertEqual(kept, den_roi.paint(size, alpha), name)

    def test_the_light_is_clear_in_the_middle_and_solid_on_every_edge(self):
        a = alphas(read_png(den_roi.OUT / den_roi.LIGHT_NAME))
        n = len(a)
        self.assertEqual(a[n // 2][n // 2], 0)
        edge = a[0] + a[-1] + [row[0] for row in a] + [row[-1] for row in a]
        self.assertEqual(set(edge), {255})

    def test_the_ring_leaves_its_middle_and_every_edge_empty(self):
        a = alphas(read_png(den_roi.OUT / den_roi.RING_NAME))
        n = len(a)
        self.assertEqual(a[n // 2][n // 2], 0)
        self.assertEqual(max(a[n // 2]), 255)
        edge = a[0] + a[-1] + [row[0] for row in a] + [row[-1] for row in a]
        self.assertEqual(set(edge), {0})


if __name__ == "__main__":
    unittest.main()
