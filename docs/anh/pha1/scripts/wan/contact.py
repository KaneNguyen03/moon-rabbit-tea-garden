import sys
from pathlib import Path

from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent.parent


def main():
    out = Path(sys.argv[1])
    step = int(sys.argv[2])
    clips = sys.argv[3:]
    rows = []
    for c in clips:
        frames = sorted((ROOT / "clips" / c / "raw").glob("*.png"))[::step]
        tiles = [Image.open(f).convert("RGB").resize((208, 160)) for f in frames]
        row = Image.new("RGB", (208 * len(tiles), 178), (25, 25, 25))
        for i, t in enumerate(tiles):
            row.paste(t, (i * 208, 18))
        ImageDraw.Draw(row).text((4, 3), c, fill=(240, 240, 240))
        rows.append(row)
    sheet = Image.new("RGB", (max(r.width for r in rows), 178 * len(rows)))
    for i, r in enumerate(rows):
        sheet.paste(r, (0, 178 * i))
    sheet.save(out)


main()
