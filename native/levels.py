"""取客户端里没有的关卡文件（往期活动、旧合约），放进 levels/，之后写关卡编号就能直接打。

  python levels.py a001_06 act12side        写编号，或者编号的开头（一次取一整个活动）
  python levels.py obt/rune/level_rune_08-01   旧合约的图不在关卡表里，写地图名

来源是网上公开的数据仓库。引擎不联网，联网的只有这个脚本和 tables.py。
怪和干员用的是本机客户端里的数据：很老的活动，敌人数值可能和当年不完全一样。
"""
import sys
import urllib.error
import urllib.request

import mcp_server as M
from arksim import HERE, Stop

SOURCE = "https://raw.githubusercontent.com/Kengxxiao/ArknightsGameData/master/zh_CN/gamedata/levels/"
FOLDER = HERE / "levels"


def fetch(level):
    """level：地图名，比如 Activities/A001/level_a001_06。返回 新取的 / 已经有 / 没有"""
    file = FOLDER / (level.lower() + ".json")
    if file.exists():
        return "已经有"
    try:
        with urllib.request.urlopen(SOURCE + level.lower() + ".json", timeout=60) as r:
            data = r.read()
    except urllib.error.HTTPError as e:
        if e.code == 404:
            return "没有"
        raise
    file.parent.mkdir(parents=True, exist_ok=True)
    file.write_bytes(data)
    return "取到了"


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) < 2:
        sys.exit(__doc__)
    for want in sys.argv[1:]:
        levels = {want: want} if "/" in want else {s["id"]: s["level"] for s in M.all_stages() if s["level"] and s["id"].startswith(want)}
        if not levels:
            print(want, "关卡表里没有这个开头的编号")
        done = {}
        for i, level in levels.items():
            done[level] = done.get(level) or fetch(level)
            print(f"{i}：{done[level]}", flush=True)
    M.rest()


if __name__ == "__main__":
    try:
        main()
    except (M.Bad, Stop, urllib.error.URLError) as e:
        sys.exit(str(e))
