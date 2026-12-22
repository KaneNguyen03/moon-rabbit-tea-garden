import json
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage

ROOT = Path(__file__).resolve().parent.parent
POC = ROOT.parent.parent
OUT = ROOT.parent / "pick" / "clips"
SCALE = 256 / 400
GAME = 110 / 256
GRASS = (61, 131, 105)
CLIPS = {
    "THO-10_tho-b_tho": (POC / "11-wan-video" / "clips" / "idle_14b_94003_length33", 12),
    "THO-11_am-tra": (ROOT / "clips" / "tram_14b_98001_w832_h640", 12),
}


def drop_islands(img, share=0.01):
    a = np.array(img)
    solid = a[..., 3] > 20
    lab, n = ndimage.label(ndimage.binary_dilation(solid, iterations=2))
    if n > 1:
        sizes = ndimage.sum(solid, lab, range(1, n + 1))
        keep = np.isin(lab, 1 + np.flatnonzero(sizes >= share * solid.sum()))
        a[..., 3] = np.where(keep, a[..., 3], 0)
    return Image.fromarray(a, "RGBA")


def main():
    report = {}
    for name, (clip, fps) in CLIPS.items():
        frames = [drop_islands(Image.open(p).convert("RGBA")) for p in sorted((clip / "sprites").glob("*.png"))]
        w, h = frames[0].size
        sw, sh = round(w * SCALE), round(h * SCALE)
        W, H = (sw + 3) // 4 * 4, (sh + 3) // 4 * 4
        d = OUT / name
        (d / "frames").mkdir(parents=True, exist_ok=True)
        small = []
        for i, f in enumerate(frames):
            c = Image.new("RGBA", (W, H), (0, 0, 0, 0))
            c.paste(f.resize((sw, sh), Image.LANCZOS), ((W - sw) // 2, H - sh))
            c.save(d / "frames" / f"{i:02d}.png")
            small.append(c)
        cols = min(len(small), 2048 // W)
        rows = -(-len(small) // cols)
        sheet = Image.new("RGBA", (W * cols, H * rows))
        for i, f in enumerate(small):
            sheet.paste(f, ((i % cols) * W, (i // cols) * H))
        sheet.save(d / "sheet.png")
        ms = round(1000 / fps)

        def on(f, k):
            g = Image.new("RGBA", (round(W * k), round(H * k)), GRASS + (255,))
            g.alpha_composite(f.resize(g.size, Image.LANCZOS))
            return g.convert("RGB")

        for label, k in (("game-size", GAME), ("game-size-x2", GAME * 2), ("256", 1.0)):
            g = [on(f, k) for f in small]
            g[0].save(d / f"loop_green_{label}.gif", save_all=True, append_images=g[1:], duration=ms, loop=0)
        small[0].save(d / "loop.webp", save_all=True, append_images=small[1:], duration=ms, loop=0, lossless=True)
        src_info = (clip / "info.txt").read_text(encoding="utf-8")
        (d / "info.txt").write_text(f"source clip: {clip}\nframes: {len(small)} @ {fps} fps = {len(small) / fps:.2f} s, loop (first frame = last frame, last dropped)\nscale: 400 px rabbit -> 256 px per rabbit height (art bible 16, type E), canvas {W}x{H}, pivot bottom centre\n\n" + src_info, encoding="utf-8", newline="\n")
        report[name] = {"frames": len(small), "fps": fps, "canvas": [W, H], "sheet": list(sheet.size), "grid": [cols, rows]}
    (OUT / "clips.json").write_text(json.dumps(report, indent=2), encoding="utf-8", newline="\n")
    print(report)


main()
