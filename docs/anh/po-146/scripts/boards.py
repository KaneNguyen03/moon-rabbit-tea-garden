import json
import re
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw, ImageFont

LOOP_FPS = 12


def font(size):
    for name in ("DejaVuSans.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", "C:/Windows/Fonts/arial.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            continue
    return ImageFont.load_default()


def label(image, text):
    out = Image.new("RGB", (image.width, image.height + 56), (27, 30, 69))
    out.paste(image, (0, 56))
    ImageDraw.Draw(out).text((16, 12), text, fill=(255, 244, 224), font=font(30))
    return out


def row(images, gap=16):
    height = max(i.height for i in images)
    out = Image.new("RGB", (sum(i.width for i in images) + gap * (len(images) - 1), height), (20, 20, 30))
    x = 0
    for image in images:
        out.paste(image, (x, 0))
        x += image.width + gap
    return out


def fit(image, height):
    return image.resize((round(image.width * height / image.height), height), Image.LANCZOS)


def measures(path, frame="146-dem"):
    spots = {}
    lines = Path(path).read_text().splitlines()
    starts = [i for i, line in enumerate(lines) if line.startswith(frame + " ")]
    block = lines[starts[-1] + 1:] if starts else []
    for line in block:
        if re.match(r"146-\S+ \d+x\d+ ", line):
            break
        found = re.match(r"(\S+) rabbit ([\d.]+) px tall at screen \((\d+),(\d+)\)", line)
        if found:
            spots[found.group(1)] = (float(found.group(2)), int(found.group(3)), int(found.group(4)))
    return spots


def facts(path, frame):
    lines = Path(path).read_text().splitlines()
    starts = [i for i, line in enumerate(lines) if line.startswith(frame + " ")]
    lamps, counters = [], ""
    for line in lines[starts[-1] + 1:] if starts else []:
        if re.match(r"146-\S+ \d+x\d+ ", line):
            break
        found = re.match(r"lamp at \(([-\d.]+),([-\d.]+)\) screen \((-?\d+),(-?\d+)\)", line)
        if found:
            lamps.append((int(found.group(3)), int(found.group(4))))
        if line.startswith("render counters"):
            counters = line.split("; ", 1)[1]
    return lamps, counters


def backdrop(size, kind):
    if kind == "check":
        tile = Image.new("RGB", (16, 16), (200, 200, 200))
        ImageDraw.Draw(tile).rectangle((0, 0, 7, 7), fill=(240, 240, 240))
        ImageDraw.Draw(tile).rectangle((8, 8, 15, 15), fill=(240, 240, 240))
        out = Image.new("RGB", size)
        for y in range(0, size[1], 16):
            for x in range(0, size[0], 16):
                out.paste(tile, (x, y))
        return out
    return Image.new("RGB", size, (61, 131, 105) if kind == "lawn" else (43, 36, 32))


def sheet(art, out):
    names = ["Stand/prop_am-tra.png", "Stand/prop_am-tra_nap-mo.png", "Stand/prop_am-tra_ngam.png", "Stand/prop_am-tra_than.png", "Stand/decor_lantern.png", "Stand/decor_lantern_sang.png", "Stand/decor_tree.png", "Stand/decor_bush.png", "Flat/pad_vong-da.png", "Flat/loi_thang.png", "Flat/loi_cong.png", "Frames/THO-10/THO-10_00.png", "Frames/THO-11/THO-11_00.png", "Frames/THO-11/THO-11_06.png", "Frames/THO-12/THO-12_00.png", "Frames/THO-12/THO-12_06.png"]
    cell = 200
    rows = []
    for name in names:
        picture = Image.open(art / name).convert("RGBA")
        scale = min(cell / picture.width, cell / picture.height)
        small = picture.resize((max(1, round(picture.width * scale)), max(1, round(picture.height * scale))), Image.LANCZOS)
        cells = []
        for kind in ("check", "lawn", "dark"):
            ground = backdrop((cell, cell), kind).convert("RGBA")
            ground.alpha_composite(small, ((cell - small.width) // 2, cell - small.height))
            cells.append(ground.convert("RGB"))
        alpha = np.asarray(picture)[..., 3]
        ys, xs = np.where((alpha > 20) & (alpha < 235))
        cx, cy = (int(xs[len(xs) // 2]), int(ys[len(ys) // 2])) if len(xs) else (picture.width // 2, picture.height // 2)
        box = (max(0, cx - 25), max(0, cy - 25), max(0, cx - 25) + 50, max(0, cy - 25) + 50)
        zoom = backdrop((50, 50), "lawn").convert("RGBA")
        zoom.alpha_composite(picture.crop(box))
        cells.append(zoom.convert("RGB").resize((cell, cell), Image.NEAREST))
        rows.append(label(row(cells, gap=4), f"{name}  {picture.width}x{picture.height}  (ô cờ, cỏ #3D8369, #2B2420, mép 400 %)"))
    half = (len(rows) + 1) // 2
    columns = []
    for part in (rows[:half], rows[half:]):
        column = Image.new("RGB", (max(r.width for r in part), sum(r.height for r in part)), (20, 20, 30))
        y = 0
        for r in part:
            column.paste(r, (0, y))
            y += r.height
        columns.append(column)
    row(columns).save(out / "preview_qa_sheet.png")


def line_width(shot, x, foot, tall):
    grey = np.asarray(shot.convert("L")).astype(np.float32)
    widths = []
    for y in range(int(foot - tall * 0.6), int(foot - tall * 0.15)):
        line = grey[y, max(0, x - int(tall * 0.6)): x + int(tall * 0.6)]
        cols = np.where(line > 200)[0]
        if len(cols) < 4:
            continue
        for edge, step in ((cols[0], -1), (cols[-1], 1)):
            beyond = [line[k] for k in range(edge + step, edge + step * 9, step) if 0 <= k < len(line)]
            if len(beyond) < 8:
                continue
            ground = float(np.median(beyond[5:]))
            widths.append(sum(1 for v in beyond[:5] if v < ground - 8 or ground + 10 < v < 180))
    return (float(np.median(widths)) if widths else float("nan")), len(widths)


def main(shots, loops, board, out, art=None):
    out.mkdir(parents=True, exist_ok=True)
    if art is not None:
        sheet(art, out)
    phase = Image.open(board).convert("RGB")
    night, day = Image.open(shots / "146-dem.png").convert("RGB"), Image.open(shots / "146-ngay.png").convert("RGB")
    row([label(fit(phase, 1920), "Pha 1: bảng ghép bằng script"), label(night, "#146 Unity 22:00, 1080x1920"), label(day, "#146 Unity 12:00")]).save(out / "146-canh-bang-pha1.png")
    tablet = [Image.open(shots / f"146-{h}-4x3.png").convert("RGB") for h in ("dem", "ngay")]
    row([label(tablet[0], "4:3 1440x1920, 22:00"), label(tablet[1], "4:3, 12:00")]).save(out / "146-4x3.png")
    before = Image.open(shots / "146-truoc.png").convert("RGB")
    row([label(before, "Trước: vườn 2D (main)"), label(night, "Sau: #146, 2.5D, 22:00")]).save(out / "146-truoc-sau.png")
    near = [Image.open(shots / f"{n}.png").convert("RGB") for n in ("146-truoc-gan", "146-dem-gan")]
    row([label(near[0], "Trước: trạm ấm trà, 2D"), label(near[1], "Sau: trạm ấm trà, 2.5D, THO-11")]).save(out / "146-truoc-sau-gan.png")
    rain = [Image.open(shots / f"146-mua-{h}.png").convert("RGB") for h in ("dem", "ngay")]
    row([label(rain[0], "Mưa, 22:00"), label(rain[1], "Mưa, 12:00")]).save(out / "146-mua.png")
    wide = [Image.open(shots / f"146-{h}-16x10.png").convert("RGB") for h in ("dem", "ngay")]
    row([label(wide[0], "16:10 1200x1920, 22:00"), label(wide[1], "16:10, 12:00")]).save(out / "146-16x10.png")
    lamps, counters = facts(shots / "146-do.txt", "146-dem")
    if lamps:
        lx, ly = lamps[0]
        lamp_box = (max(0, min(night.width - 300, lx - 150)), max(0, ly - 260), max(0, min(night.width - 300, lx - 150)) + 300, max(0, ly - 260) + 380)
        night.crop(lamp_box).resize((600, 760), Image.NEAREST).save(out / "146-dem-200-den.png")
    for name in ("146-dem", "146-ngay", "146-dem-4x3", "146-ngay-4x3", "146-dem-16x10", "146-ngay-16x10", "146-mua-dem", "146-mua-ngay", "146-dem-gan", "146-ngay-gan", "146-truoc", "146-truoc-gan", "146-dem-day-du"):
        Image.open(shots / f"{name}.png").convert("RGB").save(out / f"{name}.png")
    spots = measures(shots / "146-do.txt")
    tall, x, foot = spots["am-tra"]
    box = (x - 120, int(foot - tall * 1.6), x + 300, int(foot + tall * 0.6))
    night.crop(box).resize(((box[2] - box[0]) * 2, (box[3] - box[1]) * 2), Image.NEAREST).save(out / "146-dem-200.png")
    tall6, x6, foot6 = spots["tra-sua"]
    box6 = (x6 - 150, int(foot6 - tall6 * 1.5), min(night.width, x6 + 70), int(foot6 + tall6 * 0.5))
    night.crop(box6).resize(((box6[2] - box6[0]) * 2, (box6[3] - box6[1]) * 2), Image.NEAREST).save(out / "146-dem-200-tra-sua.png")
    small = night.convert("L").resize((night.width // 4, night.height // 4), Image.LANCZOS)
    small.save(out / "146-dem-xam-25.png")
    grey = np.asarray(small).astype(np.float32)
    garden = grey[int(grey.shape[0] * 0.12): int(grey.shape[0] * 0.88)]
    window = 7
    best = (0, 0, 0)
    for yy in range(0, garden.shape[0] - window):
        for xx in range(0, garden.shape[1] - window):
            mean = garden[yy:yy + window, xx:xx + window].mean()
            if mean > best[0]:
                best = (mean, xx * 4, (yy + int(grey.shape[0] * 0.12)) * 4)
    width, samples = line_width(night, x6, foot6, tall6)
    report = {
        "rabbit_px": {k: v[0] for k, v in spots.items()},
        "brightest_7x7_at_25pc": {"mean": round(float(best[0]), 1), "x": best[1], "y": best[2]},
        "rabbit_outline_px_on_screen_median": width,
        "outline_samples": samples,
        "default_garden_146_dem": counters,
        "full_garden_146_dem_day_du": facts(shots / "146-do.txt", "146-dem-day-du")[1],
    }
    (out / "146-do.json").write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps(report, indent=2))
    for station in sorted(p for p in loops.iterdir() if p.is_dir()):
        frames = sorted(station.glob("f*.png"))
        if not frames:
            continue
        first = Image.open(frames[0]).convert("RGB")
        w, h = first.size
        crop = (w // 2 - 330, h // 2 - 420, w // 2 + 330, h // 2 + 240)
        pictures = [Image.open(f).convert("RGB").crop(crop).resize((440, 440), Image.LANCZOS) for f in frames]
        pictures[0].save(out / f"146-{station.name}-vong.gif", save_all=True, append_images=pictures[1:], duration=round(1000 / LOOP_FPS), loop=0, optimize=True)
        strip = row([p.resize((220, 220)) for p in pictures[:: max(1, len(pictures) // 8)][:8]], gap=4)
        label(strip, f"{station.name}: {len(frames)} khung, {(station / 'clip.txt').read_text().strip() if (station / 'clip.txt').exists() else ''}").save(out / f"146-{station.name}-vong-khung.png")


if __name__ == "__main__":
    main(Path(sys.argv[1]), Path(sys.argv[2]), Path(sys.argv[3]), Path(sys.argv[4]), Path(sys.argv[5]) if len(sys.argv) > 5 else None)
