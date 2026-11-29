import json
import sys
from pathlib import Path
from PIL import Image
sys.path.insert(0, str(Path(__file__).parent))
import gen2
import process as P

ROOT = Path(__file__).resolve().parent.parent
R2 = ROOT / "r2"


def main():
    results = {"rabbit_b": json.loads((ROOT / "ref" / "tho-b_448.metrics.json").read_text())}
    for method in ("A", "B"):
        for name, a in gen2.ASSETS.items():
            target = (round(a["rabbits"] * P.DENSITY) + 3) // 4 * 4
            for seed in a["seeds"]:
                tag = f"{name}_{method}_{seed}"
                folder = R2 / method / name
                if not (folder / f"{tag}.png").exists():
                    continue
                c = P.clean(Image.open(folder / f"{tag}.png"), Image.open(folder / f"{tag}_cut.png"))
                out, under = P.to_height(P.bleed(c), target)
                out.save(folder / f"{tag}_src.png")
                m = P.measure(out, a["rabbits"])
                k = target / out.height if under else 1.0
                m.update({"target_h": target, "out_h": out.height, "below_density": under,
                          "outer_line_px_at_448": round(m["outer_line_px"] * k, 2), "warm_line_px_at_448": round(m["warm_line_px"] * k, 2)})
                (folder / f"{tag}_src.metrics.json").write_text(json.dumps(m, indent=2), newline="\n")
                results[tag] = m
                print(f"{tag:22s} h={out.height}/{target} strict={m['outer_line_px_at_448']}/{m['outline_coverage']:.2f} warm={m['warm_line_px_at_448']}/{m['warm_line_coverage']:.2f}", flush=True)
    (R2 / "metrics.json").write_text(json.dumps(results, indent=2), newline="\n")


main()
