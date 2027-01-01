"""Fetch stage files that are not in the client (past events, old contracts) into levels/, after which the stage id works directly.

  python levels.py a001_06 act12side        an id, or the start of one (fetches a whole event)
  python levels.py obt/rune/level_rune_08-01   old contract maps are not in the stage table, so give the map name

The source is a public data repository. The engine does not use the network; only this script and tables.py do.
Enemy and operator data come from your own client, so for very old events enemy stats may differ from back then.
"""
import sys
import urllib.error
import urllib.request

import mcp_server as M
from arksim import HERE, Stop
from lang import COLON, EN

SOURCE = "https://raw.githubusercontent.com/Kengxxiao/ArknightsGameData/master/zh_CN/gamedata/levels/"
FOLDER = HERE / "levels"


def fetch(level):
    """level: map name, such as Activities/A001/level_a001_06. Returns "fetched" / "already there" / "not found" (in Chinese)"""
    file = FOLDER / (level.lower() + ".json")
    if file.exists():
        return ("already there" if EN else "已经有")
    try:
        with urllib.request.urlopen(SOURCE + level.lower() + ".json", timeout=60) as r:
            data = r.read()
    except urllib.error.HTTPError as e:
        if e.code == 404:
            return ("not found" if EN else "没有")
        raise
    file.parent.mkdir(parents=True, exist_ok=True)
    file.write_bytes(data)
    return ("downloaded" if EN else "取到了")


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    for want in sys.argv[1:]:
        levels = {want: want} if "/" in want else {s["id"]: s["level"] for s in M.all_stages() if s["level"] and s["id"].startswith(want)}
        if not levels:
            print(want, ("no stage id in the stage table starts with this" if EN else "关卡表里没有这个开头的编号"))
        done = {}
        for i, level in levels.items():
            done[level] = done.get(level) or fetch(level)
            print(f"{i}{COLON}{done[level]}", flush=True)
    M.rest()


if __name__ == "__main__":
    try:
        main()
    except (M.Bad, Stop, urllib.error.URLError) as e:
        sys.exit(str(e))
