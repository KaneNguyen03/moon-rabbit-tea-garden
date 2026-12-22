import json
import math
import subprocess
from pathlib import Path

import numpy as np
from PIL import Image, ImageChops, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent.parent
PICK = ROOT / "pick"
QA = ROOT / "qa"
BOARDS = ROOT / "boards"
F = ImageFont.truetype(r"C:\Windows\Fonts\arial.ttf", 18)
FB = ImageFont.truetype(r"C:\Windows\Fonts\arialbd.ttf", 22)
LAWN = (61, 131, 105)
DARK = (43, 36, 32)
BOARD = (28, 28, 34)
RABBIT = Image.open(ROOT / "ref" / "tho-b_448.png").convert("RGBA")
GAME = 110 / 448
GX = 110 / 1.15 / 300
GY = GX * math.sin(math.radians(40))


def checker(size, n=16):
    w, h = size
    yy, xx = np.mgrid[0:h, 0:w]
    v = np.where(((xx // n) + (yy // n)) % 2 == 0, 200, 150).astype(np.uint8)
    return Image.fromarray(np.dstack([v, v, v, np.full_like(v, 255)]), "RGBA")


def fit(img, h):
    if img.height <= h:
        return img
    return img.resize((max(1, round(img.width * h / img.height)), h), Image.LANCZOS)


def on(img, bg, pad=10):
    c = checker((img.width + 2 * pad, img.height + 2 * pad)) if bg is None else Image.new("RGBA", (img.width + 2 * pad, img.height + 2 * pad), bg + (255,))
    c.alpha_composite(img, (pad, pad))
    return c


def edge_zoom(img, size=64, k=4):
    a = np.array(img.getchannel("A"))
    ys, xs = np.nonzero(a > 128)
    i = int(np.argmax(xs - ys)) if xs.size else 0
    cx, cy = (int(xs[i]), int(ys[i])) if xs.size else (img.width // 2, img.height // 2)
    box = (max(0, cx - size // 2), max(0, cy - size // 2), max(0, cx - size // 2) + size, max(0, cy - size // 2) + size)
    crop = img.crop(box)
    z = on(crop, LAWN, 0).resize((size * k, size * k), Image.NEAREST)
    return z


def gate(paths, rabbits):
    r = subprocess.run(["wsl.exe", "-e", "true"], capture_output=True) if False else None
    out = {}
    for p in paths:
        j = p.with_suffix(".do_net.json")
        if j.exists():
            out[p.name] = json.loads(j.read_text())
    return out


def strip(cells, title, note=""):
    W = sum(c.width + 20 for _, c in cells) + 20
    H = max(c.height for _, c in cells) + 110
    out = Image.new("RGBA", (max(W, 900), H), BOARD + (255,))
    d = ImageDraw.Draw(out)
    d.text((20, 10), title, font=FB, fill=(240, 240, 240))
    if note:
        d.text((20, 40), note, font=F, fill=(200, 200, 200))
    x = 20
    for label, c in cells:
        out.alpha_composite(c, (x, 72))
        d.text((x, 78 + c.height), label, font=F, fill=(190, 190, 190))
        x += c.width + 20
    return out


def stack(parts):
    W = max(p.width for p in parts)
    out = Image.new("RGBA", (W, sum(p.height for p in parts)), BOARD + (255,))
    y = 0
    for p in parts:
        out.alpha_composite(p, (0, y))
        y += p.height
    return out.convert("RGB")


def beside_rabbit(sprites, scale=GAME, pad=20, bg=LAWN):
    items = [RABBIT] + sprites
    small = [s.resize((max(1, round(s.width * scale)), max(1, round(s.height * scale))), Image.LANCZOS) for s in items]
    W = sum(s.width for s in small) + pad * (len(small) + 1)
    H = max(s.height for s in small) + 2 * pad
    c = Image.new("RGBA", (W, H), bg + (255,))
    x = pad
    for s in small:
        c.alpha_composite(s, (x, H - pad - s.height))
        x += s.width + pad
    return c


def standing_board(code, title, pick, rabbits, cands, note, extra=None):
    img = Image.open(pick).convert("RGBA")
    big = fit(img, 460)
    cells = [("checker", on(big, None)), ("lawn #3D8369", on(big, LAWN)), ("dark #2B2420", on(big, DARK)), ("400% edge, source px", edge_zoom(img))]
    rows = [strip(cells, f"{code} {title}", note)]
    game = beside_rabbit([img])
    rows.append(strip([("game size: rabbit B 110 px (art bible 15)", game), ("x2", game.resize((game.width * 2, game.height * 2), Image.LANCZOS))], "Real size next to rabbit B"))
    if cands:
        cc = [(Path(p).stem.replace("_src", "")[-28:], on(fit(Image.open(p).convert("RGBA"), 220), LAWN)) for p in cands]
        rows.append(strip(cc, "Candidates (lawn), seed in the label"))
    if extra:
        rows.extend(extra)
    return stack(rows)


def save(img, name):
    BOARDS.mkdir(exist_ok=True)
    img.save(BOARDS / name, optimize=True)
    print(name, img.size)


def place_ground(scene, img, cx, cy):
    s = img.resize((max(1, round(img.width * GX)), max(1, round(img.height * GY))), Image.LANCZOS)
    scene.alpha_composite(s, (round(cx - s.width / 2), round(cy - s.height / 2)))


def place_stand(scene, img, fx, fy, scale=GAME, shadow=True):
    s = img.resize((max(1, round(img.width * scale)), max(1, round(img.height * scale))), Image.LANCZOS)
    if shadow:
        a = np.array(s.getchannel("A")) > 128
        rows = np.nonzero(a.any(1))[0]
        base = a[rows[-max(1, len(rows) // 12):]].any(0)
        bw = max(8, int(np.ptp(np.nonzero(base)[0])) if base.any() else s.width // 2) * 1.3
        sh = Image.new("RGBA", scene.size, (0, 0, 0, 0))
        ImageDraw.Draw(sh).ellipse((fx - bw / 2, fy - bw * 0.16 + 3, fx + bw / 2, fy + bw * 0.16 + 3), fill=(35, 32, 71, 110))
        from PIL import ImageFilter
        scene.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5)))
    scene.alpha_composite(s, (round(fx - s.width / 2), round(fy - s.height)))


def add_light(scene, cx, cy, radius_m=1.725, strength=1.0):
    pool = Image.open(ROOT / "ref" / "vung-sang-den.png").convert("RGBA")
    w = round(2 * radius_m * 300 * GX)
    h = round(2 * radius_m * 300 * GY)
    pool = pool.resize((w, h), Image.LANCZOS)
    a = np.array(pool, np.float32)
    add = a[..., :3] * (a[..., 3:] / 255) * strength
    layer = np.zeros((scene.height, scene.width, 3), np.float32)
    x0, y0 = round(cx - w / 2), round(cy - h / 2)
    layer[y0:y0 + h, x0:x0 + w] = add[: scene.height - y0, : scene.width - x0]
    base = np.array(scene, np.float32)
    base[..., :3] = np.clip(base[..., :3] + layer, 0, 255)
    return Image.fromarray(base.astype(np.uint8), "RGBA")


def slice_scene(night=False):
    W, H = 1080, 720
    scene = Image.new("RGBA", (W, H), (35, 55, 78, 255))
    m2px = 300 * GX
    z2px = 300 * GY
    x0, z0 = 90, 150
    iw, idp = 9.4, 6.4
    tile = Image.open(PICK / "bg_grass.png").convert("RGBA")
    ground = Image.new("RGBA", (round(iw * m2px), round(idp * z2px)))
    t = tile.resize((round(tile.width * GX), round(tile.height * GY)), Image.LANCZOS)
    for gx in range(0, ground.width, t.width):
        for gy in range(0, ground.height, t.height):
            ground.alpha_composite(t, (gx, gy))
    mask = Image.new("L", ground.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, ground.width - 1, ground.height + 40), round(0.9 * m2px), fill=255)
    ground.putalpha(mask)
    cliff = Image.open(PICK / "bg_vach-dao.png").convert("RGBA")
    c = cliff.resize((round(cliff.width * GX), round(cliff.height * GX * math.cos(math.radians(40)))), Image.LANCZOS)
    cl = Image.new("RGBA", (ground.width, c.height))
    for cx in range(0, cl.width, c.width):
        cl.alpha_composite(c, (cx, 0))
    cmask = Image.new("L", cl.size, 0)
    ImageDraw.Draw(cmask).rounded_rectangle((0, -40, cl.width - 1, cl.height - 1), round(0.5 * m2px), fill=255)
    cl.putalpha(ImageChops.multiply(cl.getchannel("A"), cmask))
    scene.alpha_composite(cl, (x0, z0 + ground.height - 4))
    scene.alpha_composite(ground, (x0, z0))

    def P(xm, zm):
        return x0 + xm * m2px, z0 + zm * z2px

    straight = Image.open(PICK / "loi_thang.png").convert("RGBA")
    curve = Image.open(PICK / "loi_cong.png").convert("RGBA")
    for xm in (3.5, 4.5, 5.5):
        place_ground(scene, straight, *P(xm, 3.4))
    place_ground(scene, curve, *P(6.5, 3.4 + 0.0))
    vert = straight.rotate(90, expand=True)
    for zm in (4.4, 5.4):
        place_ground(scene, vert, *P(6.5, zm))
    pad = Image.open(PICK / "pad_vong-da.png").convert("RGBA")
    pad_c = P(2.0, 3.4)
    place_ground(scene, pad, *pad_c)
    if night:
        scene = add_light(scene, *P(7.6, 2.4), strength=0.9)
        scene = add_light(scene, *P(1.0, 1.4), strength=0.6)
    stands = [
        ("tree", PICK / "decor_tree.png", P(4.6, 1.2)),
        ("bush", PICK / "decor_bush.png", P(0.7, 2.0)),
        ("bush2", PICK / "decor_bush.png", P(8.6, 4.8)),
        ("bush3", PICK / "decor_bush.png", P(5.4, 1.9)),
        ("lantern", PICK / "decor_lantern.png", P(7.6, 2.4)),
        ("den-da", PICK / "decor_den-da.png", P(1.0, 1.4)),
        ("station", PICK / "prop_am-tra.png", pad_c),
        ("rabbit", ROOT / "ref" / "tho-b_448.png", P(3.2, 4.4)),
    ]
    stands.sort(key=lambda s: s[2][1])
    for name, p, (fx, fy) in stands:
        img = Image.open(p).convert("RGBA")
        if name == "bush2" or name == "bush3":
            img = img.transpose(Image.FLIP_LEFT_RIGHT)
        place_stand(scene, img, fx, fy)
        if night and name == "lantern":
            lit = Image.open(PICK / "decor_lantern_sang.png").convert("RGBA")
            s = lit.resize((round(lit.width * GAME), round(lit.height * GAME)), Image.LANCZOS)
            pos = (round(fx - s.width / 2), round(fy - s.height))
            base = np.array(scene, np.float32)
            a = np.array(s, np.float32)
            region = base[pos[1]:pos[1] + s.height, pos[0]:pos[0] + s.width, :3]
            region += a[..., :3] * (a[..., 3:] / 255) * 0.55
            base[..., :3] = base[..., :3].clip(0, 255)
            scene = Image.fromarray(np.clip(base, 0, 255).astype(np.uint8), "RGBA")
    if night:
        night_col = np.array([42, 40, 92], np.float32)
        base = np.array(scene, np.float32)
        lit_mask = np.zeros(base.shape[:2], np.float32)
        base[..., :3] = base[..., :3] * 0.62 + night_col * 0.38 * 0.6
        scene = Image.fromarray(np.clip(base, 0, 255).astype(np.uint8), "RGBA")
    return scene


def slice_board():
    day = slice_scene(False)
    night = slice_scene(True)
    crop = day.crop((230, 180, 610, 440))
    crop = crop.resize((crop.width * 2, crop.height * 2), Image.LANCZOS)
    d1 = strip([("neutral light, as drawn", day)], "Pha 1 slice: all picks with rabbit B on the island at game size (rabbit 110 px)",
               "Approximate 2.5D camera (40° pitch, ground foreshortened by sin 40°, upright sprites at 110/448); not the Unity scene of #146.")
    d2 = strip([("night tint + lit lantern layer (additive) + DEN-04 light pools", night)], "Same slice at night")
    d3 = strip([("200% crop: station on DE-03, path, rabbit B, tree, bush", crop)], "Detail")
    save(stack([d1, d2, d3]), "bang-pha1_lat-mau.png")


def ground_boards():
    rep = json.loads((PICK / "ground_report.json").read_text())
    tile = Image.open(PICK / "bg_grass.png").convert("RGBA")
    t3 = Image.open(QA / "bg_grass_3x3.png").convert("RGBA")
    cands = [Image.open(p).convert("RGBA").resize((220, 220)) for p in sorted((ROOT / "ground" / "co").glob("co_??????.png"))]
    save(stack([
        strip([("tile 1024 (3.4 m)", fit(tile, 420)), ("3x3 repeat", fit(t3, 420)), ("400% zoom", tile.crop((480, 480, 544, 544)).resize((256, 256), Image.NEAREST))], "DAT-01 lawn tile bg_grass.png (seed 153003, seam inpainted, mean matched to #3D8369)", f"mean {rep['DAT-01']['mean_rgb']} target {rep['DAT-01']['target']}; pixels brighter than 170 luma: {rep['DAT-01']['bright_px_share']}"),
        strip([(f"raw {i}", c) for i, c in enumerate(cands)], "SDXL candidates before seam and colour (153001..153004)"),
    ]), "bang_DAT-01_co.png")
    cliff = Image.open(PICK / "bg_vach-dao.png").convert("RGBA")
    rep2 = rep["DAT-02"]
    tw = Image.new("RGBA", (cliff.width, cliff.height), (0, 0, 0, 0))
    tw.alpha_composite(cliff)
    save(stack([
        strip([("2048x256, repeats left-right", fit(cliff.resize((1600, 200), Image.LANCZOS), 200))], "DAT-02 island cliff bg_vach-dao.png (seed 154012, img2img on a palette blockout)", f"row means {rep2['row_means']}; edge seam diff {rep2['seam_x_diff']}"),
        strip([("seam: right end + left end", Image.fromarray(np.hstack([np.array(cliff)[:, -200:], np.array(cliff)[:, :200]])).resize((800, 256)))], "Wrap check"),
        strip([("blockout", fit(Image.open(ROOT / "ground" / "_tmp" / "blockout_vach.png").convert("RGBA"), 160))] + [(p.stem, fit(Image.open(p).convert("RGBA"), 160)) for p in sorted((ROOT / "ground" / "vach").glob("vach_1540??.png"))[:2]], "Blockout and candidates"),
    ]), "bang_DAT-02_vach.png")
    pad = Image.open(PICK / "pad_vong-da.png").convert("RGBA")
    station = Image.open(PICK / "prop_am-tra.png").convert("RGBA")
    scene = Image.new("RGBA", (420, 300), LAWN + (255,))
    place_ground(scene, pad, 210, 200)
    place_stand(scene, station, 210, 200)
    scene2 = scene.resize((840, 600), Image.LANCZOS)
    save(stack([
        strip([("checker", on(fit(pad, 400), None)), ("lawn", on(fit(pad, 400), LAWN)), ("dark", on(fit(pad, 400), DARK)), ("400% rim", edge_zoom(pad))], "DE-03 stone ring pad pad_vong-da.png (576x576, circle 552 px)", f"mean luma {rep['DE-03']['mean_lum']} (lawn {rep['DE-03']['grass_lum']}, cream {rep['DE-03']['cream_lum']}); rim ink line drawn by script (brown-plum, 2-3 px, broken)"),
        strip([("game camera with TRAM-01 on it (x2)", scene2)], "In place"),
        strip([("blockout", fit(Image.open(ROOT / "ground" / "_tmp" / "blockout_de-da.png").convert("RGBA"), 220))] + [(p.stem, fit(Image.open(p).convert("RGBA"), 220)) for p in sorted((ROOT / "ground" / "de-da").glob("de-da_??????.png"))], "Blockout and candidates"),
    ]), "bang_DE-03_de-da.png")
    st = Image.open(PICK / "loi_thang.png").convert("RGBA")
    cu = Image.open(PICK / "loi_cong.png").convert("RGBA")
    ring = Image.new("RGBA", (1500, 1300), (0, 0, 0, 0))
    g = Image.open(PICK / "bg_grass.png").convert("RGBA").resize((300, 300))
    canvas = Image.new("RGBA", (1500, 1300), LAWN + (255,))
    for gx in range(0, 1500, 300):
        for gy in range(0, 1300, 300):
            canvas.alpha_composite(g, (gx, gy))
    def put(img, cx, cy, rot=0):
        im = img.rotate(rot, expand=True)
        canvas.alpha_composite(im, (round(cx - im.width / 2), round(cy - im.height / 2)))
    put(cu.transpose(Image.FLIP_LEFT_RIGHT), 300, 300)
    put(st, 600, 300)
    put(st, 900, 300)
    put(cu, 1200, 300)
    put(st, 1200, 600, 90)
    put(cu.transpose(Image.FLIP_TOP_BOTTOM), 1200, 900)
    put(st, 900, 900)
    put(st, 600, 900)
    put(cu.transpose(Image.FLIP_LEFT_RIGHT).transpose(Image.FLIP_TOP_BOTTOM), 300, 900)
    put(st, 300, 600, 90)
    save(stack([
        strip([("DAT-05 straight 300x200", on(st, None)), ("on lawn", on(st, LAWN)), ("DAT-06 curve 300x300", on(cu, None)), ("on lawn", on(cu, LAWN)), ("400% end", st.crop((0, 60, 48, 108)).resize((192, 192), Image.NEAREST))], "DAT-05/06 path pieces loi_thang.png, loi_cong.png (seed 156002)", "Curve = polar remap of the tileable straight piece, so every end has the same cross-section"),
        strip([("10 pieces in a loop on DAT-01 (source px, scaled 0.5)", canvas.resize((750, 650), Image.LANCZOS))], "Join test (quy-trinh B step 4)"),
        strip([(p.stem, fit(Image.open(p).convert("RGBA"), 180)) for p in sorted((ROOT / "ground" / "loi").glob("loi_??????.png"))], "Candidates"),
    ]), "bang_DAT-05-06_loi.png")


def standing_boards():
    g = lambda *a: None
    B = ROOT / "B"
    tram = [Image.open(PICK / f"{n}.png").convert("RGBA") for n in ("prop_am-tra", "prop_am-tra_mo", "prop_am-tra_ngam")]
    cells = []
    for name, im in zip(("closed (pha 0 141003)", "open (Qwen 76002)", "steeping (Qwen 76003)"), tram):
        cells.append((name, on(im, LAWN)))
    flip = beside_rabbit(tram)
    save(stack([
        strip(cells, "TRAM-01 tea station, 3 states on one 340x452 canvas, same pivot (bottom centre)", "Gate do_net.py: all 2.99 px at 448, coverage 76-77 %, rim 19-22 %"),
        strip([("checker", on(tram[1], None)), ("dark", on(tram[1], DARK)), ("checker", on(tram[2], None)), ("dark", on(tram[2], DARK)), ("400% open", edge_zoom(tram[1])), ("400% steeping", edge_zoom(tram[2]))], "Alpha"),
        strip([("game size", flip), ("x2", flip.resize((flip.width * 2, flip.height * 2), Image.LANCZOS))], "Real size next to rabbit B"),
        strip([(p.stem[-22:], on(fit(Image.open(p).convert("RGBA"), 200), LAWN)) for p in sorted((B / "tram-am-tra").glob("*_src.png"))], "All Qwen state candidates (all passed the gate)"),
    ]), "bang_TRAM-01_am-tra.png")
    lit = Image.open(PICK / "decor_lantern_sang.png").convert("RGBA")
    unlit = Image.open(PICK / "decor_lantern.png").convert("RGBA")
    add = np.array(on(unlit, DARK), np.float32)
    la = np.array(on(lit, (0, 0, 0)), np.float32)
    add[..., :3] = np.clip(add[..., :3] + la[..., :3] * 0.6, 0, 255)
    save(standing_board("DEN-01", "lantern post decor_lantern.png (1.5 rabbit, 672 px; SDXL img2img 151022 + Qwen trace)", PICK / "decor_lantern.png", 1.5,
                        sorted((B / "den-long").glob("*_src.png")), "Gate: 4.01 px at 448, coverage 71 %, rim 29 %",
                        [strip([("lit layer alone (on dark)", on(lit, DARK)), ("unlit + lit layer added x0.6 (on dark)", Image.fromarray(add.astype(np.uint8), "RGBA")), ("lit Qwen composite (gated)", on(Image.open(PICK / "decor_lantern_sang_ghep.png").convert("RGBA"), DARK))],
                               "decor_lantern_sang.png: paper-only additive layer, same 204x672 canvas", "Lit Qwen 77002 passes the gate (4.0 px, rim 25 %); composite 4.01 px, rim 24 %")]), "bang_DEN-01_den-long.png")
    save(standing_board("CN-02", "bush decor_bush.png (0.8 rabbit, 360 px; Qwen edit from the approved tree 142109, foliage recoloured by script)", PICK / "decor_bush.png", 0.8,
                        sorted((B / "bui").glob("bui_tu-cay_*_src.png")) + sorted((B / "bui").glob("bui_B_*_src.png")), "Gate: 3.98 px at 448, coverage 89 %, rim 26 %"), "bang_CN-02_bui.png")
    save(standing_board("CN-01", "tree decor_tree.png (reused pha 0 pick 142109, 2.8 rabbit)", PICK / "decor_tree.png", 2.8, [], "Gate: 4.0 px at 448, coverage 73 %, rim 21 % (pha 0 luot 3 APPROVED)"), "bang_CN-01_cay.png")


def clip_boards():
    for name, title in (("THO-10_tho-b_tho", "THO-10 rabbit B idle breathe + blink (approved idle_14b_94003, 12 @ 12 fps)"), ("THO-11_am-tra", "THO-11 rabbit B works the tea station (Wan 2.2 14B from the station still, seed 98001, 16 @ 12 fps)")):
        d = PICK / "clips" / name
        frames = [Image.open(p).convert("RGBA") for p in sorted((d / "frames").glob("*.png"))]
        cells = [(f"{i:02d}", on(f, LAWN, 4)) for i, f in enumerate(frames)]
        rows = []
        per = 8 if frames[0].width < 300 else 4
        for k in range(0, len(cells), per):
            rows.append(strip(cells[k:k + per], title if k == 0 else "", "256 px per rabbit height (art bible 16, type E)" if k == 0 else ""))
        k = 110 / 256
        small = [(f"{i:02d}", on(f.resize((round(f.width * k), round(f.height * k)), Image.LANCZOS), LAWN, 4)) for i, f in enumerate(frames)]
        rows.append(strip(small, "Game size (rabbit 110 px)"))
        rows.append(strip([("checker", on(frames[len(frames) // 2], None)), ("dark", on(frames[len(frames) // 2], DARK)), ("400% edge", edge_zoom(frames[len(frames) // 2]))], "Alpha, middle frame"))
        save(stack(rows), f"bang_{name}.png")


if __name__ == "__main__":
    standing_boards()
    ground_boards()
    clip_boards()
    slice_board()
