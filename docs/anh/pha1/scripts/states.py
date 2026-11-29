from pathlib import Path
import sys

from PIL import Image

sys.path.insert(0, str(Path(__file__).parent))
import process as P

ROOT = Path(__file__).resolve().parent.parent
PHA0 = ROOT.parent / "13-pha0-ab" / "r2" / "B" / "tram-am-tra"
B = ROOT / "B" / "tram-am-tra"
STATES = {
    "prop_am-tra": (PHA0 / "tram-am-tra_B_141003.png", PHA0 / "tram-am-tra_B_141003_cut.png"),
    "prop_am-tra_mo": (B / "tram-am-tra_mo_141003_76002.png", B / "tram-am-tra_mo_141003_76002_cut.png"),
    "prop_am-tra_ngam": (B / "tram-am-tra_ngam_141003_76003.png", B / "tram-am-tra_ngam_141003_76003_cut.png"),
}


def bbox(img):
    return img.getchannel("A").point(lambda v: 255 if v > 12 else 0).getbbox()


def main():
    clean = {k: P.bleed(P.clean(Image.open(r), Image.open(c))) for k, (r, c) in STATES.items()}
    boxes = {k: bbox(v) for k, v in clean.items()}
    closed = boxes["prop_am-tra"]
    s = 448 / (closed[3] - closed[1])
    ux0 = min(b[0] for b in boxes.values())
    uy0 = min(b[1] for b in boxes.values())
    ux1 = max(b[2] for b in boxes.values())
    uy1 = max(b[3] for b in boxes.values())
    cx = (closed[0] + closed[2]) / 2
    half = max(cx - ux0, ux1 - cx)
    x0, x1 = round(cx - half), round(cx + half)
    w, h = round((x1 - x0) * s), round((uy1 - uy0) * s)
    W, H = (w + 3) // 4 * 4, (h + 3) // 4 * 4
    out = ROOT / "pick"
    out.mkdir(exist_ok=True)
    for k, img in clean.items():
        crop = img.crop((x0, uy0, x1, uy1)).resize((w, h), Image.LANCZOS)
        canvas = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        canvas.paste(crop, ((W - w) // 2, H - h))
        canvas.save(out / f"{k}.png")
        print(k, canvas.size, "pivot bottom centre x", W // 2)


main()
