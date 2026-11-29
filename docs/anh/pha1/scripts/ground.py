import json
import sys
import time
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

sys.path.insert(0, str(Path(__file__).parent))
import gen2
from comfy import run, upload
from pha1 import guard, save

ROOT = Path(__file__).resolve().parent.parent
G = ROOT / "ground"
STYLE = gen2.STYLE
NEG = gen2.NEG
VIEWTOP = "seen straight from above, top-down orthographic, no perspective, a perfect circle stays a circle, (plain flat muted green #3D8369 background:1.3), nothing else"
VIEWTOP_TEX = "seen straight from above, top-down orthographic, no perspective, a flat texture filling the whole image from edge to edge"
VIEWSIDE_TEX = "straight side view, flat, no perspective, a flat texture band filling the whole image from edge to edge"

JOBS = {
    "co": {
        "spec": "DAT-01 (docs/anh/asset-spec/dao-va-dat.md)",
        "positive": "(a seamless tileable painted watercolor lawn texture filling the whole square:1.3), (calm muted medium green grass, soft large patches slightly lighter and slightly darker:1.2), sparse small brush-stroke grass blades in moss green, a few tiny cream specks, low contrast, calm, " + VIEWTOP_TEX + ", " + STYLE,
        "negative": NEG + ", flowers, stones, objects, high frequency noise, dots, speckles, seams, tiles visible, bright spots, (yellow, olive, khaki, path, road:1.2)",
        "size": (1024, 1024),
        "seeds": [153001, 153002, 153003, 153004],
    },
    "vach": {
        "spec": "DAT-02 (docs/anh/asset-spec/dao-va-dat.md)",
        "positive": "(the thick earth edge of a floating grass island seen straight from the side, a horizontal band filling the whole image:1.3), at the very top a rounded dark teal-green grass lip overhanging slightly with a dark shadow gap under it, (layered soft earth strata in dusty plum-brown and deep muted purple:1.3), a few embedded rounded stones and tiny root tendrils, fading to deep indigo at the bottom edge, seamless horizontally, " + VIEWSIDE_TEX + ", " + STYLE,
        "negative": NEG + ", brick, red brown, orange, bright highlights, grass on top surface, sky, objects, trees, plants, flowers, (perspective, island shape, floating rock, cliff top view:1.2)",
        "size": (1792, 448),
        "denoise": 0.55,
        "seeds": [154011, 154012, 154013, 154014],
    },
    "de-da": {
        "spec": "DE-03 (docs/anh/asset-spec/de-va-o-dat.md)",
        "positive": "(one round ground pad made of flat rounded cool grey flagstones with a faint violet tint fitted in a circle:1.3), soft moss green in the gaps between the stones, (a perfect circle:1.2), mid value: clearly darker than cream and clearly lighter than night, " + VIEWTOP + ", " + STYLE,
        "negative": NEG + ", ellipse, perspective, three-quarter view, objects on top, bright white stones, high contrast, (olive, khaki, green stone, brown stone:1.2)",
        "size": (1024, 1024),
        "denoise": 0.6,
        "seeds": [155001, 155002, 155003, 155004],
    },
    "loi": {
        "spec": "DAT-05/DAT-06 (docs/anh/asset-spec/dao-va-dat.md)",
        "positive": "(a soft packed earth footpath seen from directly above, running straight from the left edge to the right edge:1.3), warm sandy earth in the middle to darker warm brown at the edges, a few tiny cool grey pebbles, small grass tufts creeping over the soft edges, gentle watercolor texture, " + VIEWTOP_TEX + ", " + STYLE,
        "negative": NEG + ", perspective, road, bricks, stepping stones, straight hard edges, (tree trunk, wood planks, wood grain, bark:1.3)",
        "size": (1216, 832),
        "denoise": 0.62,
        "seeds": [156001, 156002, 156003, 156004],
    },
}


def wf_sdxl(job, seed, ref, prefix, init=None, mask=None, denoise=1.0):
    a = {"size": job["size"], "content": "", "neg_extra": ""}
    wf = gen2.sdxl_wf(a, seed, ref, prefix)
    wf["7"]["inputs"]["text"] = job["positive"]
    wf["8"]["inputs"]["text"] = job["negative"]
    for k in ("40", "41", "42"):
        del wf[k]
    if init:
        wf["50"] = {"class_type": "LoadImage", "inputs": {"image": init}}
        wf["51"] = {"class_type": "VAEEncode", "inputs": {"pixels": ["50", 0], "vae": ["1", 2]}}
        latent = ["51", 0]
        if mask:
            wf["52"] = {"class_type": "LoadImageMask", "inputs": {"image": mask, "channel": "red"}}
            wf["53"] = {"class_type": "SetLatentNoiseMask", "inputs": {"samples": latent, "mask": ["52", 0]}}
            latent = ["53", 0]
        wf["10"]["inputs"]["latent_image"] = latent
        wf["10"]["inputs"]["denoise"] = denoise
        del wf["9"]
    return wf


def noise_rgb(size, base, amount, seed, blur=4):
    rng = np.random.default_rng(seed)
    w, h = size
    n = rng.normal(0, amount, (h, w))
    n = np.array(Image.fromarray((n + 128).clip(0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(blur)), np.float32) - 128
    return np.array(base, np.float32)[None, None, :] + n[..., None]


def blockout_pad():
    w = h = 1024
    img = noise_rgb((w, h), (61, 131, 105), 10, 5)
    d = 981
    c = w / 2
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    inside = (xx - c) ** 2 + (yy - c) ** 2 <= (d / 2) ** 2
    rng = np.random.default_rng(11)
    pts = []
    while len(pts) < 22:
        p = rng.uniform(c - d / 2, c + d / 2, 2)
        if (p[0] - c) ** 2 + (p[1] - c) ** 2 < (d / 2 - 60) ** 2 and all(np.hypot(*(p - q)) > 150 for q in pts):
            pts.append(p)
    ring = [(c + (d / 2 - 70) * np.cos(t), c + (d / 2 - 70) * np.sin(t)) for t in np.linspace(0, 2 * np.pi, 15, endpoint=False)]
    P = np.array(pts + ring)
    dist = np.sqrt((xx[..., None] - P[:, 0]) ** 2 + (yy[..., None] - P[:, 1]) ** 2)
    srt = np.sort(dist, -1)
    gap = (srt[..., 1] - srt[..., 0]) < 14
    t = np.clip(((xx - (c - d / 2)) + (yy - (c - d / 2))) / (2 * d), 0, 1)[..., None]
    stone = np.array([178, 168, 186], np.float32) * (1 - t) + np.array([118, 110, 136], np.float32) * t
    moss = np.array([96, 150, 112], np.float32)
    rim = inside & ((xx - c) ** 2 + (yy - c) ** 2 > (d / 2 - 10) ** 2)
    out = np.where(inside[..., None], np.where(gap[..., None], moss, stone + (img - 61 * 0 - np.array([61, 131, 105])) * 0.6), img)
    out = np.where(rim[..., None], moss * 0.8, out)
    return Image.fromarray(out.clip(0, 255).astype(np.uint8)), inside


def blockout_path():
    w, h = 1216, 832
    img = noise_rgb((w, h), (61, 131, 105), 10, 6)
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    top, bot = h * 14 / 200, h * 186 / 200
    wob = 10 * np.sin(xx / w * 2 * np.pi * 3) + 6 * np.sin(xx / w * 2 * np.pi * 7 + 1)
    band = (yy > top + wob) & (yy < bot - wob)
    tt = np.abs((yy - h / 2) / ((bot - top) / 2)).clip(0, 1)[..., None]
    earth = np.array([185, 140, 102], np.float32) * (1 - tt ** 2) + np.array([138, 99, 82], np.float32) * tt ** 2
    earth = earth + (noise_rgb((w, h), (0, 0, 0), 8, 7) )
    out = np.where(band[..., None], earth, img)
    im = Image.fromarray(out.clip(0, 255).astype(np.uint8))
    d = ImageDraw.Draw(im)
    rng = np.random.default_rng(8)
    for _ in range(12):
        x, y = rng.uniform(40, w - 40), rng.uniform(top + 60, bot - 60)
        r = rng.uniform(8, 16)
        d.ellipse((x - r, y - r * 0.8, x + r, y + r * 0.8), fill=(167, 159, 176))
    return im


def blockout_cliff():
    w, h = 1792, 448
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    ph = xx / w * 2 * np.pi
    lip_bot = h * 0.2 + 10 * np.sin(ph * 9) + 6 * np.sin(ph * 23 + 2)
    gap_bot = lip_bot + 14
    b1 = h * 0.45 + 12 * np.sin(ph * 4 + 1) + 5 * np.sin(ph * 13)
    b2 = h * 0.68 + 10 * np.sin(ph * 5 + 3) + 5 * np.sin(ph * 11 + 1)
    cols = {"lip": (54, 111, 98), "gap": (42, 36, 73), "l": (96, 66, 74), "m": (82, 58, 76), "d": (69, 52, 72), "bot": (33, 32, 71)}
    out = np.zeros((h, w, 3), np.float32)
    out[:] = cols["d"]
    for top, bot, key in ((-1, lip_bot, "lip"), (lip_bot, gap_bot, "gap"), (gap_bot, b1, "l"), (b1, b2, "m")):
        m = (yy >= top) & (yy < bot)
        out[m] = cols[key]
    fade = np.clip((yy - h * 0.78) / (h * 0.22), 0, 1)[..., None]
    out = out * (1 - fade) + np.array(cols["bot"], np.float32) * fade
    lipshade = np.clip((yy - (lip_bot - 50)) / 50, 0, 1)[..., None] * (yy < lip_bot)[..., None]
    out = out * (1 - 0.25 * lipshade)
    out = out + noise_rgb((w, h), (0, 0, 0), 7, 9)
    im = Image.fromarray(out.clip(0, 255).astype(np.uint8))
    d = ImageDraw.Draw(im)
    rng = np.random.default_rng(4)
    for _ in range(9):
        x, y = rng.uniform(60, w - 60), rng.uniform(h * 0.4, h * 0.72)
        r = rng.uniform(14, 26)
        d.ellipse((x - r * 1.3, y - r, x + r * 1.3, y + r), fill=(110, 102, 128))
    return im


def write_tmp(img, name):
    p = G / "_tmp" / name
    p.parent.mkdir(parents=True, exist_ok=True)
    img.save(p)
    return p


def generate(key, seeds=None):
    job = JOBS[key]
    ref = upload(ROOT / "ref" / gen2.IP["ref"])
    init = None
    if key == "de-da":
        bo, _ = blockout_pad()
        init = upload(write_tmp(bo, "blockout_de-da.png"))
    elif key == "vach":
        init = upload(write_tmp(blockout_cliff(), "blockout_vach.png"))
    elif key == "loi":
        init = upload(write_tmp(blockout_path(), "blockout_loi.png"))
    for seed in seeds or job["seeds"]:
        guard()
        tag = f"{key}_{seed}"
        folder = G / key
        if (folder / f"{tag}.png").exists():
            continue
        wf = wf_sdxl(job, seed, ref, tag, init=init, denoise=job.get("denoise", 1.0))
        ex, _, files = run(wf)
        save(folder, tag, wf, files, "12", None, {
            "asset": key, "spec": job["spec"], "step": ("SDXL img2img on a scripted blockout (" + f"_tmp/blockout_{key}.png" + f", denoise {job['denoise']})" if init else "SDXL txt2img") + ", base 1.0 + watercolor_v1_sdxl 0.75 + IP-Adapter Plus ViT-H style transfer precise 0.5 from 40% of the steps",
            "seed": seed, "size": job["size"], "steps": 32, "cfg": 6, "sampler": "dpmpp_2m karras", "positive": job["positive"], "negative": job["negative"]}, ex)
        print(tag, round(ex, 1), flush=True)


def seam(key, seed, axes, band=192, denoise=0.55):
    job = JOBS[key]
    ref = upload(ROOT / "ref" / gen2.IP["ref"])
    folder = G / key
    src = Image.open(folder / f"{key}_{seed}.png").convert("RGB")
    w, h = src.size
    arr = np.array(src)
    mask = np.zeros((h, w), np.uint8)
    if "x" in axes:
        arr = np.roll(arr, w // 2, 1)
        mask[:, w // 2 - band // 2:w // 2 + band // 2] = 255
    if "y" in axes:
        arr = np.roll(arr, h // 2, 0)
        mask[h // 2 - band // 2:h // 2 + band // 2, :] = 255
    shifted = Image.fromarray(arr)
    m = Image.fromarray(mask).filter(ImageFilter.GaussianBlur(24))
    guard()
    tag = f"{key}_{seed}_lap"
    wf = wf_sdxl(job, seed + 500, ref, tag, init=upload(write_tmp(shifted, f"{tag}_in.png")), mask=upload(write_tmp(m.convert("RGB"), f"{tag}_mask.png")), denoise=denoise)
    ex, _, files = run(wf)
    out = Image.open(__import__("io").BytesIO(files["12"][0][1])).convert("RGB")
    sm = np.array(m, np.float32)[..., None] / 255
    blend = np.array(out, np.float32) * sm + np.array(shifted, np.float32) * (1 - sm)
    Image.fromarray(blend.astype(np.uint8)).save(folder / f"{tag}.png")
    (folder / f"{tag}.workflow_api.json").write_text(json.dumps(wf, indent=2), encoding="utf-8", newline="\n")
    (folder / f"{tag}.txt").write_text("\n".join([
        f"asset: {key}", f"source: {key}_{seed}.png", f"step: roll by half on {axes}, then SDXL inpaint (SetLatentNoiseMask) on a {band} px band across the old edges, denoise {denoise}, seed {seed + 500}; blended through the blurred mask so only the band changes",
        f"seconds: {round(ex, 1)}"]) + "\n", encoding="utf-8", newline="\n")
    print(tag, round(ex, 1), flush=True)


if __name__ == "__main__":
    cmd = sys.argv[1]
    if cmd == "gen":
        generate(sys.argv[2], [int(s) for s in sys.argv[3:]] or None)
    elif cmd == "seam":
        seam(sys.argv[2], int(sys.argv[3]), sys.argv[4])
