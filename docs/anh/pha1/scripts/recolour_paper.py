import sys
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

INK = np.array([126, 63, 60], np.float32)
LIGHT = np.array([255, 244, 224], np.float32)
SHADE = np.array([242, 216, 168], np.float32)


def ball(alpha):
    body = ndimage.binary_opening(alpha, structure=np.ones((3, 3)), iterations=6)
    lab, n = ndimage.label(body)
    best, score = None, 9.0
    for i in range(1, n + 1):
        ys, xs = np.nonzero(lab == i)
        if ys.size < 300:
            continue
        k = abs(np.log((np.ptp(ys) + 1) / (np.ptp(xs) + 1)))
        if k < score:
            best, score = lab == i, k
    return best


def main(src, dst):
    a = np.array(Image.open(src).convert("RGBA")).astype(np.float32)
    rgb = a[..., :3]
    lum = rgb @ np.array([0.299, 0.587, 0.114], np.float32)
    ink = (np.sqrt(((rgb - INK) ** 2).sum(-1)) < 60) | (lum < 105)
    cap = ndimage.binary_dilation((rgb[..., 0] - rgb[..., 2] < 25) & (lum < 150), iterations=2)
    paper = ball(a[..., 3] > 128) & ~ink & ~cap
    t = np.clip((lum - 150) / 90, 0, 1)[..., None]
    target = SHADE * (1 - t) + LIGHT * t
    out = np.where(paper[..., None], target * 0.85 + rgb * 0.15, rgb)
    a[..., :3] = out
    Image.fromarray(a.clip(0, 255).astype(np.uint8), "RGBA").save(dst)
    pr = rgb[paper].mean(0)
    po = out[paper].mean(0)
    print("paper px", int(paper.sum()), "before", pr.round(), "after", po.round())


main(Path(sys.argv[1]), Path(sys.argv[2]))
