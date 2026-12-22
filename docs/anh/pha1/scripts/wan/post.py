import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image

sys.path.insert(0, str(Path(__file__).parent))
from prep import BG

ROOT = Path(__file__).resolve().parent.parent
GRASS = (56, 106, 83)
GAME_H = 117


def load(dirpath):
    return [Image.open(p) for p in sorted(Path(dirpath).glob("*.png"))]


def decontaminate(rgba):
    a = np.array(rgba, dtype=np.float32)
    alpha = a[..., 3:4] / 255.0
    alpha[alpha < 12 / 255] = 0
    rgb = a[..., :3]
    bg = np.array(BG, dtype=np.float32)
    safe = np.maximum(alpha, 0.05)
    fixed = (rgb - (1 - alpha) * bg) / safe
    edge = (alpha > 0) & (alpha < 0.95)
    rgb = np.where(edge, np.clip(fixed, 0, 255), rgb)
    out = np.concatenate([rgb, alpha * 255], axis=-1)
    return Image.fromarray(np.clip(out, 0, 255).astype(np.uint8), "RGBA")


def rabbit_stats(rgba):
    a = np.array(rgba, dtype=np.float32)
    m = a[..., 3] > 200
    px = a[..., :3][m]
    ink = (px.sum(1) < 330).mean()
    return px.mean(0), ink, m


def on(bg, sprite, scale=1.0):
    sp = sprite if scale == 1.0 else sprite.resize((round(sprite.width * scale), round(sprite.height * scale)), Image.LANCZOS)
    c = Image.new("RGBA", sp.size, bg + (255,))
    c.alpha_composite(sp)
    return c.convert("RGB")


def main():
    clip = ROOT / "clips" / sys.argv[1] if "/" not in sys.argv[1] else ROOT.parent / sys.argv[1]
    n = int(sys.argv[2]) if len(sys.argv) > 2 else 16
    fps = int(sys.argv[3]) if len(sys.argv) > 3 else 12
    raw = load(clip / "raw")
    cut = load(clip / "birefnet")
    total = len(raw)
    r0 = np.array(raw[0].convert("RGB"), dtype=np.float32)
    rl = np.array(raw[-1].convert("RGB"), dtype=np.float32)
    steps = [np.abs(np.array(raw[i + 1].convert("RGB"), dtype=np.float32) - np.array(raw[i].convert("RGB"), dtype=np.float32)).mean() for i in range(total - 1)]
    seam = np.abs(rl - r0).mean()
    mode = sys.argv[4] if len(sys.argv) > 4 else "auto"
    if mode == "full":
        loop_end = total - 1
    else:
        arr = [np.array(c.convert("RGBA").resize((128, 160)), dtype=np.float32) for c in cut]
        def d(i):
            return float(np.abs(arr[i] - arr[0]).mean())
        lo = max(n, total // 2)
        loop_end = min(range(lo, total), key=d)
        seam = d(loop_end)
    unique = loop_end
    idx = [int(v) for v in sys.argv[5].split(",")] if len(sys.argv) > 5 else [round(i * unique / n) for i in range(n)]
    frames = [decontaminate(cut[i].convert("RGBA")) for i in idx]
    boxes = [f.getchannel("A").point(lambda v: 255 if v > 12 else 0).getbbox() for f in frames]
    x0 = max(0, min(b[0] for b in boxes) - 6)
    y0 = max(0, min(b[1] for b in boxes) - 6)
    x1 = min(frames[0].width, max(b[2] for b in boxes) + 6)
    y1 = min(frames[0].height, max(b[3] for b in boxes) + 6)
    frames = [f.crop((x0, y0, x1, y1)) for f in frames]
    sp = clip / "sprites"
    sp.mkdir(exist_ok=True)
    for old in sp.glob("*.png"):
        old.unlink()
    for i, f in enumerate(frames):
        f.save(sp / f"{i:02d}.png")
    sheet = Image.new("RGBA", (frames[0].width * n, frames[0].height))
    for i, f in enumerate(frames):
        sheet.paste(f, (i * frames[0].width, 0))
    sheet.save(clip / "sheet.png")
    rest_h = boxes[0][3] - boxes[0][1]
    scale = GAME_H / rest_h
    ms = int(round(1000 / fps))
    frames[0].save(clip / "loop.webp", save_all=True, append_images=frames[1:], duration=ms, loop=0, lossless=True)
    big = [on(GRASS, f) for f in frames]
    big[0].save(clip / "loop_green.gif", save_all=True, append_images=big[1:], duration=ms, loop=0, optimize=False)
    small = [on(GRASS, f, scale) for f in frames]
    small[0].save(clip / "loop_green_game-size.gif", save_all=True, append_images=small[1:], duration=ms, loop=0, optimize=False)
    double = [on(GRASS, f, scale * 2) for f in frames]
    double[0].save(clip / "loop_green_game-size-x2.gif", save_all=True, append_images=double[1:], duration=ms, loop=0, optimize=False)
    src = Image.open(ROOT / "inputs" / "B_512x640.png")
    stats = [rabbit_stats(f) for f in frames]
    means = np.array([s[0] for s in stats])
    inks = np.array([s[1] for s in stats])
    masks = [s[2] for s in stats]
    ious = []
    for i in range(n):
        a, b = masks[i], masks[(i + 1) % n]
        ious.append((a & b).sum() / max(1, (a | b).sum()))
    alphas = [np.array(f.getchannel("A"), dtype=np.float32) / 255 for f in frames]
    soft = [((a > 0.05) & (a < 0.95)).sum() / max(1, (a > 0.5).sum()) for a in alphas]
    report = {
        "clip": sys.argv[1],
        "frames_generated": total,
        "frames_kept": n,
        "loop_mode": mode,
        "loop_end_frame": loop_end,
        "fps": fps,
        "loop_seconds": round(n / fps, 2),
        "picked_indices": idx,
        "seam_first_vs_last_mean_abs_diff": round(float(seam), 2),
        "mean_step_diff": round(float(np.mean(steps)), 2),
        "max_step_diff": round(float(np.max(steps)), 2),
        "sprite_size": [frames[0].width, frames[0].height],
        "rest_rabbit_height_px": int(rest_h),
        "game_scale": round(scale, 3),
        "rabbit_mean_rgb_first": [round(float(v), 1) for v in means[0]],
        "rabbit_mean_rgb_range": [round(float(means[:, c].max() - means[:, c].min()), 1) for c in range(3)],
        "ink_fraction_range": [round(float(inks.min()), 4), round(float(inks.max()), 4)],
        "silhouette_iou_consecutive_min": round(float(min(ious)), 3),
        "soft_edge_ratio_range": [round(float(min(soft)), 4), round(float(max(soft)), 4)],
    }
    (clip / "post.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(json.dumps(report))


if __name__ == "__main__":
    main()
