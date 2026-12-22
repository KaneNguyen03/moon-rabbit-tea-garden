import sys
from pathlib import Path

from PIL import Image

sys.path.insert(0, str(Path(__file__).parent))
import gen3
import process as P

ROOT = Path(__file__).resolve().parent.parent
R2 = ROOT / "r2"
R3 = ROOT / "r3"
sys.argv = [sys.argv[0], sys.argv[1]]
import board2
import gen2

TREE_SEEDS = list(range(142101, 142111))
TREE_PICK = "142109_xanh"
LANTERN_VARIANTS = ["143001_recolour_75001", "143001_recolour_75002", "143001_recolour_75003", "143002_recolour_75001", "143002_recolour_75002"]


def ensure_tree_a():
    for s in TREE_SEEDS:
        raw = R3 / "green" / "A" / "cay" / f"cay_A_{s}.png"
        out = R3 / "green" / "A" / "cay" / f"cay_A_{s}_src.png"
        if out.exists():
            continue
        out.parent.mkdir(parents=True, exist_ok=True)
        c = P.clean(Image.open(raw), Image.open(raw.with_name(raw.stem + "_cut.png")))
        o, _ = P.to_height(P.bleed(c), 1256)
        o.save(out)


def src(method, name, seed):
    if name == "cay":
        return R3 / "green" / method / "cay" / f"cay_{method}_{str(seed).split('_')[0] if method == 'A' else seed}_src.png"
    if name == "den-da" and method == "B":
        return R3 / "recolour" / "den-da" / f"den-da_B_{seed}_src.png"
    if name == "den-da":
        return R2 / "A" / "den-da" / f"den-da_A_{str(seed).split('_')[0]}_src.png"
    return R2 / method / name / f"{name}_{method}_{seed}_src.png"


def main():
    ensure_tree_a()
    board2.src = src
    gen2.ASSETS["cay"]["rabbits"] = 2.8
    gen2.ASSETS["cay"]["seeds"] = [TREE_PICK] + TREE_SEEDS
    gen2.ASSETS["den-da"]["seeds"] = LANTERN_VARIANTS
    board2.PICKS = {"tram-am-tra": 141003, "cay": TREE_PICK, "den-da": "143001_recolour_75003"}
    board2.NAMES["cay"] = "CN-01 cây (2,8 thỏ, 1254 px; trace ở 896×1536; tán đổi màu bằng script)"
    board2.NAMES["den-da"] = "DEN-02 đèn đá + vũng sáng DEN-04 (0,8 thỏ, 360 px; đá đổi màu bằng Qwen có mặt nạ)"
    board2.main()


if __name__ == "__main__":
    main()
