import subprocess
import sys
from pathlib import Path

WIDTH, HEIGHT = 1080, 1920
HOURS = ("1200", "1500", "1700", "1730", "1800", "1900", "0530", "0600", "0700")
BASE = "1500"
OLD_BOXES = [(340, 860, 440, 900), (100, 1020, 190, 1060)]
FOOT_BOXES = [((814, 1306), (-70, -15, 70, 15)), ((266, 1306), (-75, -21, 75, 4))]
SHARES = (("third", 1 / 3), ("half", 1 / 2), ("whole", 1.0))


def grey(path):
    raw = subprocess.run(
        ["ffmpeg", "-loglevel", "error", "-i", str(path), "-vf", f"scale={WIDTH}:{HEIGHT}", "-f", "rawvideo", "-pix_fmt", "gray", "-"],
        check=True, capture_output=True).stdout
    return raw


def box_mean(raw, box):
    x0, y0, x1, y1 = box
    return sum(sum(raw[y * WIDTH + x0:y * WIDTH + x1]) for y in range(y0, y1)) / ((x1 - x0) * (y1 - y0))


def ellipse_mean(raw, rect, share):
    x0, y0, x1, y1 = rect
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    rx, ry = (x1 - x0) / 2 * share, (y1 - y0) / 2 * share
    total = count = 0
    for y in range(max(0, int(cy - ry)), min(HEIGHT, int(cy + ry) + 1)):
        for x in range(max(0, int(cx - rx)), min(WIDTH, int(cx + rx) + 1)):
            if ((x + 0.5 - cx) / rx) ** 2 + ((y + 0.5 - cy) / ry) ** 2 <= 1:
                total += raw[y * WIDTH + x]
                count += 1
    return total / count if count else float("nan")


def decisive_boxes(feet):
    boxes = list(OLD_BOXES)
    for (fx, fy), (dx0, dy0, dx1, dy1) in zip(feet, [b for _, b in FOOT_BOXES]):
        boxes.append((fx + dx0, fy + dy0, fx + dx1, fy + dy1))
    return boxes


def read_pools(path, skip):
    pools = []
    for line in Path(path).read_text().splitlines():
        name, x0, y0, x1, y1, scale, alpha = line.split()
        rect = tuple(round(float(v)) for v in (x0, y0, x1, y1))
        if rect[0] < 0 or rect[1] < 0 or rect[2] > WIDTH or rect[3] > HEIGHT or name in skip:
            continue
        pools.append((name, rect))
    return pools


def main():
    folder = Path(sys.argv[1])
    pools_file = sys.argv[2]
    feet = [tuple(int(v) for v in p.split(",")) for p in sys.argv[3].split(";")] if len(sys.argv) > 3 and sys.argv[3] else [f for f, _ in FOOT_BOXES]
    skip = set(sys.argv[4].split(";")) if len(sys.argv) > 4 and sys.argv[4] else set()
    dropped = {int(v) for v in sys.argv[5].split(";")} if len(sys.argv) > 5 and sys.argv[5] else set()
    every = decisive_boxes(feet)
    boxes = [b for i, b in enumerate(every, 1) if i not in dropped]
    pools = read_pools(pools_file, skip)
    frames = {hour: grey(folder / f"270-den-{hour}.png") for hour in HOURS}
    for label, chosen in (("decisive", boxes), ("all four boxes", every)):
        means = {hour: sum(box_mean(frames[hour], b) for b in chosen) / len(chosen) for hour in HOURS}
        print(label, chosen)
        for hour in HOURS:
            print(f"  {hour} {means[hour]:.1f} {(means[hour] / means[BASE] - 1) * 100:+.1f}%")
    for label, share in SHARES:
        print(f"pools, centre {label}" if share < 1 else "pools, whole")
        per = {hour: [ellipse_mean(frames[hour], rect, share) for _, rect in pools] for hour in HOURS}
        for i, (name, rect) in enumerate(pools):
            row = " ".join(f"{hour}:{(per[hour][i] / per[BASE][i] - 1) * 100:+.1f}%" for hour in ("1700", "1800", "1900"))
            print(f"  {name} {rect} {row}")
        for hour in HOURS:
            mean = sum(per[hour]) / len(per[hour])
            base = sum(per[BASE]) / len(per[BASE])
            print(f"  all {hour} {mean:.1f} {(mean / base - 1) * 100:+.1f}%")


main()
