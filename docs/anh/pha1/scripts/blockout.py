import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
PAPER = (238, 226, 205)


def shade(img, mask, light, dark):
    w, h = img.size
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    m = np.array(mask, np.float32) / 255
    ys, xs = np.nonzero(m > 0.5)
    t = ((xx - xs.min()) / max(1, np.ptp(xs)) + (yy - ys.min()) / max(1, np.ptp(ys))) / 2
    t = np.clip(t, 0, 1)[..., None]
    col = np.array(light, np.float32) * (1 - t) + np.array(dark, np.float32) * t
    base = np.array(img, np.float32)
    out = base * (1 - m[..., None]) + col * m[..., None]
    return Image.fromarray(out.clip(0, 255).astype(np.uint8))


def noise(img, amount=10, seed=0):
    rng = np.random.default_rng(seed)
    a = np.array(img, np.float32)
    n = rng.normal(0, amount, a.shape[:2])
    n = np.array(Image.fromarray(((n + 64).clip(0, 255)).astype(np.uint8)).filter(ImageFilter.GaussianBlur(3)), np.float32) - 64
    return Image.fromarray((a + n[..., None]).clip(0, 255).astype(np.uint8))


def lantern():
    w, h = 896, 1536
    img = Image.new("RGB", (w, h), PAPER)
    post = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(post)
    d.rounded_rectangle((372, 260, 408, 1450), 16, fill=255)
    d.ellipse((350, 1420, 430, 1470), fill=255)
    d.arc((388, 240, 628, 420), 180, 300, fill=255, width=30)
    d.line((600, 280, 604, 470), fill=255, width=6)
    img = shade(img, post, (152, 104, 92), (92, 62, 60))
    ball = Image.new("L", (w, h), 0)
    ImageDraw.Draw(ball).ellipse((498, 460, 718, 700), fill=255)
    img = shade(img, ball, (252, 244, 226), (226, 196, 150))
    d = ImageDraw.Draw(img)
    for y in (470, 690):
        d.rounded_rectangle((560, y - 10, 656, y + 10), 6, fill=(110, 76, 68))
    for x in (548, 578, 608, 638, 668):
        d.line((x, 480, x + (x - 608) * 0.25, 680), fill=(214, 186, 146), width=3)
    d.ellipse((585, 545, 625, 600), fill=(240, 222, 170))
    return noise(img, 8, 1)


def bush():
    w, h = 1024, 1024
    img = Image.new("RGB", (w, h), PAPER)
    m = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(m)
    for box in ((220, 430, 560, 770), (420, 360, 760, 700), (330, 330, 640, 620), (560, 470, 830, 780), (200, 560, 520, 820), (420, 520, 760, 830)):
        d.ellipse(box, fill=255)
    d.rectangle((260, 700, 780, 790), fill=255)
    img = shade(img, m, (150, 205, 160), (52, 102, 80))
    d = ImageDraw.Draw(img)
    rng = np.random.default_rng(3)
    for _ in range(14):
        x, y = rng.integers(280, 760), rng.integers(380, 740)
        if m.getpixel((int(x), int(y))) > 0:
            c = (246, 178, 192) if rng.random() < 0.6 else (250, 240, 220)
            d.ellipse((x - 11, y - 11, x + 11, y + 11), fill=c)
    return noise(img, 10, 2)


if __name__ == "__main__":
    out = ROOT / "blockout"
    out.mkdir(exist_ok=True)
    lantern().save(out / "den-long.png")
    bush().save(out / "bui.png")
    print("ok")
