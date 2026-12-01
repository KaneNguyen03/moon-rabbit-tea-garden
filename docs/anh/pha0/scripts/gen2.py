import io
import json
import sys
import time
from pathlib import Path

from PIL import Image

sys.path.insert(0, str(Path(__file__).parent))
from comfy import run, upload

ROOT = Path(__file__).resolve().parent.parent
R2 = ROOT / "r2"
BG_TEXT = "muted dark green #2E5E49"

STYLE = "hand-painted watercolor and gouache storybook illustration on textured paper, soft wet-on-wet washes, visible paper grain inside the shapes, matte unvarnished paint, soft painterly shading for volume, 2-3 gentle value steps, light from the upper left, chubby rounded huggable shapes, no sharp corners, muted warm colours, cozy children's book"
VIEW34 = "three-quarter view from slightly above, about 35 degrees, top surfaces visible, (single object centered, whole object visible, plain flat {BG} background:1.3), generous empty margin, nothing else"
NEG = "thick outline, uniform outline, black outline, dark purple outline, sticker, sticker border, white border, die-cut, clip art, flat vector, icon style, cel shading, (glossy, shiny, specular highlights, reflections, porcelain shine, glazed shine, varnish:1.3), gradient sticker, 3d render, photo, realistic, pixel art, neon, oversaturated, ground shadow, cast shadow, drop shadow, puddle, steam, smoke, sparkles, glow halo, falling leaves, scenery, landscape, background painting, frame, border, text, letters, watermark, signature, cropped, multiple objects, blurry, muddy, dirty colours, table, shelf, wall, floor, plinth, pedestal, paper edge, hills, sky, animal, rabbit, cream colored object"
TRACE = "Keep exactly this painting: same shapes, same soft watercolor texture and paper grain, same colours. Only make these changes: remove any paint puddle and any shadow under the object; trace the object with a very thin, delicate warm brown-plum ink line that is slightly broken in places, thinner than a pencil line, never a thick sticker outline. Do not add any other lines inside the shapes, no cracks. Plain flat {BG} background, nothing else."

ASSETS = {
    "tram-am-tra": {
        "spec": "TRAM-01 (docs/anh/asset-spec/tram.md)",
        "content": "(a round chubby teapot with matte celadon teal glaze:1.35), soft unglazed-looking matte surface, a tiny cream crescent moon painted on its side, lid closed, short spout, small loop handle, standing alone",
        "neg_extra": ", kettle, wire handle, metal handle, cup, saucer, tray, fruit, oranges, orange fruit, carrot, vase, jug, second teapot, chimney, brick oven, green stove, flowers, lilac flowers, bowls, (iron stove, oven, oven door, stove door, chimney pipe, flames, fire, metal:1.3)",
        "size": (1024, 1024),
        "rabbits": 1.0,
        "qwen_add": "Place the teapot on top of a small round clay charcoal stove of soft muted cool grey stone (a light grey with a barely visible mauve cast, mostly grey), a little wider than the teapot and about as tall as the teapot, mottled uneven watercolor washes with paper grain like the teapot, darker slate grey on the lower right, a small arched opening at the front with a few dim glowing red-orange embers and no flames; the stove is painted in exactly the same loose soft matte watercolor style as the teapot, not flat, not purple, not lavender; the teapot and stove together are about as wide as tall. ",
        "seeds": [141001, 141002, 141003, 141004, 141005, 141006],
    },
    "cay": {
        "spec": "CN-01 (docs/anh/asset-spec/canh-nen.md)",
        "content": "(one single chubby round storybook tree:1.3), (a big soft round cloud-like canopy of moss green and deep leaf green:1.3) lit upper-left, (a short sturdy warm plum-brown wooden trunk standing directly on the ground:1.2), a few tiny blush pink blossoms, the whole tree from the canopy top to the trunk base filling the picture height",
        "neg_extra": ", ground ball, earth ball, floating, roots, root ball, pot, mound, island, several trees, forest, bonsai, cream canopy, beige canopy, pink canopy",
        "size": (896, 1536),
        "qwen_size": (1152, 1984),
        "qwen_input": "raw",
        "rabbits": 3.0,
        "seeds": [142001, 142002, 142003, 142004, 142005, 142006, 142007, 142008, 142009, 142010],
    },
    "den-da": {
        "spec": "DEN-02 (docs/anh/asset-spec/den-va-anh-sang.md)",
        "content": "(a small chubby japanese stone garden lantern carved from lilac-grey granite:1.35), cool grey stone with a faint lilac tint, (no green on the stone:1.2), (a little dark square window in the top part, unlit, dark inside:1.25), a rounded stone cap, short and squat",
        "neg_extra": ", lit window, glowing window, light inside, candle, flame, fire, metal lantern, glass, cream stone, beige stone, sandstone, wooden lantern, pagoda roof, tall pagoda, green glow, moss, green stone, jade, cracks",
        "size": (1024, 1024),
        "qwen_size": (1024, 1024),
        "qwen_input": "raw",
        "rabbits": 0.8,
        "seeds": [143001, 143002, 143003, 143004, 143005, 143006],
    },
}

IP = {"ref": "style-ref-bluegrey.png", "weight": 0.5, "type": "style transfer precise", "start": 0.4}
QWEN_SEED = 74001


def positive(a):
    return f"{a['content']}, {VIEW34.replace('{BG}', BG_TEXT)}, {STYLE}"


def sdxl_wf(a, seed, ref_name, prefix, ip=IP):
    w, h = a["size"]
    wf = {
        "1": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": "sd_xl_base_1.0.safetensors"}},
        "2": {"class_type": "LoraLoader", "inputs": {"model": ["1", 0], "clip": ["1", 1], "lora_name": "watercolor_v1_sdxl.safetensors", "strength_model": 0.75, "strength_clip": 0.75}},
        "3": {"class_type": "IPAdapterModelLoader", "inputs": {"ipadapter_file": "ip-adapter-plus_sdxl_vit-h.safetensors"}},
        "4": {"class_type": "CLIPVisionLoader", "inputs": {"clip_name": "CLIP-ViT-H-14-laion2B-s32B-b79K.safetensors"}},
        "5": {"class_type": "LoadImage", "inputs": {"image": ref_name}},
        "6": {"class_type": "IPAdapterAdvanced", "inputs": {"model": ["2", 0], "ipadapter": ["3", 0], "image": ["5", 0], "clip_vision": ["4", 0], "weight": ip["weight"], "weight_type": ip["type"], "combine_embeds": "concat", "start_at": ip.get("start", 0.0), "end_at": 1.0, "embeds_scaling": "V only"}},
        "7": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["2", 1], "text": positive(a)}},
        "8": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["2", 1], "text": NEG + a["neg_extra"]}},
        "9": {"class_type": "EmptyLatentImage", "inputs": {"width": w, "height": h, "batch_size": 1}},
        "10": {"class_type": "KSampler", "inputs": {"model": ["6", 0], "positive": ["7", 0], "negative": ["8", 0], "latent_image": ["9", 0], "seed": seed, "steps": 32, "cfg": 6.0, "sampler_name": "dpmpp_2m", "scheduler": "karras", "denoise": 1.0}},
        "11": {"class_type": "VAEDecode", "inputs": {"samples": ["10", 0], "vae": ["1", 2]}},
        "12": {"class_type": "SaveImage", "inputs": {"images": ["11", 0], "filename_prefix": "pha0r2/" + prefix}},
        "40": {"class_type": "LoadRembgByBiRefNetModel", "inputs": {"model": "General.safetensors", "device": "AUTO", "use_weight": False}},
        "41": {"class_type": "RembgByBiRefNet", "inputs": {"model": ["40", 0], "images": ["11", 0]}},
        "42": {"class_type": "SaveImage", "inputs": {"images": ["41", 0], "filename_prefix": "pha0r2/" + prefix + "_cut"}},
    }
    if ip["weight"] == 0:
        wf["10"]["inputs"]["model"] = ["2", 0]
        for k in ("3", "4", "5", "6"):
            del wf[k]
    return wf


def flat_input(name, seed):
    a = ASSETS[name]
    import process
    from PIL import ImageFilter
    if a.get("qwen_input") == "raw":
        raw = Image.open(R2 / "A" / name / f"{name}_A_{seed}.png").convert("RGB")
        w, h = a["qwen_size"]
        k = min(w / raw.width, h / raw.height)
        raw = raw.resize((round(raw.width * k), round(raw.height * k)), Image.LANCZOS)
        canvas = Image.new("RGB", (w, h), (46, 94, 73))
        canvas.paste(raw, ((w - raw.width) // 2, (h - raw.height) // 2))
        out = R2 / "B" / name / f"{name}_B_{seed}_input.png"
        out.parent.mkdir(parents=True, exist_ok=True)
        canvas.save(out)
        return out
    if a.get("clean_edge", True):
        cut = process.clean(Image.open(R2 / "A" / name / f"{name}_A_{seed}.png"), Image.open(R2 / "A" / name / f"{name}_A_{seed}_cut.png"))
        alpha = cut.getchannel("A").point(lambda v: 255 if v > 128 else 0).filter(ImageFilter.MinFilter(5)).filter(ImageFilter.GaussianBlur(1))
        cut.putalpha(alpha)
    else:
        cut = Image.open(R2 / "A" / name / f"{name}_A_{seed}_cut.png").convert("RGBA")
    w, h = a.get("qwen_size", a["size"])
    box = cut.getchannel("A").point(lambda v: 255 if v > 64 else 0).getbbox()
    obj = cut.crop(box)
    k = a["qwen_obj_h"] / obj.height if "qwen_obj_h" in a else (h / a["size"][1] if "qwen_size" in a else 1.0)
    obj = obj.resize((round(obj.width * k), round(obj.height * k)), Image.LANCZOS) if k != 1.0 else obj
    canvas = Image.new("RGBA", (w, h), (46, 94, 73, 255))
    canvas.alpha_composite(obj, ((w - obj.width) // 2, (h - obj.height) // 2))
    out = R2 / "B" / name / f"{name}_B_{seed}_input.png"
    out.parent.mkdir(parents=True, exist_ok=True)
    canvas.convert("RGB").save(out)
    return out


def trace_prompt(a):
    return (a.get("qwen_add", "") + TRACE).replace("{BG}", BG_TEXT)


def qwen_wf(a, src_name, prefix):
    w, h = a.get("qwen_size", a["size"])
    return {
        "1": {"class_type": "UNETLoader", "inputs": {"unet_name": "qwen_image_edit_2511_fp8mixed.safetensors", "weight_dtype": "default"}},
        "2": {"class_type": "CLIPLoader", "inputs": {"clip_name": "qwen_2.5_vl_7b_fp8_scaled.safetensors", "type": "qwen_image", "device": "default"}},
        "3": {"class_type": "VAELoader", "inputs": {"vae_name": "qwen_image_vae.safetensors"}},
        "4": {"class_type": "LoraLoaderModelOnly", "inputs": {"model": ["1", 0], "lora_name": "Qwen-Image-Edit-2511-Lightning-4steps-V1.0-bf16.safetensors", "strength_model": 1.0}},
        "5": {"class_type": "ModelSamplingAuraFlow", "inputs": {"model": ["4", 0], "shift": 3.0}},
        "6": {"class_type": "CFGNorm", "inputs": {"model": ["5", 0], "strength": 1.0}},
        "20": {"class_type": "EmptySD3LatentImage", "inputs": {"width": w, "height": h, "batch_size": 1}},
        "11": {"class_type": "LoadImage", "inputs": {"image": src_name}},
        "7": {"class_type": "TextEncodeQwenImageEditPlus", "inputs": {"clip": ["2", 0], "prompt": trace_prompt(a), "vae": ["3", 0], "image1": ["11", 0]}},
        "8": {"class_type": "TextEncodeQwenImageEditPlus", "inputs": {"clip": ["2", 0], "prompt": "", "vae": ["3", 0], "image1": ["11", 0]}},
        "9": {"class_type": "KSampler", "inputs": {"model": ["6", 0], "positive": ["7", 0], "negative": ["8", 0], "latent_image": ["20", 0], "seed": QWEN_SEED, "steps": 4, "cfg": 1.0, "sampler_name": "euler", "scheduler": "simple", "denoise": 1.0}},
        "10": {"class_type": "VAEDecode", "inputs": {"samples": ["9", 0], "vae": ["3", 0]}},
        "30": {"class_type": "SaveImage", "inputs": {"images": ["10", 0], "filename_prefix": "pha0r2/" + prefix}},
        "40": {"class_type": "LoadRembgByBiRefNetModel", "inputs": {"model": "General.safetensors", "device": "AUTO", "use_weight": False}},
        "41": {"class_type": "RembgByBiRefNet", "inputs": {"model": ["40", 0], "images": ["10", 0]}},
        "42": {"class_type": "SaveImage", "inputs": {"images": ["41", 0], "filename_prefix": "pha0r2/" + prefix + "_cut"}},
    }


def save(folder, tag, wf, files, raw_node, cut_node, info, exec_s):
    folder.mkdir(parents=True, exist_ok=True)
    (folder / f"{tag}.png").write_bytes(files[raw_node][0][1])
    (folder / f"{tag}_cut.png").write_bytes(files[cut_node][0][1])
    (folder / f"{tag}.workflow_api.json").write_text(json.dumps(wf, indent=2), encoding="utf-8", newline="\n")
    info = dict(info, seconds=round(exec_s, 1), time=time.strftime("%Y-%m-%d %H:%M:%S"))
    (folder / f"{tag}.txt").write_text("\n".join(f"{k}: {v}" for k, v in info.items()) + "\n", encoding="utf-8", newline="\n")
    with open(ROOT / "timings.tsv", "a", encoding="utf-8") as f:
        f.write(f"{tag}\t{exec_s:.1f}\n")


def busy():
    return Path(r"D:\Projects\.pc-busy").exists()


def stage_a(names):
    ref = upload(ROOT / "ref" / IP["ref"])
    for name in names:
        a = ASSETS[name]
        for seed in a["seeds"]:
            if busy():
                print("PC busy, stopping"); return False
            tag = f"{name}_A_{seed}"
            if (R2 / "A" / name / f"{tag}.png").exists():
                continue
            wf = sdxl_wf(a, seed, ref, tag)
            exec_s, _, files = run(wf)
            save(R2 / "A" / name, tag, wf, files, "12", "42", {
                "asset": name, "spec": a["spec"], "method": f"A: SDXL base 1.0 + watercolor_v1_sdxl 0.75 + IP-Adapter Plus ViT-H {IP['type']} {IP['weight']} from step fraction {IP['start']} (ref/{IP['ref']}), no Qwen",
                "seed": seed, "size": a["size"], "steps": 32, "cfg": 6, "sampler": "dpmpp_2m karras",
                "positive": positive(a), "negative": NEG + a["neg_extra"], "cut": "BiRefNet General"}, exec_s)
            print(tag, round(exec_s, 1), flush=True)
    return True


def stage_b(names):
    for name in names:
        a = ASSETS[name]
        for seed in a["seeds"]:
            if busy():
                print("PC busy, stopping"); return False
            tag = f"{name}_B_{seed}"
            if (R2 / "B" / name / f"{tag}.png").exists():
                continue
            src = upload(flat_input(name, seed))
            wf = qwen_wf(a, src, tag)
            exec_s, _, files = run(wf)
            save(R2 / "B" / name, tag, wf, files, "30", "42", {
                "asset": name, "spec": a["spec"], "method": ("B: the raw A image scaled into the Qwen frame (input beside this file)" if a.get("qwen_input") == "raw" else "B: the A cutout (BiRefNet, edge colour cleaned, alpha eroded 2 px) placed on flat #2E5E49 (input beside this file)") + ", then Qwen-Image-Edit-2511 fp8mixed + Lightning 4-step thin trace (prompt from _phong-cach.md, round 2)",
                "source": f"r2/A/{name}/{name}_A_{seed}.png", "sdxl_seed": seed, "qwen_seed": QWEN_SEED, "size": a.get("qwen_size", a["size"]),
                "steps": 4, "cfg": 1, "sampler": "euler simple", "shift": 3, "prompt": trace_prompt(a), "cut": "BiRefNet General"}, exec_s)
            print(tag, round(exec_s, 1), flush=True)
    return True


def sweep(name, seed, trials):
    out = R2 / "_sweep"
    out.mkdir(parents=True, exist_ok=True)
    a = ASSETS[name]
    tiles = []
    for label, ip in trials:
        ref = upload(ROOT / "ref" / ip["ref"]) if ip["weight"] else None
        wf = sdxl_wf(a, seed, ref, f"sweep_{name}_{label}", ip)
        _, _, files = run(wf)
        data = files["12"][0][1]
        (out / f"{name}_{seed}_{label}.png").write_bytes(data)
        (out / f"{name}_{seed}_{label}.workflow_api.json").write_text(json.dumps(wf, indent=2), encoding="utf-8", newline="\n")
        im = Image.open(io.BytesIO(data)).convert("RGB")
        tiles.append(im.resize((320, round(320 * im.height / im.width))))
        print(label, flush=True)
    sheet = Image.new("RGB", (320 * len(tiles), tiles[0].height))
    for i, t in enumerate(tiles):
        sheet.paste(t, (320 * i, 0))
    sheet.save(ROOT / "_peek.png")


if __name__ == "__main__":
    cmd = sys.argv[1]
    names = sys.argv[2:] or list(ASSETS)
    if cmd == "a":
        stage_a(names)
    elif cmd == "b":
        stage_b(names)
