import sys
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

sys.path.insert(0, str(Path(__file__).parent))
import process as P

ROOT = Path(__file__).resolve().parent.parent


def paper_mask(rgb, alpha):
    body = ndimage.binary_opening(alpha, structure=np.ones((3, 3)), iterations=10)
    lab, n = ndimage.label(body)
    best, score = None, 9.0
    for i in range(1, n + 1):
        ys, xs = np.nonzero(lab == i)
        if ys.size < 2000:
            continue
        k = abs(np.log((np.ptp(ys) + 1) / (np.ptp(xs) + 1)))
        if k < score:
            best, score = lab == i, k
    lum = rgb @ np.array([0.299, 0.587, 0.114], np.float32)
    cap = (lum < 120) & (rgb[..., 0] - rgb[..., 2] < 25)
    m = best & ~ndimage.binary_dilation(cap, iterations=2)
    lab, n = ndimage.label(m)
    sizes = ndimage.sum(m, lab, range(1, n + 1))
    return lab == (1 + int(np.argmax(sizes)))


def crop_like(img, box, size):
    return img.crop(box).resize(size, Image.LANCZOS)


def main(seed, q, target):
    base_raw = Image.open(ROOT / "B" / "den-long" / f"den-long_B_{seed}.png").convert("RGB")
    base_cut = Image.open(ROOT / "B" / "den-long" / f"den-long_B_{seed}_cut.png").convert("RGBA")
    lit_raw = Image.open(ROOT / "B" / "den-long-sang" / f"den-long_sang_{seed}_{q}.png").convert("RGB").resize(base_raw.size, Image.LANCZOS)
    r = np.array(base_raw, np.float32)
    alpha = np.array(base_cut)[..., 3] > 128
    pb = paper_mask(r, alpha)
    lit0 = np.array(lit_raw, np.float32)
    lit_cut = Image.open(ROOT / "B" / "den-long-sang" / f"den-long_sang_{seed}_{q}_cut.png").convert("RGBA").resize(base_raw.size, Image.LANCZOS)
    pl = paper_mask(lit0, np.array(lit_cut)[..., 3] > 128)
    by, bx = np.nonzero(pb)
    ly, lx = np.nonzero(pl)
    sx = np.ptp(bx) / max(1, np.ptp(lx))
    sy = np.ptp(by) / max(1, np.ptp(ly))
    lit_reg = lit_raw.transform(lit_raw.size, Image.AFFINE, (1 / sx, 0, lx.min() - bx.min() / sx, 0, 1 / sy, ly.min() - by.min() / sy), Image.BICUBIC)
    l = np.array(lit_reg, np.float32)
    print("register scale", round(sx, 3), round(sy, 3))
    paper = ndimage.binary_erosion(pb, iterations=3)
    soft = ndimage.gaussian_filter(paper.astype(np.float32), 1.5)
    comp = np.where(soft[..., None] > 0.01, r * (1 - soft[..., None]) + l * soft[..., None], r)
    c = P.clean(Image.fromarray(comp.astype(np.uint8)), base_cut)
    c0 = P.clean(base_raw, base_cut)
    box = c0.getchannel("A").point(lambda v: 255 if v > 12 else 0).getbbox()
    h = min(target, box[3] - box[1])
    w = round((box[2] - box[0]) * h / (box[3] - box[1]))
    W, H = (w + 3) // 4 * 4, (h + 3) // 4 * 4

    def place(img):
        out = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        out.paste(crop_like(img, box, (w, h)), ((W - w) // 2, H - h))
        return out

    lit_full = place(P.bleed(c))
    glow = np.dstack([l, soft * 255]).astype(np.uint8)
    glow_img = place(Image.fromarray(glow, "RGBA"))
    out = ROOT / "B" / "den-long-sang"
    lit_full.save(out / f"den-long_sang_{seed}_{q}_full_src.png")
    glow_img.save(out / f"den-long_sang_{seed}_{q}_layer_src.png")
    print("paper px", int(paper.sum()), "canvas", (W, H))


if __name__ == "__main__":
    main(int(sys.argv[1]), int(sys.argv[2]), int(sys.argv[3]))
