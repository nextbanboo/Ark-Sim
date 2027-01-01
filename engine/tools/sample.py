"""Record a sample for tools/Check: play one battle in the original engine and capture memory before and after every call of the chosen functions. Set up the original engine first, see native/README.md.

  python engine/tools/sample.py plan.json output.bin [--lane A] [--batch 1] [--only address,address] [--per 3] [--mb 400]

--per is how many calls to record per function; recording stops once the file reaches --mb. Much slower than a normal run. Fields protected by the anti-cheat are not recorded.
"""
import argparse, sys
from pathlib import Path
ENG = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ENG.parent / "native"))
from arksim import Engine, path, read_jobs  # noqa: E402
from lang import EN  # noqa: E402

ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
ap.add_argument("plan"); ap.add_argument("out"); ap.add_argument("--lane"); ap.add_argument("--batch"); ap.add_argument("--only")
ap.add_argument("--per", type=int, default=3); ap.add_argument("--mb", type=int, default=400)
a = ap.parse_args()
skip = {l.split("\t")[1] for l in (ENG / "notes/protected.tsv").read_text(encoding="utf-8").splitlines()[1:]}
rows = [l.split("\t") for l in (ENG / "need.tsv").read_text(encoding="utf-8").splitlines()[1:]]
funcs = a.only.split(",") if a.only else sorted({r[4] for r in rows if (not a.lane or r[0] in a.lane) and (not a.batch or r[1] == a.batch)})
funcs = [f for f in funcs if f not in skip]
job = dict(read_jobs(a.plan)[0], grab={"out": path(Path(a.out).resolve()), "classes": path(ENG / "classes.txt"), "funcs": funcs, "per": a.per, "mb": a.mb})
e = Engine("sample", fork=False)
r = e.ask(job)
e.p.kill()
if not r or "error" in r:
    sys.exit((f"Recording failed: {r and r['error']}" if EN else f"没录成：{r and r['error']}"))
print((f"{r['result']}, {r['ticks']} ticks; picked {len(funcs)} functions, reached {r['grab']['hit']}, recorded {r['grab']['samples']} samples" if EN else f"{r['result']}，{r['ticks']} 帧；挑了 {len(funcs)} 个函数，走到 {r['grab']['hit']} 个，录了 {r['grab']['samples']} 份"))
