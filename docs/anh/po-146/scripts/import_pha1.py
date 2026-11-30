import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageFilter

FRAME_RABBIT_PX = 256
STILL_RABBIT_PX = 448
BLEED_PX = 8


def load(path):
    return np.asarray(Image.open(path).convert("RGBA")).astype(np.float32)


def save(array, path):
    path.parent.mkdir(parents=True, exist_ok=True)
    Image.fromarray(np.clip(array, 0, 255).astype(np.uint8), "RGBA").save(path)


def bleed(array, steps=BLEED_PX):
    rgb = array[..., :3].copy()
    known = array[..., 3] > 0
    for _ in range(steps):
        grown = known.copy()
        total = np.zeros_like(rgb)
        count = np.zeros(known.shape, np.float32)
        for dy, dx in ((-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (-1, 1), (1, -1), (1, 1)):
            shifted = np.roll(np.roll(known, dy, 0), dx, 1)
            colours = np.roll(np.roll(rgb, dy, 0), dx, 1)
            take = shifted & ~known
            total[take] += colours[take]
            count[take] += 1
        fill = count > 0
        rgb[fill] = total[fill] / count[fill][:, None]
        grown[fill] = True
        known = grown
    out = array.copy()
    out[..., :3] = rgb
    return out


def pad4(array, anchor_bottom=True):
    h, w = array.shape[:2]
    nw, nh = -(-w // 4) * 4, -(-h // 4) * 4
    out = np.zeros((nh, nw, 4), np.float32)
    x = (nw - w) // 2
    y = nh - h if anchor_bottom else 0
    out[y:y + h, x:x + w] = array
    return out


def resize(array, scale):
    im = Image.fromarray(np.clip(array, 0, 255).astype(np.uint8), "RGBA")
    premultiplied = np.asarray(im).astype(np.float32)
    premultiplied[..., :3] *= premultiplied[..., 3:4] / 255
    size = (max(1, round(im.width * scale)), max(1, round(im.height * scale)))
    channels = [Image.fromarray(premultiplied[..., c].astype(np.float32), "F").resize(size, Image.LANCZOS) for c in range(4)]
    out = np.stack([np.asarray(c) for c in channels], -1)
    alpha = np.clip(out[..., 3:4], 0, 255)
    out[..., :3] = np.where(alpha > 0, out[..., :3] * 255 / np.maximum(alpha, 1e-3), 0)
    out[..., 3:4] = alpha
    return np.clip(out, 0, 255)


def rabbit_pivot(array):
    alpha = array[..., 3] >= 128
    rows = np.where(alpha.any(1))[0]
    top, foot = rows[0], rows[-1]
    band = alpha[top + int((foot - top) * 0.35): top + int((foot - top) * 0.45)]
    cols = np.where(band.any(0))[0]
    centre = (cols[0] + cols[-1] + 1) / 2
    h, w = alpha.shape
    return centre / w, (h - 1 - foot) / h, centre, foot


def foot_pivot(array):
    alpha = array[..., 3] >= 128
    h, w = alpha.shape
    rows = np.where(alpha.any(1))[0]
    foot = rows[-1]
    band = alpha[max(0, foot - max(2, round(h * 0.03)) + 1): foot + 1]
    cols = np.where(band.any(0))[0]
    return (cols[0] + cols[-1] + 1) / 2, foot


def embers(array):
    r, g, b, a = (array[..., i] for i in range(4))
    h = array.shape[0]
    hot = (r > 140) & (r - g > 70) & (r - b > 50) & (a > 200)
    hot[: int(h * 0.55)] = False
    mask = Image.fromarray((hot * 255).astype(np.uint8), "L").filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.GaussianBlur(1.2))
    m = np.asarray(mask).astype(np.float32) / 255
    out = np.zeros_like(array)
    out[..., :3] = array[..., :3]
    out[..., 3] = m * a
    return bleed(out), int(hot.sum())


def main(source, repo, pour):
    chon = source / "docs/anh/pha1/chon"
    clip = source / "docs/anh/pha1/clip"
    art = repo / "Assets/VuonTra/Art/Garden25D"
    report = {}
    stills = {
        "prop_am-tra.png": "prop_am-tra.png",
        "prop_am-tra_mo.png": "prop_am-tra_nap-mo.png",
        "prop_am-tra_ngam.png": "prop_am-tra_ngam.png",
        "decor_lantern.png": "decor_lantern.png",
        "decor_lantern_sang.png": "decor_lantern_sang.png",
        "decor_tree.png": "decor_tree.png",
        "decor_bush.png": "decor_bush.png",
    }
    for name, target in stills.items():
        save(load(chon / name), art / "Stand" / target)
    ember, count = embers(load(chon / "prop_am-tra.png"))
    save(ember, art / "Stand" / "prop_am-tra_than.png")
    report["ember_pixels"] = count
    for name in ("pad_vong-da.png", "loi_thang.png", "loi_cong.png"):
        save(load(chon / name), art / "Flat" / name)
    (art / "Tile").mkdir(parents=True, exist_ok=True)
    for name in ("bg_grass.png", "bg_vach-dao.png"):
        Image.open(chon / name).convert("RGB").save(art / "Tile" / name)
    replaced = set(stills.values()) | {"prop_am-tra_than.png"}
    for path in sorted((art / "Stand").glob("*.png")):
        if path.name in replaced:
            continue
        save(bleed(load(path)), path)
    clips = {}
    idle = [load(p) for p in sorted((clip / "THO-10_tho-b_tho/frames").glob("*.png"))]
    pour_frames = [pad4(resize(load(p), FRAME_RABBIT_PX / 403)) for p in sorted(pour.glob("*.png"))]
    work = [load(p) for p in sorted((clip / "THO-11_am-tra/frames").glob("*.png"))]
    for key, frames in (("THO-10", idle), ("THO-12", pour_frames)):
        px, py, cx, fy = rabbit_pivot(frames[0])
        clips[key] = {"frames": len(frames), "size": list(frames[0].shape[1::-1]), "pivot": [px, py]}
        for n, frame in enumerate(frames):
            save(frame, art / "Frames" / key / f"{key}_{n:02d}.png")
    h, w = work[0].shape[:2]
    split = int(w * 0.55)
    station = np.where(np.arange(w)[None, :, None] >= split, work[0], 0)
    fx, fy = foot_pivot(station)
    rows = np.where((station[..., 3] >= 128).any(1))[0]
    pivot = [fx / w, (h - 1 - fy) / h]
    _, _, rcx, rfy = rabbit_pivot(np.where(np.arange(w)[None, :, None] < w // 3, work[0], 0))
    rabbit_at = [(rcx - fx) / FRAME_RABBIT_PX, (fy - rfy) / FRAME_RABBIT_PX]
    still = load(chon / "prop_am-tra.png")
    still_rows = np.where((still[..., 3] >= 128).any(1))[0]
    clips["THO-11"] = {"frames": len(work), "size": [w, h], "pivot": pivot, "station_rabbits": float((rows[-1] - rows[0] + 1) / FRAME_RABBIT_PX), "still_station_rabbits": float((still_rows[-1] - still_rows[0] + 1) / STILL_RABBIT_PX), "rabbit_from_station_rabbits": rabbit_at}
    for n, frame in enumerate(work):
        save(frame, art / "Frames" / "THO-11" / f"THO-11_{n:02d}.png")
    report["clips"] = clips
    (art / "Frames" / "frames.json").write_text(json.dumps(clips, indent=2) + "\n")
    print(json.dumps(report, indent=2))


if __name__ == "__main__":
    main(Path(sys.argv[1]), Path(sys.argv[2]), Path(sys.argv[3]))
