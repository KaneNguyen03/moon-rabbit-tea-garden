import shutil
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw

PHA1 = Path(r"D:\AI\poc-2026-11-28\14-pha1")
sys.path.insert(0, str(PHA1 / "scripts"))
import gen2
import pha1
import process

ROOT = Path(r"D:\AI\poc-2026-11-28\15-ban-tay")
NAME = "ban-tay"
SIZE = 256
TIP = (0.62, 0.03)
TALL = 240

HAND = {
    "spec": "UI-K-20 (docs/anh/asset-spec/ui-khung.md)",
    "content": "(one chubby cream bunny paw pointing straight up with one soft raised index finger:1.35), (the other fingers curled into a round mochi fist:1.2), a small blush pink paw pad, soft cream fur #FFF4E0 with honey-beige shading #F2D8A8, a short rounded wrist at the bottom, simple readable silhouette, one object, at most 3 colour areas",
    "neg_extra": ", whole rabbit, face, ears, eyes, body, human hand, fingernails, claws, several fingers raised, two paws, glove, sleeve",
    "size": (1024, 1024),
    "qwen_size": (1024, 1024),
    "qwen_input": "raw",
    "rabbits": 0.53,
    "seeds": [221001, 221002, 221003, 221004, 221005, 221006],
}


def ready():
    ROOT.mkdir(parents=True, exist_ok=True)
    (ROOT / "ref").mkdir(exist_ok=True)
    shutil.copy(PHA1 / "ref" / gen2.IP["ref"], ROOT / "ref" / gen2.IP["ref"])
    pha1.ROOT = ROOT
    pha1.ASSETS[NAME] = HAND
    gen2.BG_TEXT = "muted blue-grey #8C96A8"
    gen2.NEG = gen2.NEG.replace(", animal, rabbit, cream colored object", "")


def finish(seed):
    raw = ROOT / "B" / NAME / f"{NAME}_B_{seed}.png"
    cut = process.clean(Image.open(raw), Image.open(raw.with_name(raw.stem + "_cut.png")))
    cut = cut.crop(cut.getchannel("A").point(lambda v: 255 if v > 12 else 0).getbbox())
    solid = np.array(cut)[..., 3] > 128
    top = int(np.flatnonzero(solid.any(1))[0])
    tip = float(np.flatnonzero(solid[top + 8]).mean())
    k = min(TALL / cut.height, SIZE * TIP[0] / tip, SIZE * (1 - TIP[0]) / (cut.width - tip))
    small = cut.resize((round(cut.width * k), round(cut.height * k)), Image.LANCZOS)
    out = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    out.paste(small, (round(SIZE * TIP[0] - tip * k), round(SIZE * TIP[1])))
    folder = ROOT / "chon"
    folder.mkdir(exist_ok=True)
    path = folder / f"icon_hand_{seed}.png"
    process.bleed(out).save(path)
    print(path)


def sheet(folder, chosen):
    rabbit = Image.open(Path(__file__).resolve().parents[2] / "asset-spec" / "_chuan" / "tho-b-448.png").convert("RGBA")
    rabbit.thumbnail((220, 220), Image.LANCZOS)
    hands = sorted(folder.glob("icon_hand_*.png"))
    out = Image.new("RGB", (900, 300 * len(hands)), "#FFF4E0")
    draw = ImageDraw.Draw(out)
    for row, path in enumerate(hands):
        top = row * 300
        hand = Image.open(path).convert("RGBA")
        small = hand.resize((120, 120), Image.LANCZOS)
        for column, ground in enumerate(("#FFF4E0", "#3D8369", "#1B1E45")):
            left = column * 300
            draw.rectangle((left, top + 24, left + 299, top + 299), fill=ground)
            if column == 0:
                out.paste(hand, (left + 22, top + 34), hand)
            else:
                out.paste(rabbit, (left + 10, top + 290 - rabbit.height), rabbit)
                out.paste(small, (left + 175, top + 150), small)
        pick = path.stem.endswith(str(chosen)) if chosen else False
        draw.text((8, top + 6), path.stem + ("   <== CHOICE" if pick else ""), fill="#3A2A4D")
        if pick:
            draw.rectangle((1, top + 1, 898, top + 298), outline="#FF9B4A", width=5)
    out.save(folder / "bang-ban-tay.png")
    print(folder / "bang-ban-tay.png")


if __name__ == "__main__":
    if sys.argv[1] == "bang":
        sheet(Path(sys.argv[2]), sys.argv[3] if len(sys.argv) > 3 else None)
        sys.exit(0)
    ready()
    seeds = [int(s) for s in sys.argv[2:]] or HAND["seeds"]
    if sys.argv[1] == "ve":
        pha1.standing_a(NAME, seeds)
        pha1.standing_b(NAME, seeds)
    elif sys.argv[1] == "cat":
        for one in seeds:
            finish(one)
