import copy
import json
import sys
import time
from pathlib import Path

from PIL import Image

sys.path.insert(0, str(Path(__file__).parent))
import gen2
from comfy import run, upload

ROOT = Path(__file__).resolve().parent.parent
PHA0 = ROOT.parent / "13-pha0-ab"
BG_TEXT = gen2.BG_TEXT
MUST = "Keep exactly this painting: same shapes, same soft watercolor texture and paper grain, same colours, same thin warm brown-plum ink line that is slightly broken in places, never a thick sticker outline, no white border. Plain flat {BG} background, nothing else, no shadow."

ASSETS = {
    "den-long": {
        "spec": "DEN-01 (docs/anh/asset-spec/den-va-anh-sang.md)",
        "content": "(a tall slender warm plum-brown wooden garden post bent at the top into a small hook like a shepherd's crook:1.35), (one round soft paper lantern, a chubby paper ball lantern, hanging on a short cord from the hook:1.3), pale warm cream paper with soft honey-beige shading and thin bamboo ribs, a tiny crescent moon painted on the paper, (the lantern unlit:1.2), the post stands straight up directly on the ground, the whole thing from the hook to the post base filling the picture height",
        "neg_extra": ", glow, light rays, flame visible, metal pole, street lamp, lit lantern, glowing lantern, several lanterns, string lights, fence, sign, ground ball, mound, roots, pot, stone base, rock, grass, (metal lantern, oil lamp, hurricane lamp, glass, iron, brass, cage lantern, pagoda lantern, roof:1.3), tree, branch, (green post, grey post:1.2)",
        "size": (896, 1536),
        "qwen_size": (896, 1536),
        "qwen_input": "raw",
        "rabbits": 1.5,
        "seeds": [151011, 151012, 151013, 151014, 151015, 151016],
    },
    "bui": {
        "spec": "CN-02 (docs/anh/asset-spec/canh-nen.md)",
        "content": "(one single round leafy garden bush made of many tiny leaves, like a soft round boxwood shrub:1.35), (fresh moss green leaves, light mint-moss green in the light and deep leaf green in the shadows:1.3) lit upper-left, (a few tiny blush pink and cream five-petal flowers dotted on the bush:1.15), the bush sits directly on the ground, small in the picture with empty space around it, a little wider than tall",
        "neg_extra": ", tree, trunk, pot, planter, ground ball, earth ball, roots, root ball, mound of soil, island, several bushes, hedge row, bonsai, cream bush, pink bush, (succulent, rosette, echeveria, cabbage, lettuce, big leaves, large leaves, tall flower stems, daisies, carnations:1.3), (khaki, olive, beige, tan, yellow leaves, brown leaves, autumn, dry, sepia:1.3)",
        "size": (1024, 1024),
        "qwen_size": (1024, 1024),
        "qwen_input": "raw",
        "rabbits": 0.8,
        "seeds": [152011, 152012, 152013, 152014, 152015, 152016],
    },
}

TRAM_STATES = {
    "mo": "Take the lid off the teapot and lay it down flat on the stone stove's top rim, leaning against the teapot on the viewer's right; the open round mouth of the teapot shows a dark empty inside. The teapot, the stove and the embers stay exactly where they are. ",
    "ngam": "Set the teapot's lid slightly ajar, tilted a little up on one side, with a few fresh green tea leaves peeking out from the gap under the lid; the embers in the stove's opening glow a little brighter warm orange. No steam, no smoke. The teapot and the stove stay exactly where they are. ",
}
TRAM_RAW = PHA0 / "r2" / "B" / "tram-am-tra" / "tram-am-tra_B_141003.png"

LIT = "Make only the round paper lantern glow softly warm from inside, a pale cream centre fading to warm honey yellow #FFC866 at the paper's edge, the paper still hand-painted watercolor with paper grain. No light rays, no halo or glow outside the paper, the post, the arm and the background stay exactly the same. "


def busy():
    return Path(r"D:\Projects\.pc-busy").exists()


def guard():
    if busy():
        raise SystemExit("PC busy flag found, stopping before the next GPU step")


def save(folder, tag, wf, files, raw_node, cut_node, info, exec_s):
    folder.mkdir(parents=True, exist_ok=True)
    (folder / f"{tag}.png").write_bytes(files[raw_node][0][1])
    if cut_node:
        (folder / f"{tag}_cut.png").write_bytes(files[cut_node][0][1])
    (folder / f"{tag}.workflow_api.json").write_text(json.dumps(wf, indent=2), encoding="utf-8", newline="\n")
    info = dict(info, seconds=round(exec_s, 1), time=time.strftime("%Y-%m-%d %H:%M:%S"))
    (folder / f"{tag}.txt").write_text("\n".join(f"{k}: {v}" for k, v in info.items()) + "\n", encoding="utf-8", newline="\n")
    with open(ROOT / "timings.tsv", "a", encoding="utf-8") as f:
        f.write(f"{tag}\t{exec_s:.1f}\n")


def img2img(wf, block_name, denoise):
    wf["50"] = {"class_type": "LoadImage", "inputs": {"image": block_name}}
    wf["51"] = {"class_type": "VAEEncode", "inputs": {"pixels": ["50", 0], "vae": ["1", 2]}}
    wf["10"]["inputs"]["latent_image"] = ["51", 0]
    wf["10"]["inputs"]["denoise"] = denoise
    del wf["9"]
    return wf


def standing_a(name, seeds=None, denoise=None):
    a = ASSETS[name]
    ref = upload(ROOT / "ref" / gen2.IP["ref"])
    block = upload(ROOT / "blockout" / f"{name}.png") if denoise else None
    for seed in seeds or a["seeds"]:
        guard()
        tag = f"{name}_A_{seed}"
        folder = ROOT / "A" / name
        if (folder / f"{tag}.png").exists():
            continue
        wf = gen2.sdxl_wf(a, seed, ref, tag)
        if denoise:
            wf = img2img(wf, block, denoise)
        ex, _, files = run(wf)
        save(folder, tag, wf, files, "12", "42", {
            "asset": name, "spec": a["spec"], "blockout": f"blockout/{name}.png img2img denoise {denoise}" if denoise else "none (txt2img)", "step": "SDXL base 1.0 + watercolor_v1_sdxl 0.75 + IP-Adapter Plus ViT-H style transfer precise 0.5 from 40% of the steps (ref/style-ref-bluegrey.png)",
            "seed": seed, "size": a["size"], "steps": 32, "cfg": 6, "sampler": "dpmpp_2m karras",
            "positive": gen2.positive(a), "negative": gen2.NEG + a["neg_extra"], "cut": "BiRefNet General"}, ex)
        print(tag, round(ex, 1), flush=True)


def qwen_frame(src, size):
    raw = Image.open(src).convert("RGB")
    w, h = size
    k = min(w / raw.width, h / raw.height)
    raw = raw.resize((round(raw.width * k), round(raw.height * k)), Image.LANCZOS)
    canvas = Image.new("RGB", (w, h), (46, 94, 73))
    canvas.paste(raw, ((w - raw.width) // 2, (h - raw.height) // 2))
    return canvas


def standing_b(name, seeds=None):
    a = ASSETS[name]
    for seed in seeds or a["seeds"]:
        guard()
        tag = f"{name}_B_{seed}"
        folder = ROOT / "B" / name
        if (folder / f"{tag}.png").exists():
            continue
        inp = folder / f"{tag}_input.png"
        folder.mkdir(parents=True, exist_ok=True)
        qwen_frame(ROOT / "A" / name / f"{name}_A_{seed}.png", a["qwen_size"]).save(inp)
        wf = gen2.qwen_wf(a, upload(inp), tag)
        ex, _, files = run(wf)
        save(folder, tag, wf, files, "30", "42", {
            "asset": name, "spec": a["spec"], "step": "Qwen-Image-Edit-2511 fp8mixed + Lightning 4-step thin trace on the raw SDXL image (_phong-cach.md)",
            "source": f"A/{name}/{name}_A_{seed}.png", "sdxl_seed": seed, "qwen_seed": gen2.QWEN_SEED, "size": a["qwen_size"],
            "steps": 4, "cfg": 1, "sampler": "euler simple", "shift": 3, "prompt": gen2.trace_prompt(a), "cut": "BiRefNet General"}, ex)
        print(tag, round(ex, 1), flush=True)


def qwen_edit(src_name, prompt, seed, prefix, size):
    a = {"size": size, "qwen_size": size}
    wf = gen2.qwen_wf(a, src_name, prefix)
    wf["7"]["inputs"]["prompt"] = prompt
    wf["9"]["inputs"]["seed"] = seed
    return wf


def tram_states(seeds):
    name = upload(TRAM_RAW)
    folder = ROOT / "B" / "tram-am-tra"
    for state, edit in TRAM_STATES.items():
        prompt = edit + MUST.replace("{BG}", BG_TEXT)
        for q in seeds:
            guard()
            tag = f"tram-am-tra_{state}_141003_{q}"
            if (folder / f"{tag}.png").exists():
                continue
            wf = qwen_edit(name, prompt, q, tag, (1024, 1024))
            ex, _, files = run(wf)
            save(folder, tag, wf, files, "30", "42", {
                "asset": "tram-am-tra", "spec": "TRAM-01 state " + state, "step": "Qwen-Image-Edit-2511 content edit on the approved closed-lid station (pha 0 141003, full 1024 frame), edit sentence + the mandatory Qwen sentence of _phong-cach.md",
                "source": "13-pha0-ab/r2/B/tram-am-tra/tram-am-tra_B_141003.png", "qwen_seed": q, "size": (1024, 1024),
                "steps": 4, "cfg": 1, "sampler": "euler simple", "shift": 3, "prompt": prompt, "cut": "BiRefNet General"}, ex)
            print(tag, round(ex, 1), flush=True)


TREE_RAW = PHA0 / "r3" / "green" / "B" / "cay" / "cay_B_142109.png"
BUSH_FROM_TREE = "Turn this tree into one small low round flowering garden bush in exactly the same painting style: no trunk and no branches showing, just one chubby rounded mound made of the same soft clusters of leaves, a little wider than tall, sitting directly on the ground, lit from the upper left, with a few tiny blush pink and cream flowers dotted on it. Leave plenty of empty background around it. "


def bush_from_tree(qseeds):
    name = upload(TREE_RAW)
    folder = ROOT / "B" / "bui"
    prompt = BUSH_FROM_TREE + MUST.replace("{BG}", BG_TEXT)
    for q in qseeds:
        guard()
        tag = f"bui_tu-cay_142109_{q}"
        if (folder / f"{tag}.png").exists():
            continue
        wf = qwen_edit(name, prompt, q, tag, (1024, 1024))
        ex, _, files = run(wf)
        save(folder, tag, wf, files, "30", "42", {
            "asset": "bui", "spec": "CN-02", "step": "Qwen-Image-Edit-2511 content edit from the approved, traced pha 0 tree (142109 before its scripted recolour): canopy into a low bush, edit sentence + the mandatory Qwen sentence",
            "source": "13-pha0-ab/r3/green/B/cay/cay_B_142109.png", "qwen_seed": q, "size": (1024, 1024),
            "steps": 4, "cfg": 1, "sampler": "euler simple", "shift": 3, "prompt": prompt, "cut": "BiRefNet General"}, ex)
        print(tag, round(ex, 1), flush=True)


def lantern_lit(seed, qseeds):
    src = ROOT / "B" / "den-long" / f"den-long_B_{seed}.png"
    name = upload(src)
    folder = ROOT / "B" / "den-long-sang"
    prompt = LIT + MUST.replace("{BG}", BG_TEXT)
    for q in qseeds:
        guard()
        tag = f"den-long_sang_{seed}_{q}"
        if (folder / f"{tag}.png").exists():
            continue
        wf = qwen_edit(name, prompt, q, tag, ASSETS["den-long"]["qwen_size"])
        ex, _, files = run(wf)
        save(folder, tag, wf, files, "30", "42", {
            "asset": "den-long", "spec": "DEN-01 lit paper layer", "step": "Qwen-Image-Edit-2511 on the gated unlit lantern post, then the paper is taken out by image difference (scripts/layers.py)",
            "source": f"B/den-long/den-long_B_{seed}.png", "qwen_seed": q, "size": ASSETS["den-long"]["qwen_size"],
            "steps": 4, "cfg": 1, "sampler": "euler simple", "shift": 3, "prompt": prompt, "cut": "BiRefNet General"}, ex)
        print(tag, round(ex, 1), flush=True)


if __name__ == "__main__":
    cmd = sys.argv[1]
    if cmd == "a":
        for n in sys.argv[2:]:
            standing_a(n)
    elif cmd == "i2i":
        name, denoise = sys.argv[2], float(sys.argv[3])
        standing_a(name, [int(x) for x in sys.argv[4:]], denoise)
    elif cmd == "b":
        standing_b(sys.argv[2], [int(x) for x in sys.argv[3:]] or None)
    elif cmd == "tram":
        tram_states([int(s) for s in sys.argv[2:]] or [76001, 76002, 76003, 76004])
    elif cmd == "bush-tree":
        bush_from_tree([int(x) for x in sys.argv[2:]])
    elif cmd == "lit":
        lantern_lit(int(sys.argv[2]), [int(s) for s in sys.argv[3:]] or [77001, 77002, 77003])
