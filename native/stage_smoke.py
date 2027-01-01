"""stage_smoke.py prefix [processes] [reverse]: run an empty battle on each of a set of stages and see whether the engine reports errors. reverse runs them backwards; compare with the forward run to see whether battles influence each other"""
import json, sys, time
from arksim import HERE, Pool
from lang import EN
pre, n, back = sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 2, "reverse" in sys.argv
with Pool(n) as p:
    st = [s for s in p.ask({"op": "stages", "match": "" if pre == "all" else pre})["stages"] if (pre == "all" or s["id"].startswith(pre)) and s["level"]]
    seen = set(); st = [s for s in st if (s["level"], s["difficulty"]) not in seen and not seen.add((s["level"], s["difficulty"]))][::-1 if back else 1]  # Run the same map at the same difficulty only once
    t = time.time(); print(len(st), ("stages" if EN else "关"), flush=True)
    jobs = [{"id": s["id"], "stage": s["id"], "seed": 1, "squad": [], "actions": [{"op": "set_life", "value": 9999}], "paths": True, "stop": {"tick": 20000}} for s in st]
    rs = p.run(jobs, lambda a, b: a % 20 == 0 and print(a, b, (f"{time.time()-t:.0f} s" if EN else f"{time.time()-t:.0f}秒"), flush=True))
gone = [r for r in rs if "FailedToLoad" in str(r.get("error")) or "GameDataException" in str(r.get("error"))]  # Maps of past events that are no longer in the client
bad = [r for r in rs if r not in gone and ("error" in r or r.get("engine_errors") or r["result"] not in ("WIN", "LOSE", "TICK"))]
(HERE / "out").mkdir(exist_ok=True); json.dump({r["id"]: {k: v for k, v in r.items() if k != "ms"} for r in rs}, open(HERE / f"out/stage_{pre}{'_back' if back else ''}.json", "w", encoding="utf-8"), ensure_ascii=False)
print((f"{len(rs)} stages, {time.time()-t:.0f} s, no map in the client {len(gone)}, unfinished {sum(r.get('result') == 'TICK' for r in rs)}, with problems {len(bad)}" if EN else f"{len(rs)} 关，{time.time()-t:.0f} 秒，客户端里没有地图的 {len(gone)}，没打完的 {sum(r.get('result') == 'TICK' for r in rs)}，有问题 {len(bad)}"))
for r in bad: print(r["id"], r.get("result"), str(r.get("error"))[:300], str(r.get("engine_errors"))[:300])
