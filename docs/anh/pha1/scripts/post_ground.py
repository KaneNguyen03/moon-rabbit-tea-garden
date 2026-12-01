import colorsys
import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

ROOT = Path(__file__).resolve().parent.parent
G = ROOT / "ground"
OUT = ROOT / "pick"
INK = np.array([126, 63, 60], np.float32)


def lum(a):
    return a[..., :3] @ np.array([0.299, 0.587, 0.114], np.float32)


def match_mean(arr, mask, target, contrast=1.0):
    a = arr.astype(np.float32)
    m = a[mask].mean(0)
    dev = a - m
    out = np.array(target, np.float32) + dev * contrast
    return np.where(mask[..., None], out, a)


def hsv_stats(rgb):
    h, s, v = colorsys.rgb_to_hsv(*(np.array(rgb) / 255))
    return round(float(h) * 360, 1), round(float(s), 3), round(float(v), 3)


def grass(seed):
    src = np.array(Image.open(G / "co" / f"co_{seed}_lap.png").convert("RGB"), np.float32)
    low = np.stack([ndimage.gaussian_filter(src[..., c], 90, mode="wrap") for c in range(3)], -1)
    flat = src - (low - low.reshape(-1, 3).mean(0)) * 0.85
    out = match_mean(flat, np.ones(src.shape[:2], bool), (61, 131, 105), 0.6)
    img = Image.fromarray(out.clip(0, 255).astype(np.uint8))
    img.save(OUT / "bg_grass.png")
    tile = Image.new("RGB", (img.width * 3, img.height * 3))
    for i in range(3):
        for j in range(3):
            tile.paste(img, (i * img.width, j * img.height))
    tile.resize((1024, 1024), Image.LANCZOS).save(ROOT / "qa" / "bg_grass_3x3.png")
    mean = out.reshape(-1, 3).mean(0)
    return {"mean_rgb": [round(float(x), 1) for x in mean], "target": [61, 131, 105], "mean_hsv": hsv_stats(mean), "target_hsv": hsv_stats((61, 131, 105)), "bright_px_share": round(float((lum(out) > 170).mean()), 5)}


def cliff(seed):
    src = Image.open(G / "vach" / f"vach_{seed}_lap.png").convert("RGB").resize((1024, 256), Image.LANCZOS)
    strip = Image.new("RGB", (2048, 256))
    strip.paste(src, (0, 0))
    strip.paste(src, (1024, 0))
    strip.save(OUT / "bg_vach-dao.png")
    a = np.array(strip, np.float32)
    rows = {k: [round(float(x)) for x in a[r0:r1].reshape(-1, 3).mean(0)] for k, (r0, r1) in {"lip": (0, 40), "wall": (80, 170), "bottom": (230, 256)}.items()}
    return {"row_means": rows, "seam_x_diff": round(float(np.abs(a[:, 0] - a[:, -1]).mean()), 2)}


def path_rgba(seed):
    src = np.array(Image.open(G / "loi" / f"loi_{seed}_lap.png").convert("RGB").resize((1200, 800), Image.LANCZOS), np.float32)
    earth = (src[..., 0] - src[..., 1] > 18) & (src[..., 0] > 90)
    h = src.shape[0]
    yy = np.arange(h)[:, None] * np.ones((1, src.shape[1]))
    earth &= (yy > h * 0.03) & (yy < h * 0.97)
    pad = 64
    wide = np.concatenate([earth[:, -pad:], earth, earth[:, :pad]], 1)
    wide = ndimage.binary_opening(wide, iterations=3)
    wide = ndimage.binary_closing(wide, iterations=6)
    wide = ndimage.binary_fill_holes(wide)
    soft = ndimage.gaussian_filter(wide.astype(np.float32), 5)
    earth = wide[:, pad:-pad]
    rgb = match_mean(src, earth, (162, 122, 92), 0.8)
    alpha = soft[:, pad:-pad] * 255
    big = np.dstack([rgb, alpha]).clip(0, 255).astype(np.uint8)
    return Image.fromarray(big, "RGBA").resize((300, 200), Image.LANCZOS)


def bleed(img, px=8):
    arr = np.array(img)
    opaque = arr[..., 3] > 0
    d, (iy, ix) = ndimage.distance_transform_edt(~opaque, return_indices=True)
    near = (~opaque) & (d <= px)
    arr[..., :3][near] = arr[..., :3][iy[near], ix[near]]
    return Image.fromarray(arr, "RGBA")


def curve(straight):
    s = np.array(straight, np.float32)
    n = 300
    yy, xx = np.mgrid[0:n, 0:n].astype(np.float32) + 0.5
    dx, dy = xx - 0, n - yy
    rho = np.hypot(dx, dy)
    theta = np.arctan2(dx, dy)
    xs = theta / (np.pi / 2) * 300
    ys = 250 - rho
    valid = (ys >= 0) & (ys <= 199) & (theta >= 0) & (theta <= np.pi / 2)
    out = np.zeros((n, n, 4), np.float32)
    for c in range(4):
        out[..., c] = ndimage.map_coordinates(s[..., c], [ys.clip(0, 199), xs % 300], order=1, mode="wrap")
    out[~valid] = 0
    return Image.fromarray(out.clip(0, 255).astype(np.uint8), "RGBA")


def pad(seed):
    src = Image.open(G / "de-da" / f"de-da_{seed}.png").convert("RGB").resize((576, 576), Image.LANCZOS)
    a = np.array(src, np.float32)
    yy, xx = np.mgrid[0:576, 0:576].astype(np.float32) + 0.5
    r = np.hypot(xx - 288, yy - 288)
    alpha = np.clip((276 - r) / 4 + 0.5, 0, 1)
    rng = np.random.default_rng(seed)
    ang = np.arctan2(yy - 288, xx - 288)
    wob = 0.6 * np.sin(ang * 7 + rng.uniform(0, 6)) + 0.4 * np.sin(ang * 17 + rng.uniform(0, 6))
    width = 2.6 + 0.6 * wob
    broken = (np.sin(ang * 23 + 1.3) > -0.85).astype(np.float32)
    ring = np.clip(1 - np.abs(r - (276 - 3)) / (width / 2), 0, 1) * broken
    a = a * (1 - ring[..., None] * 0.9) + INK * ring[..., None] * 0.9
    img = Image.fromarray(np.dstack([a, alpha * 255]).clip(0, 255).astype(np.uint8), "RGBA")
    img = bleed(img)
    img.save(OUT / "pad_vong-da.png")
    inside = alpha > 0.5
    return {"diameter_px": 552, "mean_lum": round(float(lum(a)[inside].mean()), 1), "grass_lum": round(float(lum(np.array([[61, 131, 105]], np.float32))[0]), 1), "cream_lum": round(float(lum(np.array([[255, 244, 224]], np.float32))[0]), 1), "stone_mean_rgb": [round(float(x)) for x in a[inside].mean(0)]}


if __name__ == "__main__":
    OUT.mkdir(exist_ok=True)
    (ROOT / "qa").mkdir(exist_ok=True)
    g, v, l, d = (int(x) for x in sys.argv[1:5])
    rep = {"DAT-01": grass(g), "DAT-02": cliff(v), "DE-03": pad(d)}
    st = path_rgba(l)
    bleed(st).save(OUT / "loi_thang.png")
    bleed(curve(st)).save(OUT / "loi_cong.png")
    sa = np.array(st)
    rep["DAT-05"] = {"size": st.size, "end_alpha_diff": round(float(np.abs(sa[:, 0, 3].astype(int) - sa[:, -1, 3].astype(int)).mean()), 2), "earth_mean_rgb": [round(float(x)) for x in sa[sa[..., 3] > 200][:, :3].mean(0)]}
    rep["DAT-06"] = {"size": (300, 300), "method": "polar remap of the tileable straight piece: centre line radius 150 px around the bottom-left corner, enters mid-left, leaves mid-bottom; ends equal the straight piece's ends"}
    rep["seeds"] = {"DAT-01": g, "DAT-02": v, "DAT-05/06": l, "DE-03": d}
    (OUT / "ground_report.json").write_text(json.dumps(rep, indent=2), encoding="utf-8", newline="\n")
    print(json.dumps(rep, indent=1))
