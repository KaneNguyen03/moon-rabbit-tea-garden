import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.path.insert(0, str(Path(__file__).parent))
import gen

ROOT = Path(__file__).resolve().parent.parent
GRASS = (61, 131, 105)
PANEL = (34, 40, 52)
TEXT = (240, 234, 222)
MUTED = (170, 176, 190)
GAME_RABBIT = 110
LIMIT = 4.5
PICKS = {"tram-am-tra": 131002, "cay": 132002, "den-da": 133002}
NAMES = {"tram-am-tra": "TRAM-01 trạm ấm trà (1,0 thỏ, 448 px)", "cay": "CN-01 cây tán tròn (3,0 thỏ, 1344 px)", "den-da": "DEN-02 đèn đá + vũng sáng DEN-04 (0,8 thỏ, 360 px)"}


def font(size, bold=False):
    return ImageFont.truetype(r"C:\Windows\Fonts\arialbd.ttf" if bold else r"C:\Windows\Fonts\arial.ttf", size)


F_T, F_H, F_B, F_S = font(44, True), font(30, True), font(22), font(18)
METRICS = json.loads((ROOT / "metrics.json").read_text())
RABBIT = Image.open(ROOT / "ref" / "tho-b_448.png").convert("RGBA")
POOL = Image.open(ROOT / "ref" / "vung-sang-den.png").convert("RGBA")


def src(method, name, seed):
    return Image.open(ROOT / method / name / f"{name}_{method}_{seed}_src.png").convert("RGBA")


def verdict(m):
    pairs = [(m.get("outer_line_px_at_448", m["outer_line_px"]), m["outline_coverage"]), (m.get("warm_line_px_at_448", m["warm_line_px"]), m["warm_line_coverage"])]
    return "ĐẠT" if any(2.5 <= w <= LIMIT and c >= 0.6 for w, c in pairs) else "KHÔNG ĐẠT"


def line_text(m):
    w1 = m.get("outer_line_px_at_448", m["outer_line_px"])
    w2 = m.get("warm_line_px_at_448", m["warm_line_px"])
    return f"nét màu #7E3F3C: {w1:.1f} px, phủ {m['outline_coverage']*100:.0f}% · nét ấm bất kỳ: {w2:.1f} px, phủ {m['warm_line_coverage']*100:.0f}% · trên màn ≈ {w1*GAME_RABBIT/448:.2f}–{w2*GAME_RABBIT/448:.2f} px · phép thử nét: {verdict(m)}"


def scaled(img, h):
    return img.resize((max(1, round(img.width * h / img.height)), h), Image.LANCZOS)


def shadow(w):
    sh = Image.new("RGBA", (w, max(4, w // 4)), (0, 0, 0, 0))
    d = ImageDraw.Draw(sh)
    d.ellipse((0, 0, sh.width - 1, sh.height - 1), fill=(27, 30, 69, 90))
    return sh


def add_pool(canvas, cx, cy, radius):
    pool = POOL.resize((radius * 2, round(radius * 2 * 0.55)), Image.LANCZOS)
    layer = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    layer.paste(pool, (cx - pool.width // 2, cy - pool.height // 2))
    base = np.array(canvas).astype(np.float32)
    p = np.array(layer).astype(np.float32)
    base[..., :3] = np.clip(base[..., :3] + p[..., :3] * p[..., 3:4] / 255.0, 0, 255)
    return Image.fromarray(base.astype(np.uint8), "RGBA")


def game_scene(items, w, h, pool_for=None):
    c = Image.new("RGBA", (w, h), GRASS + (255,))
    base_y = h - 30
    x = 30 if pool_for is None else 120
    placed = []
    for img, rabbits in items:
        s = scaled(img, max(4, round(GAME_RABBIT * rabbits)))
        placed.append((s, x))
        x += s.width + (40 if pool_for is None else 140)
    if pool_for is not None:
        s, px = placed[pool_for]
        c = add_pool(c, px + s.width // 2, base_y, round(GAME_RABBIT * 1.5))
    for s, px in placed:
        sh = shadow(round(s.width * 0.9))
        c.alpha_composite(sh, (px + (s.width - sh.width) // 2, base_y - sh.height // 2))
        c.alpha_composite(s, (px, base_y - s.height))
    return c


def edge_zoom(img, size=56, zoom=4):
    a = np.array(img)[..., 3]
    y = int(img.height * 0.4)
    xs = np.flatnonzero(a[y] > 64)
    x = int(xs[0]) if xs.size else img.width // 2
    box = (max(0, x - size // 2), max(0, y - size // 2), max(0, x - size // 2) + size, max(0, y - size // 2) + size)
    crop = img.crop(box)
    bg = Image.new("RGBA", crop.size, GRASS + (255,))
    bg.alpha_composite(crop)
    return bg.resize((size * zoom, size * zoom), Image.NEAREST)


def section(name):
    a = gen.ASSETS[name]
    seed = PICKS[name]
    pa, pb = src("A", name, seed), src("B", name, seed)
    ma, mb = METRICS[f"{name}_A_{seed}"], METRICS[f"{name}_B_{seed}"]
    full_h = max(pa.height, pb.height, RABBIT.height)
    W = 3000
    var_h = 260
    game_w, game_h = 700 if name != 'den-da' else 900, round(GAME_RABBIT * max(a["rabbits"], 1.0)) + 140
    H = 70 + 50 + full_h + 170 + game_h * 4 + 90 + 260 + 50 + (var_h + 100) * 2 + 40
    sec = Image.new("RGBA", (W, H), PANEL + (255,))
    d = ImageDraw.Draw(sec)
    d.text((30, 20), f"{NAMES[name]} · chọn seed {seed}", font=F_H, fill=TEXT)
    y = 80
    d.text((30, y), "Cỡ nguồn thật (100 %, 448 px mỗi thỏ) trên cỏ #3D8369: thỏ B · A (chỉ SDXL) · B (SDXL rồi Qwen thin trace)", font=F_B, fill=MUTED)
    y += 40
    x = 30
    for label, img, m in (("thỏ B (chuẩn)", RABBIT, METRICS["rabbit_b"]), ("A", pa, ma), ("B", pb, mb)):
        cell = Image.new("RGBA", (max(img.width + 20, 380), full_h + 20), GRASS + (255,))
        cell.alpha_composite(img, (10, full_h + 10 - img.height))
        sec.alpha_composite(cell, (x, y))
        d.text((x, y + full_h + 28), label, font=F_H, fill=TEXT)
        txt = line_text(m) if label != "thỏ B (chuẩn)" else f"nét màu #7E3F3C: {m['outer_line_px']:.1f} px, phủ {m['outline_coverage']*100:.0f}% · nét ấm bất kỳ: {m['warm_line_px']:.1f} px, phủ {m['warm_line_coverage']*100:.0f}% · trên màn ≈ {m['outer_line_game_px']:.2f} px"
        d.multiline_text((x, y + full_h + 66), "\n".join(txt.split(" · ")), font=F_S, fill=MUTED, spacing=4)
        x += cell.width + 40
    if pa.height < round(a["rabbits"] * 448):
        d.text((x, y), f"Dưới mật độ: SDXL 832×1216 chỉ cho\n{pa.height} px / {pb.height} px, cần {round(a['rabbits']*448)} px.\nKhông phóng to (art bible mục 16);\nsố nét đã quy về 448 px/thỏ.", font=F_B, fill=(255, 200, 120))
    y += full_h + 170
    pool = 1 if name == "den-da" else None
    for label, img in (("A", pa), ("B", pb)):
        scene = game_scene([(RABBIT, 1.0), (img, a["rabbits"]), (RABBIT, 1.0)], game_w, game_h, None if pool is None else 1)
        bbox = scene.getbbox()
        sec.alpha_composite(scene, (30, y))
        z2 = scene.resize((scene.width * 2, scene.height * 2), Image.NEAREST)
        sec.alpha_composite(z2.crop((0, 0, min(z2.width, W - game_w - 100), z2.height)), (game_w + 60, y))
        d.text((game_w + 60, y + game_h * 2 + 6), "×2 nearest", font=F_S, fill=MUTED)
        d.text((30, y + game_h + 10), f"{label} · cỡ thật trong game: thỏ {GAME_RABBIT} px", font=F_H, fill=TEXT)
        d.text((30, y + game_h + 54), "cỏ #3D8369, bóng elip DEN-05" + (", vũng sáng DEN-04 (cộng màu, bán kính 1,5 thỏ, ép 0,55 theo góc camera)" if pool is not None else ""), font=F_S, fill=MUTED)
        d.text((30, y + game_h + 84), f"nét ngoài ở cỡ này ≈ {METRICS[f'{name}_{label}_{seed}']['outer_line_game_px']:.2f} px (thỏ B {METRICS['rabbit_b']['outer_line_game_px']:.2f} px); tỉ lệ sáng mép/trong {METRICS[f'{name}_{label}_{seed}']['edge_lum_ratio_game']} (thỏ B {METRICS['rabbit_b']['edge_lum_ratio_game']})", font=F_S, fill=MUTED)
        y += game_h * 2 + 40
    y += 10
    d.text((30, y), "Mép phóng 400 % (nearest) ở cỡ nguồn: thỏ B · A · B", font=F_B, fill=MUTED)
    y += 36
    x = 30
    for img in (RABBIT, pa, pb):
        z = edge_zoom(img)
        sec.alpha_composite(z, (x, y))
        x += z.width + 30
    y += 260
    for method in ("A", "B"):
        d.text((30, y), f"{method}: 4 seed (thu nhỏ). Phép thử nét: 2,5–{LIMIT} px @448 (art bible mục 9; ≤ 1,5 × thỏ B) và phủ viền ≥ 60 %, theo ít nhất một trong hai cách đo", font=F_B, fill=MUTED)
        y += 36
        x = 30
        for s in a["seeds"]:
            img = src(method, name, s)
            t = scaled(img, var_h)
            cell = Image.new("RGBA", (max(t.width, 420) + 20, var_h + 10), GRASS + (255,))
            cell.alpha_composite(t, ((cell.width - t.width) // 2, 5))
            if s == seed:
                ImageDraw.Draw(cell).rectangle((0, 0, cell.width - 1, cell.height - 1), outline=(255, 200, 102), width=4)
            sec.alpha_composite(cell, (x, y))
            m = METRICS[f"{name}_{method}_{s}"]
            w = m.get("outer_line_px_at_448", m["outer_line_px"])
            w2 = m.get("warm_line_px_at_448", m["warm_line_px"])
            d.multiline_text((x, y + var_h + 14), f"{s}: {verdict(m)}\n#7E3F3C {w:.1f} px/{m['outline_coverage']*100:.0f}% · ấm {w2:.1f} px/{m['warm_line_coverage']*100:.0f}%", font=F_S, fill=TEXT, spacing=3)
            x += cell.width + 20
        y += var_h + 100
    return sec.crop((0, 0, W, y + 20))


def main():
    secs = [section(n) for n in PICKS]
    W = max(s.width for s in secs)
    head = 200
    board = Image.new("RGBA", (W, head + sum(s.height + 30 for s in secs)), (22, 26, 36, 255))
    d = ImageDraw.Draw(board)
    d.text((30, 30), "Pha 0 · A/B nét: (A) SDXL + LoRA màu nước + IP-Adapter (thỏ B)  vs  (B) như A rồi Qwen \"thin trace\" nâu mận", font=F_T, fill=TEXT)
    d.text((30, 100), "Prompt, seed, workflow cạnh từng ảnh trong D:\\AI\\poc-2026-11-28\\13-pha0-ab\\{A,B}\\<vật>\\. Nét đo bằng scripts/process.py (quét từ mép vào, đếm điểm mực gần #7E3F3C); thỏ B đo được 3,0 px, phủ 96 %.", font=F_B, fill=MUTED)
    d.text((30, 136), "Cỡ trong game: thỏ 110 px trên màn 1080×1920 ở zoom mặc định (art bible mục 15). Ô vàng = ảnh chọn cho bảng.", font=F_B, fill=MUTED)
    y = head
    for s in secs:
        board.alpha_composite(s, (0, y))
        y += s.height + 30
    board.convert("RGB").save(ROOT / "bang-ab-net.png", optimize=True)
    for n, s in zip(PICKS, secs):
        s.convert("RGB").save(ROOT / f"bang-ab-net_{n}.png", optimize=True)
    print(board.size)


if __name__ == "__main__":
    main()
