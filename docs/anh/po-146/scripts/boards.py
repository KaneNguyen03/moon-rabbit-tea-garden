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
        if " rabbit " not in line and not line.startswith("formula"):
            break
        found = re.match(r"(\S+) rabbit ([\d.]+) px tall at screen \((\d+),(\d+)\)", line)
        if found:
            spots[found.group(1)] = (float(found.group(2)), int(found.group(3)), int(found.group(4)))
    return spots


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


def main(shots, loops, board, out):
    out.mkdir(parents=True, exist_ok=True)
    phase = Image.open(board).convert("RGB")
    night, day = Image.open(shots / "146-dem.png").convert("RGB"), Image.open(shots / "146-ngay.png").convert("RGB")
    row([label(fit(phase, 1920), "Pha 1: bảng ghép bằng script"), label(night, "#146 Unity 22:00, 1080x1920"), label(day, "#146 Unity 12:00")]).save(out / "146-canh-bang-pha1.png")
    tablet = [Image.open(shots / f"146-{h}-4x3.png").convert("RGB") for h in ("dem", "ngay")]
    row([label(tablet[0], "4:3 1440x1920, 22:00"), label(tablet[1], "4:3, 12:00")]).save(out / "146-4x3.png")
    full = Image.open(shots / "146-dem-day-du.png").convert("RGB")
    warm = np.asarray(full).astype(np.int32)
    score = warm[..., 0] + warm[..., 1] - 2 * warm[..., 2]
    score[: full.height * 2 // 5] = -999
    score[full.height * 13 // 20:] = -999
    score[:, full.width * 7 // 20:] = -999
    ly, lx = np.unravel_index(np.argmax(score), score.shape)
    lamp_box = (max(0, lx - 150), max(0, ly - 120), min(full.width, lx + 150), min(full.height, ly + 260))
    full.crop(lamp_box).resize(((lamp_box[2] - lamp_box[0]) * 2, (lamp_box[3] - lamp_box[1]) * 2), Image.NEAREST).save(out / "146-dem-200-den.png")
    for name in ("146-dem", "146-ngay", "146-dem-4x3", "146-ngay-4x3", "146-dem-gan", "146-ngay-gan", "146-truoc", "146-dem-day-du"):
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
    main(Path(sys.argv[1]), Path(sys.argv[2]), Path(sys.argv[3]), Path(sys.argv[4]))
