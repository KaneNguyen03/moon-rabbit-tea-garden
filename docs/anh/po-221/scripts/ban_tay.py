import shutil
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageChops, ImageDraw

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

SEEDS = [221011, 221012, 221013, 221014, 221015, 221016]
FRAME = 1024
FUR, SHADE, PINK, LINE, GROUND = "#FFF4E0", "#F2D8A8", "#F2B8B5", "#7E3F3C", "#8C96A8"
INK = 12
PAINT = (
    "Picture 1 is a simple drawing of one small rabbit paw pointing straight up. Picture 2 is a painted rabbit. "
    "Paint the paw of picture 1 as if it were the hand of the rabbit in picture 2: the same soft cream fur with warm honey-beige watercolor shading, light from the upper left, visible paper grain, "
    "and the same thin warm brown-plum ink line around it. Keep exactly the shape, size and place of the paw in picture 1: one raised chubby index finger, three curled fingers beside it, one folded thumb, a short rounded wrist. "
    "No claws, no fingernails, no extra fingers, no face, no ears, no body, no white border, no shadow on the ground. Plain flat muted blue-grey #8C96A8 background, nothing else."
)


def blockout():
    k = 2
    size = (FRAME * k, FRAME * k)

    def shape(boxes, grow=0):
        mask = Image.new("L", size, 0)
        pen = ImageDraw.Draw(mask)
        for x0, y0, x1, y1, r in boxes:
            pen.rounded_rectangle([(x0 - grow) * k, (y0 - grow) * k, (x1 + grow) * k, (y1 + grow) * k], (r + grow) * k, fill=255)
        return mask

    index = [(505, 170, 700, 700, 97)]
    curled = [(400, 430, 540, 760, 70), (300, 455, 430, 760, 65), (225, 505, 335, 760, 55)]
    palm = [(225, 560, 715, 880, 150), (330, 740, 620, 945, 95)]
    out = Image.new("RGB", size, GROUND)
    out.paste(LINE, (0, 0), shape(index + curled + palm, INK))
    out.paste(FUR, (0, 0), shape(palm))
    for part in (index, curled[2:], curled[1:2], curled[:1]):
        out.paste(LINE, (0, 0), shape(part, INK // 2))
        out.paste(FUR, (0, 0), shape(part))
    fold = Image.new("L", size, 0)
    ImageDraw.Draw(fold).rectangle([0, 610 * k, FRAME * k, FRAME * k], fill=255)
    out.paste(FUR, (0, 0), ImageChops.multiply(shape(palm), fold))
    thumb = Image.new("RGBA", size, (0, 0, 0, 0))
    pen = ImageDraw.Draw(thumb)
    pen.rounded_rectangle([(520 - INK) * k, (650 - INK) * k, (745 + INK) * k, (790 + INK) * k], (70 + INK) * k, fill=LINE)
    pen.rounded_rectangle([520 * k, 650 * k, 745 * k, 790 * k], 70 * k, fill=FUR)
    thumb = thumb.rotate(28, Image.BICUBIC, center=(632 * k, 720 * k))
    out.paste(thumb, (0, 0), thumb)
    folder = ROOT / "blockout"
    folder.mkdir(parents=True, exist_ok=True)
    path = folder / "ban-tay.png"
    out.resize((FRAME, FRAME), Image.LANCZOS).save(path)
    print(path)
    return path


def paint(seeds):
    pha1.ROOT = ROOT
    pose, rabbit = pha1.upload(blockout()), pha1.upload(PHA1 / "ref" / gen2.IP["ref"])
    for seed in seeds:
        pha1.guard()
        tag = f"{NAME}_B_{seed}"
        wf = pha1.qwen_edit(pose, PAINT, seed, tag, (FRAME, FRAME))
        wf["12"] = {"class_type": "LoadImage", "inputs": {"image": rabbit}}
        for node in ("7", "8"):
            wf[node]["inputs"]["image2"] = ["12", 0]
        seconds, _, files = pha1.run(wf)
        pha1.save(ROOT / "B" / NAME, tag, wf, files, "30", "42", {
            "asset": NAME, "spec": "UI-K-20 (docs/anh/asset-spec/ui-khung.md)", "step": "Qwen-Image-Edit-2511 + Lightning 4 steps paints blockout/ban-tay.png after rabbit B",
            "qwen_seed": seed, "prompt": PAINT, "cut": "BiRefNet General"}, seconds)
        print(tag, round(seconds, 1), flush=True)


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
    seeds = [int(s) for s in sys.argv[2:]] or SEEDS
    if sys.argv[1] == "phac":
        blockout()
    elif sys.argv[1] == "ve":
        paint(seeds)
    elif sys.argv[1] == "cat":
        for one in seeds:
            finish(one)
