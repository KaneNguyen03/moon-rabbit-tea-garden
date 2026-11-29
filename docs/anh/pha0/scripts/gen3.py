import copy
import json
import sys
from pathlib import Path

from PIL import Image, ImageFilter

sys.path.insert(0, str(Path(__file__).parent))
import gen2
import process as P
from comfy import run, upload

ROOT = Path(__file__).resolve().parent.parent
R3 = ROOT / "r3"

LANTERN = copy.deepcopy(gen2.ASSETS["den-da"])
LANTERN["content"] = "(a small chubby japanese stone garden lantern carved from cool grey stone with a faint violet tint:1.35), light cool grey granite with a faint violet tint, darker slate grey with a faint violet tint in the shadows, (no green on the stone:1.2), (a little dark square window in the top part, unlit, dark inside:1.25), a rounded stone cap, short and squat"
LANTERN["neg_extra"] = LANTERN["neg_extra"] + ", olive, khaki, green grey, sage, purple, lavender, violet stone, mauve"

RECOLOUR = "Change only the colour of the stone: paint all of the stone a light cool grey with a faint violet tint, like #A79FB0 in the light and #6E6680 in the shadows, with no green and no olive. Keep exactly everything else: the same shapes, the same thin warm brown-plum ink lines, the same soft watercolor washes and paper grain, the dark unlit window, and the same plain flat muted dark green #2E5E49 background."

TREE = copy.deepcopy(gen2.ASSETS["cay"])
TREE["qwen_size"] = (896, 1536)
TREE["qwen_input"] = "raw"
TREE["rabbits"] = 2.8


def lantern_a(seeds):
    ref = upload(ROOT / "ref" / gen2.IP["ref"])
    for seed in seeds:
        if gen2.busy():
            raise SystemExit("PC busy")
        tag = f"den-da_A_{seed}"
        wf = gen2.sdxl_wf(LANTERN, seed, ref, tag)
        ex, _, files = run(wf)
        gen2.save(R3 / "A" / "den-da", tag, wf, files, "12", "42", {
            "asset": "den-da", "method": "A: SDXL, stone named 'cool grey stone with a faint violet tint', no 'lilac'", "seed": seed,
            "positive": gen2.positive(LANTERN), "negative": gen2.NEG + LANTERN["neg_extra"]}, ex)
        print(tag, round(ex, 1), flush=True)


def lantern_b(seeds):
    for seed in seeds:
        if gen2.busy():
            raise SystemExit("PC busy")
        tag = f"den-da_B_{seed}"
        src = upload(R3 / "A" / "den-da" / f"den-da_A_{seed}.png")
        wf = gen2.qwen_wf(LANTERN, src, tag)
        ex, _, files = run(wf)
        gen2.save(R3 / "B" / "den-da", tag, wf, files, "30", "42", {
            "asset": "den-da", "method": "B: raw A image (violet-tint prompt), then Qwen thin trace (spec prompt)", "sdxl_seed": seed,
            "qwen_seed": gen2.QWEN_SEED, "prompt": gen2.trace_prompt(LANTERN)}, ex)
        print(tag, round(ex, 1), flush=True)


def recolour(src_dir, seed, qseeds):
    raw = src_dir / f"den-da_B_{seed}.png"
    cut = Image.open(src_dir / f"den-da_B_{seed}_cut.png").convert("RGBA")
    name = upload(raw)
    out = R3 / "recolour" / "den-da"
    for q in qseeds:
        if gen2.busy():
            raise SystemExit("PC busy")
        tag = f"den-da_B_{seed}_recolour_{q}"
        wf = gen2.qwen_wf(LANTERN, name, tag)
        wf["7"]["inputs"]["prompt"] = RECOLOUR
        wf["9"]["inputs"]["seed"] = q
        ex, _, files = run(wf)
        out.mkdir(parents=True, exist_ok=True)
        (out / f"{tag}_qwen.png").write_bytes(files["30"][0][1])
        (out / f"{tag}.workflow_api.json").write_text(json.dumps(wf, indent=2), encoding="utf-8", newline="\n")
        base = Image.open(raw).convert("RGB")
        new = Image.open(out / f"{tag}_qwen.png").convert("RGB").resize(base.size, Image.LANCZOS)
        inner = cut.getchannel("A").point(lambda v: 255 if v > 128 else 0).filter(ImageFilter.MinFilter(9)).filter(ImageFilter.GaussianBlur(1.5))
        merged = Image.composite(new, base, inner)
        merged.save(out / f"{tag}.png")
        cut.save(out / f"{tag}_cut.png")
        (out / f"{tag}.txt").write_text("\n".join([
            "asset: den-da", f"method: Qwen recolour of the stone in r2 B {seed}, masked: Qwen pixels only inside the object alpha eroded 4 px, so the gated outer line stays",
            f"source: {raw.relative_to(ROOT).as_posix()}", f"qwen_seed: {q}", f"prompt: {RECOLOUR}", f"seconds: {round(ex, 1)}"]) + "\n", encoding="utf-8", newline="\n")
        print(tag, round(ex, 1), flush=True)


def tree_b(seeds):
    gen2.ASSETS["cay_r3"] = TREE
    for seed in seeds:
        if gen2.busy():
            raise SystemExit("PC busy")
        tag = f"cay_B_{seed}"
        raw = Image.open(gen2.R2 / "A" / "cay" / f"cay_A_{seed}.png").convert("RGB")
        w, h = TREE["qwen_size"]
        k = min(w / raw.width, h / raw.height)
        raw = raw.resize((round(raw.width * k), round(raw.height * k)), Image.LANCZOS)
        canvas = Image.new("RGB", (w, h), (46, 94, 73))
        canvas.paste(raw, ((w - raw.width) // 2, (h - raw.height) // 2))
        inp = R3 / "B" / "cay" / f"{tag}_input.png"
        inp.parent.mkdir(parents=True, exist_ok=True)
        canvas.save(inp)
        wf = gen2.qwen_wf(TREE, upload(inp), tag)
        ex, _, files = run(wf)
        gen2.save(R3 / "B" / "cay", tag, wf, files, "30", "42", {
            "asset": "cay", "method": "B: raw A image at its own 896x1536, Qwen thin trace (spec prompt) at 896x1536, sized to 2.8 rabbits (1256 px)",
            "sdxl_seed": seed, "qwen_seed": gen2.QWEN_SEED, "prompt": gen2.trace_prompt(TREE)}, ex)
        print(tag, round(ex, 1), flush=True)


def finish(folder, target):
    for raw in sorted(folder.glob("*.png")):
        if raw.stem.endswith(("_cut", "_src", "_input", "_qwen")):
            continue
        cut = raw.with_name(raw.stem + "_cut.png")
        c = P.clean(Image.open(raw), Image.open(cut))
        o, _ = P.to_height(P.bleed(c), target)
        o.save(raw.with_name(raw.stem + "_src.png"))


if __name__ == "__main__":
    cmd = sys.argv[1]
    if cmd == "lantern":
        seeds = [143001, 143002, 143003, 143004, 143005, 143006]
        lantern_a(seeds)
        lantern_b(seeds)
        finish(R3 / "B" / "den-da", 360)
    elif cmd == "recolour":
        recolour(gen2.R2 / "B" / "den-da", 143001, [75001, 75002, 75003])
        recolour(gen2.R2 / "B" / "den-da", 143002, [75001, 75002])
        finish(R3 / "recolour" / "den-da", 360)
    elif cmd == "tree":
        tree_b([142001 + i for i in range(10)])
        finish(R3 / "B" / "cay", 1256)


TREE_RECOLOUR = "Change only the colours of the tree: paint the leafy canopy in fresh moss green like #6FBF8A where the light from the upper left hits it, fading to deep leaf green like #2E5E49 in the shadows, no khaki, no olive, no beige, no yellow; paint the trunk and branches warm plum-brown like #6E4A44; keep the few tiny blush pink blossoms. Keep exactly everything else: the same shapes, the same thin warm brown-plum ink lines, the same soft watercolor washes and paper grain, and the same plain flat muted dark green #2E5E49 background."


def recolour_tree(seed, qseeds):
    raw = R3 / "B" / "cay" / f"cay_B_{seed}.png"
    cut = Image.open(R3 / "B" / "cay" / f"cay_B_{seed}_cut.png").convert("RGBA")
    name = upload(raw)
    out = R3 / "recolour" / "cay"
    for q in qseeds:
        if gen2.busy():
            raise SystemExit("PC busy")
        tag = f"cay_B_{seed}_recolour_{q}"
        wf = gen2.qwen_wf(TREE, name, tag)
        wf["7"]["inputs"]["prompt"] = TREE_RECOLOUR
        wf["9"]["inputs"]["seed"] = q
        ex, _, files = run(wf)
        out.mkdir(parents=True, exist_ok=True)
        (out / f"{tag}_qwen.png").write_bytes(files["30"][0][1])
        (out / f"{tag}.workflow_api.json").write_text(json.dumps(wf, indent=2), encoding="utf-8", newline="\n")
        base = Image.open(raw).convert("RGB")
        new = Image.open(out / f"{tag}_qwen.png").convert("RGB").resize(base.size, Image.LANCZOS)
        inner = cut.getchannel("A").point(lambda v: 255 if v > 128 else 0).filter(ImageFilter.MinFilter(9)).filter(ImageFilter.GaussianBlur(1.5))
        Image.composite(new, base, inner).save(out / f"{tag}.png")
        cut.save(out / f"{tag}_cut.png")
        (out / f"{tag}.txt").write_text("\n".join([
            "asset: cay", f"method: Qwen recolour of the r3 B {seed} tree, masked: Qwen pixels only inside the object alpha eroded 4 px, so the gated outer line stays",
            f"source: {raw.relative_to(ROOT).as_posix()}", f"qwen_seed: {q}", f"prompt: {TREE_RECOLOUR}", f"seconds: {round(ex, 1)}"]) + "\n", encoding="utf-8", newline="\n")
        print(tag, round(ex, 1), flush=True)


def recomposite_keep_line(folder, prefix):
    import numpy as np
    from scipy import ndimage
    for qpath in sorted(folder.glob(f"{prefix}*_recolour_*_qwen.png")):
        tag = qpath.stem[:-5]
        seed = tag.split("_")[2]
        raw = R3 / "B" / "cay" / f"cay_B_{seed}.png"
        base = np.array(Image.open(raw).convert("RGB")).astype(np.float32)
        new = np.array(Image.open(qpath).convert("RGB").resize((base.shape[1], base.shape[0]), Image.LANCZOS)).astype(np.float32)
        alpha = np.array(Image.open(folder / f"{tag}_cut.png").convert("RGBA"))[..., 3] > 128
        depth = ndimage.distance_transform_edt(alpha)
        lum = base @ np.array([0.299, 0.587, 0.114], np.float32)
        ink = (np.sqrt(((base - [126, 63, 60]) ** 2).sum(-1)) < 75) | ((base[..., 0] - base[..., 1] >= 35) & (lum < 120))
        keep = ink & (depth <= 10) | ~alpha
        keep = ndimage.binary_dilation(keep & alpha, iterations=0) | ~alpha if False else keep
        out = np.where(keep[..., None], base, new)
        Image.fromarray(out.astype(np.uint8)).save(folder / f"{tag}.png")
        (folder / f"{tag}.txt").write_text((folder / f"{tag}.txt").read_text(encoding="utf-8").replace(
            "masked: Qwen pixels only inside the object alpha eroded 4 px, so the gated outer line stays",
            "masked: Qwen pixels everywhere inside the object except the original ink-line pixels within 10 px of the edge, so the gated outer line stays"), encoding="utf-8", newline="\n")
        print(tag)
