import sys
from pathlib import Path
import numpy as np
from PIL import Image
sys.path.insert(0, str(Path(__file__).parent))
import gen
from comfy import run, upload
ROOT = Path(__file__).resolve().parent.parent
OBJ_H = 900


def frame(name, seed):
    a = gen.ASSETS[name]
    raw = Image.open(ROOT / "A" / name / f"{name}_A_{seed}.png").convert("RGB")
    cut = Image.open(ROOT / "A" / name / f"{name}_A_{seed}_cut.png").convert("RGBA")
    x0, y0, x1, y1 = cut.getchannel("A").point(lambda v: 255 if v > 64 else 0).getbbox()
    m = round(0.04 * (y1 - y0))
    crop = raw.crop((max(0, x0 - m), max(0, y0 - m), min(raw.width, x1 + m), min(raw.height, y1 + m)))
    w, h = a["size"]
    s = min(OBJ_H / (y1 - y0), (w * 0.92) / crop.width)
    crop = crop.resize((round(crop.width * s), round(crop.height * s)), Image.LANCZOS)
    canvas = Image.new("RGB", (w, h), (46, 94, 73))
    canvas.paste(crop, ((w - crop.width) // 2, (h - crop.height) // 2))
    out = ROOT / "B2" / name / f"{name}_B2_{seed}_input.png"
    out.parent.mkdir(parents=True, exist_ok=True)
    canvas.save(out)
    return out, s


def main():
    name = sys.argv[1]
    for seed in gen.ASSETS[name]["seeds"]:
        if gen.busy():
            print("PC busy, stopping"); return
        src, s = frame(name, seed)
        tag = f"{name}_B2_{seed}"
        wf = gen.qwen_wf(gen.ASSETS[name], upload(src), tag)
        exec_s, _, files = run(wf)
        gen.save(ROOT / "B2" / name, tag, wf, files, "30", "42", {
            "asset": name, "method": "B2: as B, but the A image is first cropped to the object and scaled so the object is about 900 px tall in the Qwen frame (input beside this file)",
            "source": f"A/{name}/{name}_A_{seed}.png", "framing_scale": round(s, 3), "sdxl_seed": seed, "qwen_seed": gen.QWEN_SEED,
            "steps": 4, "cfg": 1, "sampler": "euler simple", "shift": 3, "prompt": gen.TRACE.replace("{BG}", gen.BG_TEXT), "cut": "BiRefNet General"}, exec_s)
        print(tag, round(exec_s, 1), flush=True)


main()
