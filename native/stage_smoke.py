"""stage_smoke.py 前缀 [进程数] [reverse]：把一批关卡各放一局空场，看引擎有没有报错；reverse 倒着跑，用来和正着跑的结果比，查各局之间有没有互相影响"""
import json, sys, time
from arksim import HERE, Pool
pre, n, back = sys.argv[1], int(sys.argv[2]) if len(sys.argv) > 2 else 2, "reverse" in sys.argv
with Pool(n) as p:
    st = [s for s in p.ask({"op": "stages", "match": "" if pre == "all" else pre})["stages"] if (pre == "all" or s["id"].startswith(pre)) and s["level"]]
    seen = set(); st = [s for s in st if (s["level"], s["difficulty"]) not in seen and not seen.add((s["level"], s["difficulty"]))][::-1 if back else 1]  # 同一张地图同一难度只跑一次
    t = time.time(); print(len(st), "关", flush=True)
    jobs = [{"id": s["id"], "stage": s["id"], "seed": 1, "squad": [], "actions": [{"op": "set_life", "value": 9999}], "paths": True, "stop": {"tick": 20000}} for s in st]
    rs = p.run(jobs, lambda a, b: a % 20 == 0 and print(a, b, f"{time.time()-t:.0f}秒", flush=True))
gone = [r for r in rs if "FailedToLoad" in str(r.get("error")) or "GameDataException" in str(r.get("error"))]  # 往期活动的地图，客户端里已经没有了
bad = [r for r in rs if r not in gone and ("error" in r or r.get("engine_errors") or r["result"] not in ("WIN", "LOSE", "TICK"))]
(HERE / "out").mkdir(exist_ok=True); json.dump({r["id"]: {k: v for k, v in r.items() if k != "ms"} for r in rs}, open(HERE / f"out/stage_{pre}{'_back' if back else ''}.json", "w", encoding="utf-8"), ensure_ascii=False)
print(f"{len(rs)} 关，{time.time()-t:.0f} 秒，客户端里没有地图的 {len(gone)}，没打完的 {sum(r.get('result') == 'TICK' for r in rs)}，有问题 {len(bad)}")
for r in bad: print(r["id"], r.get("result"), str(r.get("error"))[:300], str(r.get("engine_errors"))[:300])
