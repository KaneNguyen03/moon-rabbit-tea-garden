import json
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
from comfy import run, upload

ROOT = Path(__file__).resolve().parent.parent
CLIPS = ROOT / "clips"

STYLE = (
    "Hand-painted watercolor storybook illustration, soft cream bunny with thin warm brown-plum ink outline, "
    "flat plain muted blue-grey background that never changes, static camera, no camera movement, no zoom, "
    "the drawing style, colours and line stay exactly the same in every frame."
)
NEGATIVE = (
    "色调艳丽，过曝，静态，细节模糊不清，字幕，风格，作品，画作，画面，静止，整体发灰，最差质量，低质量，JPEG压缩残留，丑陋的，残缺的，多余的手指，画得不好的手部，画得不好的脸部，畸形的，毁容的，形态畸形的肢体，手指融合，静止不动的画面，杂乱的背景，三条腿，背景人很多，倒着走, "
    "camera motion, zoom, pan, background change, shadow, ground, scenery, 3d render, photo, realistic fur, extra limbs, extra ears, morphing, flicker"
)

ACTIONS = {
    "tram": {
        "input": "inputs/B_tram-am-tra_832x640.png",
        "prompt": "Fixed camera, locked-off shot. The chubby cream bunny turns a little towards the stone stove, holds the celadon teapot by its handle with both paws and gently tips it towards the small cup on the ground, "
                  "a thin stream of amber tea flows from the spout into the cup, then the bunny sets the teapot back level on the stove, steps back and returns to the exact starting pose with a happy smile. "
                  "The teapot and the stove are rigid objects that keep exactly the same shape, size and colour. The stove and the cup never move. ",
        "negative": "teapot changing shape, melting teapot, bending spout, teapot morphing, stove moving, tea spilling on the ground, puddle, cup moving, extra cup, stretched body, fire, flames, smoke, steam",
    },
    "idle": {
        "input": "inputs/B_512x640.png",
        "prompt": "The chubby cream bunny stands still and breathes gently, its round tummy slowly rising and falling, "
                  "it blinks its eyes once, its long ears sway very slightly, then it settles back into the exact starting pose. ",
    },
    "pour": {
        "input": "inputs/B_teapot_81001_512x640.png",
        "prompt": "The chubby cream bunny holding a small celadon teapot gently tilts the teapot to its right and pours a thin stream of tea, "
                  "its head nods a little with a happy smile, then it tilts the teapot back upright and returns to the exact starting pose. ",
    },
    "hop": {
        "input": "inputs/B_512x640.png",
        "prompt": "The chubby cream bunny crouches a little, then does one small happy hop straight up, its ears bounce, "
                  "it lands softly in the same spot and returns to the exact starting pose. ",
    },
    "hop2": {
        "input": "inputs/B_512x640.png",
        "prompt": "Locked-off camera, the whole bunny stays fully visible and the same size in the centre of the frame all the time. "
                  "The chubby cream bunny bends its knees slightly, then makes one tiny happy hop, rising only a little off the ground, "
                  "its long ears flop softly, it lands on the same spot with its paws in front of its tummy, smiling. ",
    },
    "pour2": {
        "input": "inputs/B_teapot_81001_512x640.png",
        "prompt": "Locked-off camera. The chubby cream bunny holds the small celadon teapot with both paws and slowly tips it sideways to the viewer's right "
                  "so the spout points down, a thin stream of amber tea pours out of the spout, then it tips the teapot back level and smiles. "
                  "The bunny and teapot keep the same size and position. ",
    },
    "pour3": {
        "input": "inputs/B_teapot_cup_95002_512x640.png",
        "prompt": "Fixed camera, locked-off shot, nothing moves except the bunny's arms and head. "
                  "The chubby cream bunny slowly tips the small celadon teapot to the viewer's right so the spout points down at the small cup on the ground, "
                  "a thin stream of amber tea flows from the spout straight into the cup, the bunny smiles, then it tips the teapot back upright and returns to the exact starting pose. "
                  "The teapot is a rigid ceramic object that keeps exactly the same shape, size and colour while it tilts. The cup stays still on the ground. ",
        "negative": "teapot changing shape, melting teapot, bending spout, teapot morphing, tea spilling on the ground, puddle, cup moving, extra cup, stretched body",
    },
    "hop3": {
        "input": "inputs/B_512x640.png",
        "prompt": "Fixed camera, locked-off shot. The chubby round cream bunny does one small low happy hop: it dips a little, springs only slightly off the ground, "
                  "its ears flop softly, and lands on the same spot. While in the air the bunny keeps exactly the same round chubby mochi body, the same size and the same short legs, "
                  "its body shape never changes, it simply moves up and down. It returns to the exact starting pose. ",
        "negative": "stretched body, elongated body, tall thin body, long legs, longer feet, slim bunny, body changing shape, squash and stretch, growing, shrinking, moving sideways",
    },
}


def wf_14b(image, prompt, seed, prefix, negative=NEGATIVE, w=512, h=640, length=33, lora=True, steps=None, cfg=None, shift=None):
    steps = steps or (4 if lora else 20)
    cfg = cfg or (1.0 if lora else 3.5)
    shift = shift or (5.0 if lora else 8.0)
    switch = steps // 2
    wf = {
        "1": {"class_type": "UNETLoader", "inputs": {"unet_name": "wan2.2_i2v_high_noise_14B_fp8_scaled.safetensors", "weight_dtype": "default"}},
        "2": {"class_type": "UNETLoader", "inputs": {"unet_name": "wan2.2_i2v_low_noise_14B_fp8_scaled.safetensors", "weight_dtype": "default"}},
        "5": {"class_type": "CLIPLoader", "inputs": {"clip_name": "umt5_xxl_fp8_e4m3fn_scaled.safetensors", "type": "wan", "device": "default"}},
        "6": {"class_type": "VAELoader", "inputs": {"vae_name": "wan_2.1_vae.safetensors"}},
        "7": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["5", 0], "text": prompt}},
        "8": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["5", 0], "text": negative}},
        "9": {"class_type": "LoadImage", "inputs": {"image": image}},
        "10": {"class_type": "WanFirstLastFrameToVideo", "inputs": {
            "positive": ["7", 0], "negative": ["8", 0], "vae": ["6", 0], "width": w, "height": h, "length": length, "batch_size": 1,
            "start_image": ["9", 0], "end_image": ["9", 0]}},
    }
    hi, lo = ["1", 0], ["2", 0]
    if lora:
        wf["3"] = {"class_type": "LoraLoaderModelOnly", "inputs": {"model": hi, "lora_name": "wan2.2_i2v_lightx2v_4steps_lora_v1_high_noise.safetensors", "strength_model": 1.0}}
        wf["4"] = {"class_type": "LoraLoaderModelOnly", "inputs": {"model": lo, "lora_name": "wan2.2_i2v_lightx2v_4steps_lora_v1_low_noise.safetensors", "strength_model": 1.0}}
        hi, lo = ["3", 0], ["4", 0]
    wf["11"] = {"class_type": "ModelSamplingSD3", "inputs": {"model": hi, "shift": shift}}
    wf["12"] = {"class_type": "ModelSamplingSD3", "inputs": {"model": lo, "shift": shift}}
    wf["13"] = {"class_type": "KSamplerAdvanced", "inputs": {
        "model": ["11", 0], "add_noise": "enable", "noise_seed": seed, "steps": steps, "cfg": cfg, "sampler_name": "euler", "scheduler": "simple",
        "positive": ["10", 0], "negative": ["10", 1], "latent_image": ["10", 2], "start_at_step": 0, "end_at_step": switch, "return_with_leftover_noise": "enable"}}
    wf["14"] = {"class_type": "KSamplerAdvanced", "inputs": {
        "model": ["12", 0], "add_noise": "disable", "noise_seed": seed, "steps": steps, "cfg": cfg, "sampler_name": "euler", "scheduler": "simple",
        "positive": ["10", 0], "negative": ["10", 1], "latent_image": ["13", 0], "start_at_step": switch, "end_at_step": 10000, "return_with_leftover_noise": "disable"}}
    wf["15"] = {"class_type": "VAEDecode", "inputs": {"samples": ["14", 0], "vae": ["6", 0]}}
    wf["16"] = {"class_type": "SaveImage", "inputs": {"images": ["15", 0], "filename_prefix": "wan/" + prefix}}
    return wf, dict(model="Wan2.2 I2V A14B fp8_scaled (high+low noise)" + (" + lightx2v 4-step LoRA" if lora else ""),
                    steps=steps, cfg=cfg, shift=shift, switch_at=switch, size=f"{w}x{h}", frames=length, mode="first frame = last frame (WanFirstLastFrameToVideo)")


def wf_5b(image, prompt, seed, prefix, negative=NEGATIVE, w=704, h=864, length=49, steps=20, cfg=5.0, shift=8.0):
    wf = {
        "1": {"class_type": "UNETLoader", "inputs": {"unet_name": "wan2.2_ti2v_5B_fp16.safetensors", "weight_dtype": "default"}},
        "5": {"class_type": "CLIPLoader", "inputs": {"clip_name": "umt5_xxl_fp8_e4m3fn_scaled.safetensors", "type": "wan", "device": "default"}},
        "6": {"class_type": "VAELoader", "inputs": {"vae_name": "wan2.2_vae.safetensors"}},
        "7": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["5", 0], "text": prompt}},
        "8": {"class_type": "CLIPTextEncode", "inputs": {"clip": ["5", 0], "text": negative}},
        "9": {"class_type": "LoadImage", "inputs": {"image": image}},
        "10": {"class_type": "Wan22ImageToVideoLatent", "inputs": {"vae": ["6", 0], "width": w, "height": h, "length": length, "batch_size": 1, "start_image": ["9", 0]}},
        "11": {"class_type": "ModelSamplingSD3", "inputs": {"model": ["1", 0], "shift": shift}},
        "13": {"class_type": "KSampler", "inputs": {"model": ["11", 0], "seed": seed, "steps": steps, "cfg": cfg, "sampler_name": "uni_pc", "scheduler": "simple",
                                                    "positive": ["7", 0], "negative": ["8", 0], "latent_image": ["10", 0], "denoise": 1.0}},
        "15": {"class_type": "VAEDecode", "inputs": {"samples": ["13", 0], "vae": ["6", 0]}},
        "16": {"class_type": "SaveImage", "inputs": {"images": ["15", 0], "filename_prefix": "wan/" + prefix}},
    }
    return wf, dict(model="Wan2.2 TI2V 5B fp16", steps=steps, cfg=cfg, shift=shift, sampler="uni_pc/simple", size=f"{w}x{h}", frames=length, mode="start image only")


def add_cut(wf, prefix):
    wf["40"] = {"class_type": "LoadRembgByBiRefNetModel", "inputs": {"model": "General.safetensors", "device": "AUTO", "use_weight": False}}
    wf["41"] = {"class_type": "RembgByBiRefNet", "inputs": {"model": ["40", 0], "images": ["15", 0]}}
    wf["42"] = {"class_type": "SaveImage", "inputs": {"images": ["41", 0], "filename_prefix": "wan/" + prefix + "_cut"}}
    return wf


def main():
    model, action, seed = sys.argv[1], sys.argv[2], int(sys.argv[3])
    extra = dict(a.split("=", 1) for a in sys.argv[4:])
    a = ACTIONS[action]
    prompt = a["prompt"] + STYLE
    neg = NEGATIVE + (", " + a["negative"] if "negative" in a else "")
    tag = f"{action}_{model}_{seed}" + "".join(f"_{k}{v}" for k, v in extra.items())
    name = upload(ROOT / a["input"])
    if model == "14b":
        kw = {k: (v == "1" if k == "lora" else float(v) if k in ("cfg", "shift") else int(v)) for k, v in extra.items()}
        wf, info = wf_14b(name, prompt, seed, tag, negative=neg, **kw)
    else:
        kw = {k: (float(v) if k in ("cfg", "shift") else int(v)) for k, v in extra.items()}
        wf, info = wf_5b(name, prompt, seed, tag, negative=neg, **kw)
    wf = add_cut(wf, tag)
    exec_s, wall, files = run(wf)
    for node, sub in (("16", "raw"), ("42", "birefnet")):
        d = CLIPS / tag / sub
        d.mkdir(parents=True, exist_ok=True)
        frames = sorted(files[node])
        for i, (_, data) in enumerate(frames):
            (d / f"{i:03d}.png").write_bytes(data)
    (CLIPS / tag / "workflow_api.json").write_text(json.dumps(wf, indent=2), encoding="utf-8")
    lines = [f"Clip: {tag}", f"Action: {action}", f"Input image: {a['input']}", f"Seed: {seed}",
             f"Generation time on RTX 4070 12 GB (ComfyUI execution incl. model loading and BiRefNet cut): {exec_s:.1f} s (wall {wall:.1f} s)",
             f"Frames out: {len(frames)}"] + [f"{k}: {v}" for k, v in info.items()] + ["", "Prompt:", prompt, "", "Negative prompt:", neg]
    (CLIPS / tag / "info.txt").write_text("\n".join(lines), encoding="utf-8")
    with open(ROOT / "timings.tsv", "a", encoding="utf-8") as f:
        f.write(f"{tag}\t{exec_s:.1f}\t{wall:.1f}\t{len(frames)}\n")
    print(tag, f"{exec_s:.1f}s", len(frames), "frames", flush=True)


if __name__ == "__main__":
    main()
