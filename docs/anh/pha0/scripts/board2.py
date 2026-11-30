import importlib.util
import sys
from pathlib import Path

from PIL import Image, ImageDraw

sys.path.insert(0, str(Path(__file__).parent))
import board as B
import gen2
from qa_sheet import sheet

ROOT = Path(__file__).resolve().parent.parent
R2 = ROOT / "r2"
REPO_TOOL = Path(sys.argv[1]) if len(sys.argv) > 1 else None
PICKS = {"tram-am-tra": 141003, "cay": 142004, "den-da": 143001}
NAMES = {"tram-am-tra": "TRAM-01 trạm ấm trà (1,0 thỏ, 448 px)", "cay": "CN-01 cây tán tròn (3,0 thỏ, 1344 px)", "den-da": "DEN-02 đèn đá + vũng sáng DEN-04 (0,8 thỏ, 360 px)"}


def load_gate():
    spec = importlib.util.spec_from_file_location("do_net", REPO_TOOL)
    mod = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(mod)
    return mod


GATE = load_gate()
GATE_CACHE = {}


def gate(path, rabbits):
    key = str(path)
    if key not in GATE_CACHE:
        GATE_CACHE[key] = GATE.measure(GATE.read_png(path), rabbits)
    return GATE_CACHE[key]


def src(method, name, seed):
    return R2 / method / name / f"{name}_{method}_{seed}_src.png"


def verdict_text(m):
    v = "ĐẠT" if m["passed"] else "KHÔNG ĐẠT"
    return f"phép thử nét: {v} · nét {m['line_px_at_448']:.1f} px @448 · phủ {m['coverage']*100:.0f}% · cao {m['height']}/{m['target_height']}"


def section(name):
    a = gen2.ASSETS[name]
    seed = PICKS[name]
    pb_path = src("B", name, seed)
    pb = Image.open(pb_path).convert("RGBA")
    mb = gate(pb_path, a["rabbits"])
    rb = gate(ROOT / "ref" / "tho-b_448.png", 1.0)
    full_h = max(pb.height, B.RABBIT.height)
    W = 3000
    var_h = 240
    game_w = 700 if name != "den-da" else 900
    game_h = round(B.GAME_RABBIT * max(a["rabbits"], 1.0)) + 140
    n_b = len(a["seeds"])
    H = 400 + full_h + game_h * 2 + 400 + (var_h + 110) * (2 + (n_b > 6))
    sec = Image.new("RGBA", (W, H), B.PANEL + (255,))
    d = ImageDraw.Draw(sec)
    d.text((30, 20), f"{NAMES[name]} · chọn B seed {seed}", font=B.F_H, fill=B.TEXT)
    y = 80
    d.text((30, y), "Cỡ nguồn thật (448 px mỗi thỏ) trên cỏ #3D8369: thỏ B · B (SDXL → Qwen thin trace, lượt 2)", font=B.F_B, fill=B.MUTED)
    y += 40
    x = 30
    for label, img, m in (("thỏ B (chuẩn)", B.RABBIT, rb), ("B", pb, mb)):
        cell = Image.new("RGBA", (max(img.width + 20, 380), full_h + 20), B.GRASS + (255,))
        cell.alpha_composite(img, (10, full_h + 10 - img.height))
        sec.alpha_composite(cell, (x, y))
        d.text((x, y + full_h + 28), label, font=B.F_H, fill=B.TEXT)
        d.multiline_text((x, y + full_h + 66), "\n".join(verdict_text(m).split(" · ")), font=B.F_S, fill=B.MUTED, spacing=4)
        x += cell.width + 40
    y += full_h + 170
    scene = B.game_scene([(B.RABBIT, 1.0), (pb, a["rabbits"]), (B.RABBIT, 1.0)], game_w, game_h, 1 if name == "den-da" else None)
    sec.alpha_composite(scene, (30, y))
    z2 = scene.resize((scene.width * 2, scene.height * 2), Image.NEAREST)
    sec.alpha_composite(z2.crop((0, 0, min(z2.width, W - game_w - 100), z2.height)), (game_w + 60, y))
    d.text((30, y + game_h + 10), f"Cỡ thật trong game: thỏ {B.GAME_RABBIT} px; ×2 nearest bên phải", font=B.F_H, fill=B.TEXT)
    d.text((30, y + game_h + 54), "cỏ #3D8369, bóng elip DEN-05" + (", vũng sáng DEN-04" if name == "den-da" else ""), font=B.F_S, fill=B.MUTED)
    d.text((30, y + game_h + 84), f"nét ở cỡ này ≈ {mb['line_px_at_448'] * B.GAME_RABBIT / 448:.2f} px (thỏ B {rb['line_px_at_448'] * B.GAME_RABBIT / 448:.2f} px)", font=B.F_S, fill=B.MUTED)
    y += game_h * 2 + 40
    d.text((30, y), "Mép phóng 400 % (nearest) ở cỡ nguồn: thỏ B · B", font=B.F_B, fill=B.MUTED)
    y += 36
    x = 30
    for img in (B.RABBIT, pb):
        z = B.edge_zoom(img)
        sec.alpha_composite(z, (x, y))
        x += z.width + 30
    y += 260
    rows = [("B", a["seeds"][i:i + 6]) for i in range(0, n_b, 6)] + [("A", a["seeds"][:6])]
    for method, seeds in rows:
        label = "B: mọi seed, chấm bằng docs/anh/asset-spec/cong-cu/do_net.py" if method == "B" else "A (chỉ để so, không dùng): SDXL không Qwen"
        d.text((30, y), label, font=B.F_B, fill=B.MUTED)
        y += 36
        x = 30
        for s in seeds:
            p = src(method, name, s)
            img = Image.open(p).convert("RGBA")
            t = B.scaled(img, var_h)
            cell = Image.new("RGBA", (max(t.width, 380) + 20, var_h + 10), B.GRASS + (255,))
            cell.alpha_composite(t, ((cell.width - t.width) // 2, 5))
            m = gate(p, a["rabbits"])
            if method == "B" and s == seed:
                ImageDraw.Draw(cell).rectangle((0, 0, cell.width - 1, cell.height - 1), outline=(255, 200, 102), width=4)
            sec.alpha_composite(cell, (x, y))
            d.multiline_text((x, y + var_h + 14), f"{s}: {'ĐẠT' if m['passed'] else 'KHÔNG ĐẠT'}\n{m['line_px_at_448']:.1f} px · phủ {m['coverage']*100:.0f}% · cao {m['height']}", font=B.F_S, fill=B.TEXT, spacing=3)
            x += cell.width + 20
        y += var_h + 100
    return sec.crop((0, 0, W, y + 20))


def main():
    out = ROOT / "r2"
    for name, seed in PICKS.items():
        s = section(name)
        s.convert("RGB").save(out / f"bang-pha0-luot2_{name}.png", optimize=True)
        img = Image.open(src("B", name, seed)).convert("RGBA")
        (out / "qa").mkdir(exist_ok=True)
        sheet(img, f"{name} B seed {seed} (lượt 2) · nguồn {img.width}x{img.height}").save(out / "qa" / f"preview_qa_sheet_{name}_B_{seed}.png", optimize=True)
        print(name, s.size)


if __name__ == "__main__":
    main()
