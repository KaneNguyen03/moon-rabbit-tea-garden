from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

import sys
sys.path.insert(0, str(Path(__file__).parent))
from prep import BG, place

ROOT = Path(__file__).resolve().parent.parent
PHA1 = ROOT.parent
RABBIT = PHA1.parent / "10-tho-dep" / "sach_B72003_74001_cut.png"
W, H, FOOT, RH = 832, 640, 600, 400


def cup():
    src = np.array(Image.open(ROOT / "inputs" / "B_teapot_cup_95002_512x640.png").convert("RGB"), np.float32)[530:610, 358:445]
    d = np.sqrt(((src - np.array(BG, np.float32)) ** 2).sum(-1))
    m = ndimage.binary_fill_holes(ndimage.binary_opening(d > 30, iterations=1))
    a = ndimage.gaussian_filter(m.astype(np.float32), 0.7) * 255
    img = Image.fromarray(np.dstack([src, a]).clip(0, 255).astype(np.uint8), "RGBA")
    return img.crop(img.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox())


def main():
    canvas = place(Image.open(RABBIT).convert("RGBA"), W, H, RH, FOOT, 215).convert("RGBA")
    st = Image.open(PHA1 / "pick" / "prop_am-tra.png").convert("RGBA")
    k = RH / 448
    st = st.resize((round(st.width * k), round(st.height * k)), Image.LANCZOS)
    canvas.alpha_composite(st, (600 - st.width // 2, FOOT - st.height))
    c = cup()
    canvas.alpha_composite(c, (395 - c.width // 2, FOOT - c.height))
    out = ROOT / "inputs" / "B_tram-am-tra_832x640.png"
    canvas.convert("RGB").save(out)
    print(out, st.size, c.size)


main()
