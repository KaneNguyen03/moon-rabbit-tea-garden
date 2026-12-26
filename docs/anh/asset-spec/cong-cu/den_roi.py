import argparse
import math
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from do_net import write_png

ROOT = Path(__file__).resolve().parents[4]
OUT = ROOT / "Assets/VuonTra/Art/Ui"
LIGHT_NAME = "huong-dan_den-roi.png"
RING_NAME = "huong-dan_vong.png"

LIGHT_SIZE = 512
LIGHT_RADIUS = 200.0
LIGHT_FEATHER = 0.4

RING_SIZE = 256
RING_RADIUS = 108.0
RING_LINE = 2.0
RING_FADE = 4.0
RING_GLOW = 0.35
RING_REACH = 16.0


def smooth(t):
    t = min(1.0, max(0.0, t))
    return t * t * (3.0 - 2.0 * t)


def light_alpha(r):
    inner = LIGHT_RADIUS * (1.0 - LIGHT_FEATHER / 2.0)
    return smooth((r - inner) / (LIGHT_RADIUS * LIGHT_FEATHER))


def ring_alpha(r):
    away = abs(r - RING_RADIUS)
    line = 1.0 - smooth((away - RING_LINE / 2.0) / RING_FADE)
    glow = RING_GLOW * (1.0 - smooth(away / RING_REACH))
    return max(line, glow)


def paint(size, alpha):
    middle = (size - 1) / 2.0
    return [[(255, 255, 255, round(255 * alpha(math.hypot(x - middle, y - middle)))) for x in range(size)] for y in range(size)]


def main(argv=None):
    ap = argparse.ArgumentParser(description="Draws the tutorial's spotlight (UI-K-18) and ring (UI-K-19) as white pictures with alpha; the game tints them.")
    ap.add_argument("--out", type=Path, default=OUT)
    args = ap.parse_args(argv)
    args.out.mkdir(parents=True, exist_ok=True)
    write_png(args.out / LIGHT_NAME, paint(LIGHT_SIZE, light_alpha))
    write_png(args.out / RING_NAME, paint(RING_SIZE, ring_alpha))
    return 0


if __name__ == "__main__":
    sys.exit(main())
