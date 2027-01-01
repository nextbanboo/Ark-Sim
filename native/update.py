"""See what changed after a game update.

  python update.py save       store the current data (in saved/, a few MB). Run it before prepare.py, or any time after installing
  python update.py            compare with the latest one and list new and changed operators, skills, enemies and stages
  python update.py -v         list every change (only the first few by default)
"""
import argparse
import datetime
import gzip
import hashlib
import json
import sys
from pathlib import Path

from arksim import HERE, Pool, Stop

SAVED = HERE / "saved"
TABLES = {"character": "干员", "skill": "技能", "enemy": "敌人数值", "range": "攻击范围", "token": "召唤物", "equip": "模组"}


def collect(ask):
    """Read all data that affects battles"""
    data = {t: ask({"op": "table", "name": t})["data"] for t in TABLES}
    data["enemy"] = {e["key"]: e["value"] for e in data["enemy"]["enemies"]}
    data["handbook"] = {e["id"]: e for e in ask({"op": "enemies"})["enemies"]}
    stages = ask({"op": "stages"})["stages"]
    data["stage"] = {s["id"]: s for s in stages}
    data["contract"] = {c["id"]: c for c in ask({"op": "contracts"})["contracts"]}
    data["level"] = {}
    for s in stages:  # Maps and waves of the main stages
        if s["id"].startswith("main_") and s["difficulty"] == "NORMAL":
            level = ask({"op": "level", "stage": s["id"]}).get("level")
            data["level"][s["id"]] = hashlib.md5(json.dumps(level, sort_keys=True).encode()).hexdigest()
    return data


def flat(x, at=""):
    if isinstance(x, dict):
        for k, v in x.items():
            yield from flat(v, f"{at}.{k}" if at else k)
    elif isinstance(x, list):
        for i, v in enumerate(x):
            yield from flat(v, f"{at}[{i}]")
    else:
        yield at, x


def names(d):
    """Id to readable name"""
    n = {i: c.get("name") for t in ("character", "token") for i, c in d[t].items()}
    n |= {i: s["levels"][-1].get("name") for i, s in d["skill"].items() if s.get("levels")}
    n |= {i: e.get("name") for i, e in d["handbook"].items()}
    n |= {i: f"{s.get('code')} {s.get('name')}" for i, s in d["stage"].items()}
    n |= {i: c.get("name") for i, c in d["contract"].items()}
    return n


def compare(old, new, most):
    called, lines = names(old) | names(new), []
    label = {**TABLES, "handbook": "敌人图鉴", "stage": "关卡表", "contract": "往期合约", "level": "主线地图和出怪"}
    for t, title in label.items():
        a, b = old.get(t, {}), new.get(t, {})
        name = lambda i: f"{called.get(i) or ''} {i}".strip()
        fresh, gone = [i for i in b if i not in a], [i for i in a if i not in b]
        changed = [i for i in b if i in a and a[i] != b[i]]
        if not (fresh or gone or changed):
            continue
        lines.append(f"{title}：新 {len(fresh)}，改 {len(changed)}，少 {len(gone)}")
        lines += [f"  新 {name(i)}" for i in fresh[:most]] + ([f"  ……还有 {len(fresh) - most} 个新的"] if len(fresh) > most else [])
        lines += [f"  少 {name(i)}" for i in gone[:most]]
        for i in changed[:most]:
            x, y = dict(flat(a[i])), dict(flat(b[i]))
            diff = [f"{k} {x.get(k, '无')} → {y.get(k, '无')}" for k in sorted({*x, *y}) if x.get(k) != y.get(k)]
            lines.append(f"  改 {name(i)}：" + "；".join(diff[:6]) + (f"……共 {len(diff)} 处" if len(diff) > 6 else ""))
        if len(changed) > most:
            lines.append(f"  ……还有 {len(changed) - most} 个改了的，加 -v 全列")
    return lines


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("what", nargs="?", choices=("save",))
    ap.add_argument("-v", action="store_true")
    a = ap.parse_args()
    with Pool(1) as p:
        now = collect(p.ask)
    if a.what == "save":
        SAVED.mkdir(exist_ok=True)
        f = SAVED / f"{datetime.datetime.now():%Y%m%d-%H%M%S}.json.gz"
        f.write_bytes(gzip.compress(json.dumps(now, ensure_ascii=False).encode()))
        print(f"存好了 {f.name}：" + "，".join(f"{TABLES.get(t, t)} {len(v)}" for t, v in now.items()))
        return
    files = sorted(SAVED.glob("*.json.gz"))
    if not files:
        sys.exit("还没有存过，先跑 update.py save")
    lines = compare(json.loads(gzip.decompress(files[-1].read_bytes())), now, 10 ** 9 if a.v else 15)
    print(f"和 {files[-1].name} 比：" + ("没有变化" if not lines else ""))
    print("\n".join(lines))


if __name__ == "__main__":
    try:
        main()
    except Stop as e:
        sys.exit(str(e))
