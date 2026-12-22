import sys
from pathlib import Path

from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent.parent


def main():
    out = Path(sys.argv[1])
    h = int(sys.argv[2])
    paths = [Path(p) for p in sys.argv[3:]]
    tiles = []
    for p in paths:
        im = Image.open(p)
        if im.mode == "RGBA":
            bg = Image.new("RGBA", im.size, (61, 131, 105, 255))
            bg.alpha_composite(im)
            im = bg
        im = im.convert("RGB")
        im = im.resize((max(1, round(im.width * h / im.height)), h), Image.LANCZOS)
        d = ImageDraw.Draw(im)
        d.rectangle((0, 0, im.width, 18), fill=(20, 20, 20))
        d.text((4, 3), p.stem[-40:], fill=(240, 240, 240))
        tiles.append(im)
    per = 6
    rows = [tiles[i:i + per] for i in range(0, len(tiles), per)]
    W = max(sum(t.width + 6 for t in r) for r in rows)
    sheet = Image.new("RGB", (W, len(rows) * (h + 6)), (30, 30, 30))
    y = 0
    for r in rows:
        x = 0
        for t in r:
            sheet.paste(t, (x, y))
            x += t.width + 6
        y += h + 6
    sheet.save(out)


main()
