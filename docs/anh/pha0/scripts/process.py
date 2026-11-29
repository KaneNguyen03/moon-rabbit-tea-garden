import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

sys.path.insert(0, str(Path(__file__).parent))
import gen

ROOT = Path(__file__).resolve().parent.parent
DENSITY = 448
GAME_RABBIT = 110
INK = np.array([126, 63, 60], dtype=np.float32)


def local_background(raw, alpha):
    rgb = raw.astype(np.float32)
    w = (alpha < 5).astype(np.float32)
    sigma = 24
    num = np.stack([ndimage.gaussian_filter(rgb[..., c] * w, sigma) for c in range(3)], -1)
    den = ndimage.gaussian_filter(w, sigma)[..., None]
    glob = rgb[alpha < 5].mean(0) if (alpha < 5).any() else np.array([46, 94, 73], np.float32)
    return np.where(den > 1e-3, num / np.maximum(den, 1e-3), glob)


def clean(raw_img, cut_img):
    raw = np.array(raw_img.convert("RGB"))
    alpha = np.array(cut_img.convert("RGBA"))[..., 3].astype(np.float32)
    bg = local_background(raw, alpha)
    a = alpha / 255.0
    a[a < 12 / 255] = 0
    rgb = raw.astype(np.float32)
    fixed = (rgb - (1 - a[..., None]) * bg) / np.maximum(a[..., None], 0.05)
    edge = (a > 0) & (a < 0.95)
    rgb = np.where(edge[..., None], np.clip(fixed, 0, 255), rgb)
    solid = a > 0
    lab, n = ndimage.label(solid)
    if n > 1:
        sizes = ndimage.sum(solid, lab, range(1, n + 1))
        keep = np.isin(lab, 1 + np.flatnonzero(sizes >= max(200, sizes.max() * 0.01)))
        a = np.where(keep, a, 0)
    holes = ndimage.binary_fill_holes(a > 0) & ~(a > 0)
    hl, hn = ndimage.label(holes)
    if hn:
        hs = ndimage.sum(holes, hl, range(1, hn + 1))
        small = np.isin(hl, 1 + np.flatnonzero(hs < 40))
        a = np.where(small, 1.0, a)
    return Image.fromarray(np.dstack([np.clip(rgb, 0, 255), a * 255]).astype(np.uint8), "RGBA")


def bleed(img, px=8):
    arr = np.array(img)
    a = arr[..., 3]
    opaque = a > 0
    d, (iy, ix) = ndimage.distance_transform_edt(~opaque, return_indices=True)
    near = (~opaque) & (d <= px)
    arr[..., :3][near] = arr[..., :3][iy[near], ix[near]]
    return Image.fromarray(arr, "RGBA")


def to_height(img, target):
    box = img.getchannel("A").point(lambda v: 255 if v > 12 else 0).getbbox()
    img = img.crop(box)
    h = min(target, img.height)
    w = round(img.width * h / img.height)
    w4 = (w + 3) // 4 * 4
    h4 = (h + 3) // 4 * 4
    small = img.resize((w, h), Image.LANCZOS)
    out = Image.new("RGBA", (w4, h4), (0, 0, 0, 0))
    out.paste(small, ((w4 - w) // 2, h4 - h))
    return out, h < target


def ink_mask(rgb):
    d = np.sqrt(((rgb - INK) ** 2).sum(-1))
    lum = rgb @ np.array([0.299, 0.587, 0.114], np.float32)
    warm = (rgb[..., 0] - rgb[..., 1] > 22) & (rgb[..., 0] - rgb[..., 2] > 10)
    return (d < 75) | (warm & (lum < 120))


def outer_line(img):
    arr = np.array(img).astype(np.float32)
    rgb, a = arr[..., :3], arr[..., 3]
    ink = ink_mask(rgb) & (a > 64)
    solid = a > 64
    runs = []
    hits = 0
    scans = 0
    for grid, inkg in ((solid, ink), (solid.T, ink.T)):
        for row, irow in zip(grid, inkg):
            idx = np.flatnonzero(row)
            if idx.size < 6:
                continue
            for start, step in ((idx[0], 1), (idx[-1], -1)):
                scans += 1
                k = 0
                p = start
                while 0 <= p < row.size and row[p] and irow[p] and k < 40:
                    k += 1
                    p += step
                if 0 < k <= 15:
                    runs.append(k)
                    hits += 1
    runs = np.array(runs) if runs else np.array([0])
    return {
        "outer_line_px": float(np.median(runs)),
        "outer_line_p75_px": float(np.percentile(runs, 75)),
        "outline_coverage": round(hits / max(scans, 1), 3),
        "ink_share_of_object": round(float(ink[solid].mean()), 4),
    }


def outer_line_lenient(img):
    arr = np.array(img).astype(np.float32)
    rgb, a = arr[..., :3], arr[..., 3]
    lum = rgb @ np.array([0.299, 0.587, 0.114], np.float32)
    solid = a > 64
    runs = []
    scans = 0
    for flip in (False, True):
        S, R, L = (solid.T, np.transpose(rgb, (1, 0, 2)), lum.T) if flip else (solid, rgb, lum)
        for row, rrow, lrow in zip(S, R, L):
            idx = np.flatnonzero(row)
            if idx.size < 30:
                continue
            for start, step in ((idx[0], 1), (idx[-1], -1)):
                scans += 1
                prof = [start + step * i for i in range(24)]
                if not all(0 <= q < row.size and row[q] for q in prof):
                    continue
                ref = np.median(lrow[prof[14:24]])
                warm = (rrow[prof, 0] - rrow[prof, 1] >= 30) & (lrow[prof] < 0.9 * ref)
                first = np.flatnonzero(warm[:6])
                if first.size == 0:
                    continue
                k = 0
                i = first[0]
                while i < 24 and warm[i]:
                    k += 1
                    i += 1
                if k <= 15:
                    runs.append(k)
    runs = np.array(runs) if runs else np.array([0])
    return {"warm_line_px": float(np.median(runs)), "warm_line_coverage": round(len(runs) / max(scans, 1), 3) if runs.any() else 0.0}


def game_edge_contrast(img, rabbits):
    h = max(4, round(GAME_RABBIT * rabbits))
    small = img.resize((max(1, round(img.width * h / img.height)), h), Image.LANCZOS)
    arr = np.array(small).astype(np.float32)
    a = arr[..., 3] > 128
    lum = arr[..., :3] @ np.array([0.299, 0.587, 0.114], np.float32)
    ring = a & ~ndimage.binary_erosion(a)
    inner = ndimage.binary_erosion(a, iterations=2)
    if not ring.any() or not inner.any():
        return None
    return round(float(lum[ring].mean() / lum[inner].mean()), 3)


def measure(img, rabbits):
    m = outer_line(img)
    m.update(outer_line_lenient(img))
    m["outer_line_game_px"] = round(m["outer_line_px"] * GAME_RABBIT / DENSITY, 2)
    m["edge_lum_ratio_game"] = game_edge_contrast(img, rabbits)
    return m


def rabbit():
    b = Image.open(ROOT / "ref" / "tho-b-cat.png").convert("RGBA")
    b = bleed(b)
    out, _ = to_height(b, DENSITY)
    out.save(ROOT / "ref" / "tho-b_448.png")
    m = measure(out, 1.0)
    (ROOT / "ref" / "tho-b_448.metrics.json").write_text(json.dumps(m, indent=2))
    return m


def main():
    results = {"rabbit_b": rabbit()}
    for method in ("A", "B", "B2"):
        for name, a in gen.ASSETS.items():
            if not (ROOT / method / name).exists():
                continue
            target = (round(a["rabbits"] * DENSITY) + 3) // 4 * 4
            for seed in a["seeds"]:
                tag = f"{name}_{method}_{seed}"
                folder = ROOT / method / name
                raw = Image.open(folder / f"{tag}.png")
                cut = Image.open(folder / f"{tag}_cut.png")
                c = clean(raw, cut)
                out, under = to_height(bleed(c), target)
                out.save(folder / f"{tag}_src.png")
                m = measure(out, a["rabbits"])
                m.update({"target_h": target, "out_h": out.height, "below_density": under,
                          "outer_line_px_at_448": round(m["outer_line_px"] * target / out.height, 2) if under else m["outer_line_px"],
                          "warm_line_px_at_448": round(m["warm_line_px"] * target / out.height, 2) if under else m["warm_line_px"]})
                (folder / f"{tag}_src.metrics.json").write_text(json.dumps(m, indent=2))
                results[tag] = m
                print(tag, m, flush=True)
    (ROOT / "metrics.json").write_text(json.dumps(results, indent=2))
    print("rabbit_b", results["rabbit_b"])


if __name__ == "__main__":
    main()
