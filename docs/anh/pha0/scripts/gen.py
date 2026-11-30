import json
import sys
import time
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from comfy import run, upload

ROOT = Path(__file__).resolve().parent.parent
BG_TEXT = "muted dark green #2E5E49"

STYLE = "hand-painted watercolor and gouache storybook illustration on textured paper, soft wet-on-wet washes, visible paper grain inside the shapes, (thin warm brown-plum ink line:1.2), slightly broken delicate linework, soft painterly shading for volume, 2-3 gentle value steps, light from the upper left, chubby rounded huggable shapes, no sharp corners, muted warm colours, cozy children's book"
VIEW34 = "three-quarter view from slightly above, about 35 degrees, top surfaces visible, (single object centered, whole object visible, plain flat {BG} background:1.3), generous empty margin, nothing else"
EXTRA_NEG = ", table, shelf, wall, floor, plinth, pedestal, fruit, apple, cup, mug, bowl, plate, tray, cream teapot, white teapot, pink teapot, paper edge"
NEG = "thick outline, uniform outline, black outline, dark purple outline, sticker, sticker border, white border, die-cut, clip art, flat vector, icon style, cel shading, glossy plastic highlights, gradient sticker, 3d render, photo, realistic, pixel art, neon, oversaturated, ground shadow, cast shadow, drop shadow, puddle, steam, smoke, sparkles, glow halo, falling leaves, scenery, landscape, background painting, frame, border, text, letters, watermark, signature, cropped, multiple objects, blurry, muddy, dirty colours"
TRACE = "Keep exactly this painting: same shapes, same soft watercolor texture and paper grain, same colours. Only make these changes: remove any paint puddle and any shadow under the object; trace the object with a very thin, delicate warm brown-plum ink line that is slightly broken in places, thinner than a pencil line, never a thick sticker outline. Plain flat {BG} background, nothing else."

ASSETS = {
    "tram-am-tra": {
        "spec": "TRAM-01 (docs/anh/asset-spec/tram.md)",
        "content": "(a round chubby celadon teal glazed teapot:1.3) with a tiny cream crescent moon painted on it, (sitting on top of a small round lilac-grey stone charcoal stove:1.3), a few glowing carrot coals visible in the stove's front opening, lid closed, the whole object about as wide as tall, the stove mid value not black",
        "neg_extra": "",
        "size": (1024, 1024),
        "rabbits": 1.0,
        "seeds": [131001, 131002, 131003, 131004],
    },
    "cay": {
        "spec": "CN-01 (docs/anh/asset-spec/canh-nen.md)",
        "content": "(one single chubby round storybook tree:1.3) with (a soft round cloud-like moss green canopy:1.2) lit upper-left fading to deep leaf green, (a short sturdy plum-brown trunk:1.2), a few blush pink blossoms, whole tree from canopy top to trunk base, isolated, (empty plain flat muted dark green background:1.4)",
        "neg_extra": ", hills, mountains, sky, clouds, horizon, grass field, ground, path, several trees, forest, roots, animal, rabbit",
        "size": (832, 1216),
        "rabbits": 3.0,
        "seeds": [132001, 132002, 132003, 132004],
    },
    "den-da": {
        "spec": "DEN-02 (docs/anh/asset-spec/den-va-anh-sang.md)",
        "content": "(a small chubby japanese stone garden lantern of rounded lilac-grey stone:1.3), (a little square window in the top part:1.2), a rounded cap, a bit of moss, unlit, short and squat, isolated, (empty plain flat muted dark green background:1.4)",
        "neg_extra": ", green glow, neon, sharp corners, tall pagoda, pagoda roof, shrine, house, hills, sky, trees, bushes, grass field, ground, animal, rabbit, candle, flame",
        "size": (1024, 1024),
        "rabbits": 0.8,
        "seeds": [133001, 133002, 133003, 133004],
    },
}

QWEN_SEED = 74001


def positive(a):
    return f"{a['content']}, {VIEW34.replace('{BG}', BG_TEXT)}, {STYLE}"


def sdxl_wf(a, seed, ref_name, prefix):
    w, h = a["size"]
    return {
        "1": {"class_type": "CheckpointLoaderSimple", "inputs": {"ckpt_name": "sd_xl_base_1.0.safetensors"}},
        "2": {"class_type": "LoraLoader", "inputs": {"model": ["1", 0], "clip": ["1", 1], "lora_name": "watercolor_v1_sdxl.safetensors", "strength_model": 0.75, "strength_clip": 0.75}},
        "3": {"class_type": "IPAdapterModelLoader", "inputs": {"ipadapter_file": "ip-adapter-plus_sdxl_vit-h.safetensors"}},
        "4": {"class_type": "CLIPVisionLoader", "inputs": {"clip_name": "CLIP-ViT-H-14-laion2B-s32B-b79K.safetensors"}},
        "5": {"class_type": "LoadImage", "inputs": {"image": ref_name}},
        "6": {"class_type": "IPAdapterAdvanced", "inputs": {"model": ["2", 0], "ipadapter": ["3", 0], "image": ["5", 0], "clip_vision": ["4", 0], "weight": 0.30, "weight_type": "style transfer precise", "combine_embeds": "concat", "start_at": 0.0, "end_at": 1.0, "embeds_scaling": "V only"}},
        "7": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["2", 1], "text": positive(a)}},
        "8": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["2", 1], "text": NEG + a["neg_extra"] + EXTRA_NEG}},
        "9": {"class_type": "EmptyLatentImage", "inputs": {"width": w, "height": h, "batch_size": 1}},
        "10": {"class_type": "KSampler", "inputs": {"model": ["6", 0], "positive": ["7", 0], "negative": ["8", 0], "latent_image": ["9", 0], "seed": seed, "steps": 32, "cfg": 6.0, "sampler_name": "dpmpp_2m", "scheduler": "karras", "denoise": 1.0}},
        "11": {"class_type": "VAEDecode", "inputs": {"samples": ["10", 0], "vae": ["1", 2]}},
        "12": {"class_type": "SaveImage", "inputs": {"images": ["11", 0], "filename_prefix": "pha0/" + prefix}},
        "40": {"class_type": "LoadRembgByBiRefNetModel", "inputs": {"model": "General.safetensors", "device": "AUTO", "use_weight": False}},
        "41": {"class_type": "RembgByBiRefNet", "inputs": {"model": ["40", 0], "images": ["11", 0]}},
        "42": {"class_type": "SaveImage", "inputs": {"images": ["41", 0], "filename_prefix": "pha0/" + prefix + "_cut"}},
    }


def qwen_wf(a, src_name, prefix):
    w, h = a["size"]
    return {
        "1": {"class_type": "UNETLoader", "inputs": {"unet_name": "qwen_image_edit_2511_fp8mixed.safetensors", "weight_dtype": "default"}},
        "2": {"class_type": "CLIPLoader", "inputs": {"clip_name": "qwen_2.5_vl_7b_fp8_scaled.safetensors", "type": "qwen_image", "device": "default"}},
        "3": {"class_type": "VAELoader", "inputs": {"vae_name": "qwen_image_vae.safetensors"}},
        "4": {"class_type": "LoraLoaderModelOnly", "inputs": {"model": ["1", 0], "lora_name": "Qwen-Image-Edit-2511-Lightning-4steps-V1.0-bf16.safetensors", "strength_model": 1.0}},
        "5": {"class_type": "ModelSamplingAuraFlow", "inputs": {"model": ["4", 0], "shift": 3.0}},
        "6": {"class_type": "CFGNorm", "inputs": {"model": ["5", 0], "strength": 1.0}},
        "20": {"class_type": "EmptySD3LatentImage", "inputs": {"width": w, "height": h, "batch_size": 1}},
        "11": {"class_type": "LoadImage", "inputs": {"image": src_name}},
        "7": {"class_type": "TextEncodeQwenImageEditPlus", "inputs": {"clip": ["2", 0], "prompt": TRACE.replace("{BG}", BG_TEXT), "vae": ["3", 0], "image1": ["11", 0]}},
        "8": {"class_type": "TextEncodeQwenImageEditPlus", "inputs": {"clip": ["2", 0], "prompt": "", "vae": ["3", 0], "image1": ["11", 0]}},
        "9": {"class_type": "KSampler", "inputs": {"model": ["6", 0], "positive": ["7", 0], "negative": ["8", 0], "latent_image": ["20", 0], "seed": QWEN_SEED, "steps": 4, "cfg": 1.0, "sampler_name": "euler", "scheduler": "simple", "denoise": 1.0}},
        "10": {"class_type": "VAEDecode", "inputs": {"samples": ["9", 0], "vae": ["3", 0]}},
        "30": {"class_type": "SaveImage", "inputs": {"images": ["10", 0], "filename_prefix": "pha0/" + prefix}},
        "40": {"class_type": "LoadRembgByBiRefNetModel", "inputs": {"model": "General.safetensors", "device": "AUTO", "use_weight": False}},
        "41": {"class_type": "RembgByBiRefNet", "inputs": {"model": ["40", 0], "images": ["10", 0]}},
        "42": {"class_type": "SaveImage", "inputs": {"images": ["41", 0], "filename_prefix": "pha0/" + prefix + "_cut"}},
    }


def save(folder, tag, wf, files, raw_node, cut_node, info, exec_s):
    folder.mkdir(parents=True, exist_ok=True)
    (folder / f"{tag}.png").write_bytes(files[raw_node][0][1])
    (folder / f"{tag}_cut.png").write_bytes(files[cut_node][0][1])
    (folder / f"{tag}.workflow_api.json").write_text(json.dumps(wf, indent=2), encoding="utf-8")
    info = dict(info, seconds=round(exec_s, 1), time=time.strftime("%Y-%m-%d %H:%M:%S"))
    (folder / f"{tag}.txt").write_text("\n".join(f"{k}: {v}" for k, v in info.items()) + "\n", encoding="utf-8")
    with open(ROOT / "timings.tsv", "a", encoding="utf-8") as f:
        f.write(f"{tag}\t{exec_s:.1f}\n")


def busy():
    return Path(r"D:\Projects\.pc-busy").exists()


def main():
    stage = sys.argv[1]
    names = sys.argv[2:] or list(ASSETS)
    if stage == "a":
        ref = upload(ROOT / "ref" / "style-ref.png")
        for name in names:
            a = ASSETS[name]
            for seed in a["seeds"]:
                if busy():
                    print("PC busy, stopping"); return
                tag = f"{name}_A_{seed}"
                if (ROOT / "A" / name / f"{tag}.png").exists():
                    continue
                wf = sdxl_wf(a, seed, ref, tag)
                exec_s, _, files = run(wf)
                save(ROOT / "A" / name, tag, wf, files, "12", "42", {
                    "asset": name, "spec": a["spec"], "method": "A: SDXL base 1.0 + watercolor_v1_sdxl 0.75 + IP-Adapter Plus ViT-H style transfer precise 0.30 (ref/style-ref.png = rabbit B), no Qwen",
                    "seed": seed, "size": a["size"], "steps": 32, "cfg": 6, "sampler": "dpmpp_2m karras",
                    "positive": positive(a), "negative": NEG + a["neg_extra"] + EXTRA_NEG, "cut": "BiRefNet General"}, exec_s)
                print(tag, round(exec_s, 1), flush=True)
    if stage == "b":
        for name in names:
            a = ASSETS[name]
            for seed in a["seeds"]:
                if busy():
                    print("PC busy, stopping"); return
                tag = f"{name}_B_{seed}"
                if (ROOT / "B" / name / f"{tag}.png").exists():
                    continue
                src = upload(ROOT / "A" / name / f"{name}_A_{seed}.png")
                wf = qwen_wf(a, src, tag)
                exec_s, _, files = run(wf)
                save(ROOT / "B" / name, tag, wf, files, "30", "42", {
                    "asset": name, "spec": a["spec"], "method": "B: the A image above, then Qwen-Image-Edit-2511 fp8mixed + Lightning 4-step thin trace (prompt from _phong-cach.md)",
                    "source": f"A/{name}/{name}_A_{seed}.png", "sdxl_seed": seed, "qwen_seed": QWEN_SEED, "size": a["size"],
                    "steps": 4, "cfg": 1, "sampler": "euler simple", "shift": 3, "prompt": TRACE.replace("{BG}", BG_TEXT), "cut": "BiRefNet General"}, exec_s)
                print(tag, round(exec_s, 1), flush=True)


if __name__ == "__main__":
    main()
