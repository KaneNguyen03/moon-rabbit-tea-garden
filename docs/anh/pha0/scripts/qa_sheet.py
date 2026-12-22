import sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFont
sys.path.insert(0, str(Path(__file__).parent))
from board import PICKS, src, edge_zoom
ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "qa"
F = ImageFont.truetype(r"C:\Windows\Fonts\arial.ttf", 20)


def checker(size, n=16):
    w, h = size
    yy, xx = np.mgrid[0:h, 0:w]
    v = np.where(((xx // n) + (yy // n)) % 2 == 0, 200, 150).astype(np.uint8)
    return Image.fromarray(np.dstack([v, v, v, np.full_like(v, 255)]), "RGBA")


def sheet(img, label):
    H = 420
    s = img.resize((round(img.width * H / img.height), H), Image.LANCZOS) if img.height > H else img
    cells = []
    for name, bg in (("checker", None), ("lawn #3D8369", (61, 131, 105)), ("dark #2B2420", (43, 36, 32))):
        c = checker((s.width + 20, s.height + 20)) if bg is None else Image.new("RGBA", (s.width + 20, s.height + 20), bg + (255,))
        c.alpha_composite(s, (10, 10))
        cells.append((name, c))
    z = edge_zoom(img, 64, 4)
    cells.append(("400% edge (source px)", z))
    W = sum(c.width + 20 for _, c in cells) + 20
    out = Image.new("RGBA", (W, max(c.height for _, c in cells) + 80), (28, 28, 34, 255))
    d = ImageDraw.Draw(out)
    d.text((20, 10), label, font=F, fill=(235, 235, 235))
    x = 20
    for name, c in cells:
        out.alpha_composite(c, (x, 44))
        d.text((x, 50 + c.height), name, font=F, fill=(190, 190, 190))
        x += c.width + 20
    return out.convert("RGB")


OUT.mkdir(exist_ok=True)
for name, seed in PICKS.items():
    for m in ("A", "B"):
        img = src(m, name, seed)
        sheet(img, f"{name} {m} seed {seed} · source {img.width}x{img.height}").save(OUT / f"preview_qa_sheet_{name}_{m}_{seed}.png", optimize=True)
print("ok")
