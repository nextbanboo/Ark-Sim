"""技能的技力、持续时间和干员的基础属性，在客户端里带着反作弊的保护，引擎不去读。这里用网上公开的数据表补上。

第一次查资料时自动下载到 tables/，之后不再联网。游戏更新后重新取：  python tables.py
"""
import json
import sys
import urllib.request
from pathlib import Path

SOURCE = "https://raw.githubusercontent.com/Kengxxiao/ArknightsGameData/master/zh_CN/gamedata/excel/"
FOLDER = Path(__file__).resolve().parent / "tables"
_read, _failed = {}, False


def fetch():
    FOLDER.mkdir(exist_ok=True)
    for name in ("character_table", "char_patch_table", "skill_table"):
        print(f"下载公开数据表 {name}", file=sys.stderr, flush=True)
        with urllib.request.urlopen(SOURCE + name + ".json", timeout=120) as r:
            data = r.read()
        json.loads(data)
        (FOLDER / f"{name}.json").write_bytes(data)


def table(name):
    global _failed
    if name not in _read:
        if _failed:
            return {}
        try:
            if not all((FOLDER / f"{n}_table.json").exists() for n in ("character", "char_patch", "skill")):
                fetch()
            load = lambda n: json.loads((FOLDER / f"{n}_table.json").read_text(encoding="utf-8"))
            _read[name] = {**load("character"), **load("char_patch")["patchChars"]} if name == "character" else load(name)
        except OSError as e:
            _failed = True
            print(f"公开数据表没下载成（{e}），技力、持续时间和基础属性会缺", file=sys.stderr, flush=True)
            return {}
    return _read[name]


def whole(x):
    return int(x) if isinstance(x, float) and x == int(x) else x


def fill(mine, public):
    """引擎没给的数（没有这一项，或者是 None）用公开表的，别的都以本机客户端为准"""
    if mine is None:
        return whole(public)
    if isinstance(mine, dict) and isinstance(public, dict):
        return {**{k: fill(v, public.get(k)) for k, v in mine.items()}, **{k: whole(v) for k, v in public.items() if k not in mine and isinstance(v, (int, float))}}
    if isinstance(mine, list) and isinstance(public, list) and len(mine) == len(public):
        return [fill(a, b) for a, b in zip(mine, public)]
    return mine


def complete(request, answer):
    """引擎的回答里缺的数补上"""
    if "error" in answer:
        return answer
    op, name = request.get("op"), request.get("name")
    if op == "table" and name in ("character", "skill") and answer.get("data"):
        known = table(name)
        answer["data"] = fill(answer["data"], known.get(request["key"]) if "key" in request else known)
    if op == "operators":
        for o in answer["operators"]:
            for s in o["skills"]:
                levels = table("skill").get(s["id"], {}).get("levels")
                if levels:
                    last = levels[-1]
                    s["duration"] = fill(s["duration"], last["duration"])
                    s["sp"] = fill(s["sp"], [None, last["spData"]["initSp"], last["spData"]["spCost"]])
    return answer


if __name__ == "__main__":
    sys.stdout.reconfigure(encoding="utf-8")
    fetch()
    print("取好了", FOLDER)
