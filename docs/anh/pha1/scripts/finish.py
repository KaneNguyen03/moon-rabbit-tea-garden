import sys
from pathlib import Path

from PIL import Image

sys.path.insert(0, str(Path(__file__).parent))
import process as P

ROOT = Path(__file__).resolve().parent.parent


def target(rabbits):
    return (round(rabbits * P.DENSITY) + 3) // 4 * 4


def finish(raw, rabbits):
    cut = raw.with_name(raw.stem + "_cut.png")
    c = P.clean(Image.open(raw), Image.open(cut))
    out, under = P.to_height(P.bleed(c), target(rabbits))
    dst = raw.with_name(raw.stem + "_src.png")
    out.save(dst)
    return dst, out.size, under


if __name__ == "__main__":
    rabbits = float(sys.argv[1])
    for p in sys.argv[2:]:
        dst, size, under = finish(Path(p), rabbits)
        print(dst.name, size, "UNDER HEIGHT" if under else "")
