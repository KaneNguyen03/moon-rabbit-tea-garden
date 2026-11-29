import sys
from pathlib import Path

import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
INK = np.array([126, 63, 60], np.float32)
LIGHT = (140 / 360, 0.42)
SHADOW = (154 / 360, 0.51)


def rgb_to_hsv(rgb):
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    mx = rgb.max(-1)
    mn = rgb.min(-1)
    d = mx - mn
    h = np.zeros_like(mx)
    nz = d > 1e-6
    rm = nz & (mx == r)
    gm = nz & (mx == g) & ~rm
    bm = nz & ~rm & ~gm
    h[rm] = ((g - b)[rm] / d[rm]) % 6
    h[gm] = (b - r)[gm] / d[gm] + 2
    h[bm] = (r - g)[bm] / d[bm] + 4
    h = h / 6
    s = np.where(mx > 1e-6, d / np.maximum(mx, 1e-6), 0)
    return h, s, mx


def hsv_to_rgb(h, s, v):
    i = np.floor(h * 6).astype(int) % 6
    f = h * 6 - np.floor(h * 6)
    p = v * (1 - s)
    q = v * (1 - f * s)
    t = v * (1 - (1 - f) * s)
    out = np.zeros(h.shape + (3,), np.float32)
    for k, (a, b, c) in enumerate(((v, t, p), (q, v, p), (p, v, t), (p, q, v), (t, p, v), (v, p, q))):
        m = i == k
        out[m] = np.stack([a[m], b[m], c[m]], -1)
    return out


WOOD = (14 / 360, 0.40)


def recolour_foliage(img, trunk_from=None):
    a = np.array(img.convert("RGBA")).astype(np.float32)
    rgb = a[..., :3] / 255.0
    h, s, v = rgb_to_hsv(rgb)
    ink = np.sqrt(((a[..., :3] - INK) ** 2).sum(-1)) < 75
    warm = (a[..., 0] - a[..., 1]) > 25
    petal = (v > 0.82) & (s < 0.2)
    foliage = (a[..., 3] > 0) & ~ink & ~warm & ~petal & (h > 33 / 360) & (h < 170 / 360) & (s > 0.08)
    t = np.clip((v - 0.25) / 0.5, 0, 1)
    nh = SHADOW[0] + (LIGHT[0] - SHADOW[0]) * t
    ns = (SHADOW[1] + (LIGHT[1] - SHADOW[1]) * t) * np.clip(0.55 + s, 0.6, 1.0)
    new = hsv_to_rgb(nh, ns, v)
    if trunk_from is not None:
        rows = np.arange(a.shape[0])[:, None] >= int(a.shape[0] * trunk_from)
        trunk = (a[..., 3] > 0) & ~ink & rows & (s > 0.04)
        foliage = foliage & ~rows
        wood = hsv_to_rgb(np.full_like(v, WOOD[0]), np.full_like(v, WOOD[1]), v)
        rgb = np.where(trunk[..., None], wood, rgb)
    out = np.where(foliage[..., None], new, rgb)
    a[..., :3] = np.clip(out * 255, 0, 255)
    return Image.fromarray(a.astype(np.uint8), "RGBA"), float(foliage.mean())


if __name__ == "__main__":
    args = sys.argv[1:]
    trunk_from = None
    if args and args[0].startswith("--trunk-from="):
        trunk_from = float(args.pop(0).split("=", 1)[1])
    for src in args:
        p = Path(src)
        img, share = recolour_foliage(Image.open(p), trunk_from)
        out = p.with_name(p.stem.replace("_src", "") + "_xanh_src.png")
        img.save(out)
        print(out.name, round(share, 3))
