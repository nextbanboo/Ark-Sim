"""Interface for AI clients (MCP over stdio, one JSON-RPC message per line). The offline original engine is underneath, so results are the game's results.

Engines start on demand and stop after ten idle minutes. Environment variable ARKSIM_PROCS: the most engines at once (by default it follows CPU and free memory, about 1.5 GB each).
"""
import hashlib
import itertools
import json
import os
import re
import sys
import threading
import time
from pathlib import Path

from arksim import HERE, Pool, Stop
from lang import COLON, COMMA, EN, LIST, SEMI

CACHE = HERE / "cache_info"
DIRS = ("UP", "RIGHT", "DOWN", "LEFT")
ARROW = {"UP": "↑", "RIGHT": "→", "DOWN": "↓", "LEFT": "←"}
KIND = {"deploy": ("deploys" if EN else "部署"), "skill": ("uses skill" if EN else "开技能"), "withdraw": ("withdraws" if EN else "撤退"), "down": ("goes down" if EN else "倒下"), "leave": ("leaves" if EN else "离场"), "leak": ("leaks" if EN else "漏怪"), "spawn": ("appears" if EN else "出场"), "kill": ("kills" if EN else "击倒"), "damage": ("damage" if EN else "伤害"), "heal": ("healing" if EN else "治疗"), "error": ("error" if EN else "出错"), "hold": ("skill on hold" if EN else "技能先留着"), "free": ("skill released" if EN else "技能照常放")}
_pool, _busy, _timer = None, threading.Lock(), None


def pool():
    global _pool
    if _pool is None:
        _pool = Pool(int(os.environ.get("ARKSIM_PROCS", "0")) or None)
    return _pool


def rest():
    """Nobody is using it: stop the engines and give the memory back"""
    global _pool
    with _busy:
        if _pool:
            _pool.close()
            _pool = None


def later():
    global _timer
    if _timer:
        _timer.cancel()
    _timer = threading.Timer(600, rest)
    _timer.daemon = True
    _timer.start()


def cached(name, make):
    """Cache query answers so the engine is not needed next time. prepare.py clears this after a game update."""
    CACHE.mkdir(exist_ok=True)
    p = CACHE / (re.sub(r"[^0-9A-Za-z_#-]", "_", name) + ".json")
    if p.exists():
        return json.loads(p.read_text(encoding="utf-8"))
    data = make()
    p.write_text(json.dumps(data, ensure_ascii=False), encoding="utf-8")
    return data


class Bad(Exception):
    """The user wrote something wrong; tell them what"""


def ask(request):
    r = pool().ask(request)
    if "error" in r:
        raise Bad(r["error"].strip())
    return r


def all_operators():
    """In English the game's own Latin-script code name is shown; the Chinese name keeps working everywhere"""
    ops = cached("operators2", lambda: [o for o in ask({"op": "operators"})["operators"] if o["obtainable"]])
    for o in ops:
        o["cn"], en = o["name"], (o.get("en") or "").strip()
        if EN and en:
            o["name"] = en
    return ops


def all_enemies():
    return cached("enemies", lambda: {e["id"]: e for e in ask({"op": "enemies"})["enemies"]})


def all_stages():
    return cached("stages", lambda: ask({"op": "stages"})["stages"])


def all_contracts():
    return cached("contracts", lambda: ask({"op": "contracts"})["contracts"])


def find_stage(text):
    text = str(text)
    if text.endswith(".json"):  # Your own stage file
        p = Path(text).resolve()
        if not p.exists():
            raise Bad((f"No such file: {p}" if EN else f"没有文件 {p}"))
        return {"id": str(p), "code": ("stage file" if EN else "关卡文件"), "name": p.stem, "difficulty": "NORMAL"}
    if "/" in text:  # A map file given directly
        return {"id": text, "code": ("map file" if EN else "地图文件"), "name": text}
    s = [x for x in all_stages() if x["id"] == text] or [x for x in all_stages() if x["code"].upper() == text.upper() and x["difficulty"] == "NORMAL"] or [c for c in all_contracts() if text.lstrip("#") in (c["id"], c["name"].lstrip("#"))]
    if not s:
        raise Bad((f"No stage {text}. Search with the stages tool" if EN else f"没有关卡 {text}。用 stages 查"))
    return s[0]


def find_operator(text):
    ops = all_operators()
    low = text.lower()
    o = [x for x in ops if low in (x["id"], x["cn"], (x.get("en") or "").strip().lower())] or [x for x in ops if low in x["cn"] or low in (x.get("en") or "").lower()]
    if len(o) != 1:
        raise Bad((f"No operator {text}" if EN else f"没有干员 {text}") if not o else (f"{text} matches several: " if EN else f"{text} 对应多个：") + LIST.join(x["name"] for x in o))
    return o[0]


def clean(text):
    return re.sub(r"<([@$/][^>]*|/?color[^>]*|/?i)>", "", text or "").replace("\\n", "\n").strip().replace("\n", " / ")  # Keep angle brackets that contain a name


# ---------- squad and actions ----------
def member(u):
    """A squad entry can be just a name. Anything left out is maxed: highest elite phase, max level, full potential, full trust, mastery 3, no module."""
    u = {"name": u} if isinstance(u, str) else dict(u)
    o = find_operator(str(u.pop("name", u.get("id"))))
    top = max(i for i, l in enumerate(o["levels"]) if l)
    e = int(u.get("evolve", top))
    skill = int(u.get("skill", u.get("skill_index", -1) + 1 if "skill_index" in u else len([s for i, s in enumerate(o["skills"]) if s["id"] and i <= e])))
    r = {"id": o["id"], "evolve": e, "level": int(u.get("level", o["levels"][e])), "potential": int(u.get("potential", 5)), "favor_phase": int(u.get("favor_phase", 100)), "skill_index": skill - 1}
    if r["evolve"] > top or not 1 <= r["level"] <= o["levels"][e] or skill > len(o["skills"]):
        raise Bad((f"The build of {o['name']} is wrong: {u}. Level caps per elite phase {o['levels']}, {len(o['skills'])} skills" if EN else f"{o['name']} 的练度写错了：{u}，精英化上限 {o['levels']}，技能 {len(o['skills'])} 个"))
    if skill > 0:
        r["skill_level"] = int(u.get("skill_level", 10 if e == 2 else 7 if e == 1 else 4))
    for k in ("module", "module_level"):
        if k in u:
            r[k] = u[k]
    return r


def action(a, names):
    a = dict(a)
    u = a.get("unit", "")
    a["unit"] = names.get(u, u)
    if a["op"] == "deploy":
        if "pos" in a:
            a["row"], a["col"] = a.pop("pos")
        a["direction"] = str(a["direction"]).upper()
        if a["direction"] not in DIRS:
            raise Bad((f"direction must be one of {DIRS}" if EN else f"朝向只能是 {DIRS}"))
    elif a["op"] not in ("skill", "withdraw", "hold", "free"):
        raise Bad((f"Unknown action {a['op']}. Only deploy, skill, withdraw, hold and free exist" if EN else f"不认识的操作 {a['op']}，只有 deploy、skill、withdraw、hold、free"))
    if not a["unit"].startswith(("char_", "token_", "trap_")):
        raise Bad((f"{u} is not in the squad" if EN else f"{u} 不在编队里"))
    return a


def script(p):
    squad = [member(u) for u in p.get("squad", [])]
    names = {}
    for u in squad:
        o = next(x for x in all_operators() if x["id"] == u["id"])
        names[o["name"]] = names[o["cn"]] = names[u["id"]] = u["id"]
    j = {"stage": find_stage(p["stage"])["id"], "squad": squad, "seed": int(p.get("seed", 1)), "actions": [action(a, names) for a in p.get("actions", [])]}
    for k in ("stop", "inspect", "runes"):
        if k in p:
            j[k] = p[k]
    return j


def name_of(i):
    if i.startswith("enemy_"):
        return all_enemies().get(i, {}).get("name") or i
    return next((o["name"] for o in all_operators() if o["id"] == i), i)


# ---------- tools ----------
def t_stages(match="", limit=60):
    rows = [f"{s['code']}  {s['id']}  {s['name']}" + ("" if s["difficulty"] == "NORMAL" else f" ({s['difficulty']})") for s in all_stages() if match in s["id"] or match in s["code"] or match in (s["name"] or "")]
    rows += [(f"past contract {c['season_code']}  {c['id']}  {c['name']}" if EN else f"往期合约{c['season_code']}  {c['id']}  {c['name']}") for c in all_contracts() if match in c["id"] or match in c["name"] or match.lower() in "past contingency contract" or match in "往期危机合约"]
    return "\n".join(rows[:limit]) + ((f"\n… {len(rows)} in total, search with a narrower term" if EN else f"\n……共 {len(rows)} 个，换个更细的词再查") if len(rows) > limit else "") or ("No matching stage" if EN else "没有匹配的关卡")


def scout(stage_id, runes):
    """Run one empty battle to see when each enemy appears and which way it goes"""
    def make():
        level = ask({"op": "level", "stage": stage_id})
        run = ask({"stage": stage_id, "seed": 1, "squad": [], "runes": runes, "actions": [{"op": "set_life", "value": 9999}], "paths": True, "stop": {"tick": 40000}})
        return {"stage": level["stage"], "level": {k: level["level"][k] for k in ("mapData", "options")}, "run": {k: run[k] for k in ("enemies", "panels", "ticks", "life_max", "result", "runes", "score") if k in run}}
    tail = hashlib.md5(json.dumps(runes, sort_keys=True).encode()).hexdigest()[:10] if runes else ""
    if stage_id.endswith(".json"):
        tail += f"_{Path(stage_id).stat().st_mtime_ns}"
    return cached(f"stage_{stage_id}{tail and '_' + tail}", make)


def t_stage(stage, runes=()):
    s = find_stage(stage)
    d = scout(s["id"], list(runes))
    m, tiles, opt = d["level"]["mapData"]["map"], d["level"]["mapData"]["tiles"], d["level"]["options"]
    out = [(f"{s['code']} {s['name']} ({s['id']}): starting DP {opt['initialCost']}, 1 DP every {opt['costIncreaseTime']:g} s, max {opt['maxCost']}, {opt['characterLimit']} deployment slots, {opt['maxLifePoint']} life" if EN else f"{s['code']} {s['name']}（{s['id']}） 初始费用 {opt['initialCost']}，每 {opt['costIncreaseTime']:g} 秒回 1 费，上限 {opt['maxCost']}，可部署 {opt['characterLimit']} 人，生命 {opt['maxLifePoint']}")]
    sign = {("LOWLAND", "MELEE"): "g", ("HIGHLAND", "RANGED"): "H", ("LOWLAND", "ALL"): "a", ("HIGHLAND", "ALL"): "a"}
    special, h = {}, len(m)
    rows = []
    for i, line in enumerate(m):
        row = []
        for c, k in enumerate(line):
            t = tiles[k]
            key = t["tileKey"]
            ch = "S" if "start" in key else "E" if "end" in key else sign.get((t["heightType"], t["buildableType"]))
            if ch is None:
                ch = "." if t["passableMask"] == "ALL" else "#"
            if ch in "gHa." and key not in ("tile_road", "tile_wall", "tile_floor", "tile_forbidden", "tile_empty"):
                special.setdefault(key, []).append((h - 1 - i, c))
            row.append(ch)
        rows.append((f"row {h - 1 - i:<2} " if EN else f"行{h - 1 - i:<2} ") + " ".join(row))
    out += [("Map: g ground, melee can deploy; H high ground, ranged can deploy; a both; . walkable, no deployment; # neither; S spawn; E exit" if EN else "地图：g 地面可放近战，H 高台可放远程，a 都可放，. 能走不能放，# 不能走不能放，S 出怪点，E 终点"), ("col    " if EN else "列   ") + " ".join(str(c % 10) for c in range(len(m[0]))), *rows]
    out += [(f"Special tile {k}: {v}" if EN else f"特殊格 {k}：{v}") for k, v in special.items()]
    if "season_code" in s:
        on = d["run"]["runes"]
        out.append((f"Contracts (score {d['run']['score']}; ● is used for the numbers below; only one per group; a mandatory group you leave out uses its first one):" if EN else f"词条（合约分数 {d['run']['score']}；● 是下面数值用的；同一组只能选一条，必选的组不写就用第一条）："))
        for r in sorted(s["runes"], key=lambda r: r["sort"]):
            out.append((f"  {'●' if r['id'] in on else '○'} {r['id']} {r['score']} points{', mandatory' if r['must'] else ''}{', group ' + r['group'] if r['group'] else ''}: {fill(r['text'], [b for x in reversed(r['runes']) for b in x['blackboard'] or []])}" if EN else f"  {'●' if r['id'] in on else '○'} {r['id']} {r['score']} 分{'，必选' if r['must'] else ''}{'，组 ' + r['group'] if r['group'] else ''}：{fill(r['text'], [b for x in reversed(r['runes']) for b in x['blackboard'] or []])}"))
    enemies = all_enemies()
    out.append(("Enemies (actual stats in this stage):" if EN else "敌人（数值是这一关里的实际值）："))
    for i, p in d["run"]["panels"].items():
        if not i.startswith("enemy_"):
            continue
        e = enemies.get(i, {})
        text = SEMI.join(clean(a["text"]) for a in e.get("abilities") or [])
        out.append((f"  {e.get('name', i)} {i} {e.get('level', '')}: HP {p.get('hp', 0):g} ATK {p.get('atk', 0):g} DEF {p.get('def', 0):g} RES {p.get('res', 0):g} attack interval {p.get('interval', 0):g} speed {p.get('speed', 0):g} weight {p.get('weight', 0):g}" if EN else f"  {e.get('name', i)} {i} {e.get('level', '')}：生命 {p.get('hp', 0):g} 攻 {p.get('atk', 0):g} 防 {p.get('def', 0):g} 法抗 {p.get('res', 0):g} 攻击间隔 {p.get('interval', 0):g} 移速 {p.get('speed', 0):g} 重量 {p.get('weight', 0):g}") + (f" | {text}" if text else ""))
    # Merge identical paths into one route
    paths = {}
    for e in d["run"]["enemies"]:
        way = []
        for t, r, c in e.get("path") or []:
            if not way or way[-1] != (r, c):
                way.append((r, c))
        paths.setdefault(tuple(way), []).append(e)
    out.append(("Routes and waves (30 ticks = 1 second; spawn tick → tick it reaches the exit if nobody blocks):" if EN else "路线和出怪（30 帧 = 1 秒；没人挡时第几帧出来 → 第几帧走进终点）："))
    for n, (way, es) in enumerate(sorted(paths.items(), key=lambda x: x[1][0]["from"])):
        out.append((f"  Route {chr(65 + n % 26)}{n // 26 or ''}: " if EN else f"  路线{chr(65 + n % 26)}{n // 26 or ''}：") + "→".join(f"({r},{c})" for r, c in way))
        out.append("    " + COMMA.join(f"{name_of(e['id'])} {e['from']}→{e['to']}" for e in es))
    out.append((f"{len(d['run']['enemies'])} enemies; an empty battle ends at tick {d['run']['ticks']}" if EN else f"共 {len(d['run']['enemies'])} 只，空场打到第 {d['run']['ticks']} 帧结束"))
    return "\n".join(out)


def t_operators(match="", profession="", limit=60):
    rows = [o for o in all_operators() if (match.lower() in o["name"].lower() or match in o["cn"] or match in o["id"] or match in o["sub"]) and (not profession or profession.upper() in o["profession"])]
    rows.sort(key=lambda o: (o["rarity"], o["name"]), reverse=True)
    lines = [(f"{o['name']} {o['id']} {int(o['rarity'][-1])}★ {o['profession']}/{o['sub']} {'ground' if o['position'] == 'MELEE' else 'high ground'} skills: " if EN else f"{o['name']} {o['id']} {int(o['rarity'][-1])}星 {o['profession']}/{o['sub']} {'地面' if o['position'] == 'MELEE' else '高台'} 技能：") + LIST.join(f"{i + 1}.{s.get('name')}" for i, s in enumerate(o["skills"])) for o in rows[:limit]]
    return "\n".join(lines) + ((f"\n… {len(rows)} in total, narrow the search" if EN else f"\n……共 {len(rows)} 名，加条件再查") if len(rows) > limit else "") or ("No matching operator" if EN else "没有匹配的干员")


def fill(text, board):
    """Replace {key:0%} in descriptions with numbers"""
    b = {x["key"].lower(): x.get("value", 0) for x in board or []}

    def one(m):
        neg, k, f = m.group(1), m.group(2).lower(), m.group(3) or ""
        if k not in b:
            return m.group(0)
        v = -b[k] if neg else b[k]
        return f"{v * 100:g}%" if "%" in f else f"{v:g}"
    return clean(re.sub(r"\{(-?)([^:}]+)(?::([^}]*))?\}", one, text or ""))


def t_operator(name, evolve=None, level=None, skill_level=None):
    o = find_operator(name)
    u = member({k: v for k, v in dict(name=o["id"], evolve=evolve, level=level, skill_level=skill_level).items() if v is not None})
    c = cached("char_" + o["id"], lambda: ask({"op": "table", "name": "character", "key": o["id"]})["data"])
    pos = (2, 4) if o["position"] != "MELEE" else (3, 3)
    r = ask({"stage": "main_00-01", "seed": 1, "squad": [u], "detail": "full", "stop": {"tick": 5}, "actions": [{"op": "set_cost", "value": 99}, {"op": "deploy", "unit": o["id"], "row": pos[0], "col": pos[1], "direction": "RIGHT"}]})
    p = r["panels"].get(o["id"], {})
    out = [(f"{o['name']} {o['id']} {int(o['rarity'][-1])}★ {o['profession']}/{o['sub']} {'ground' if o['position'] == 'MELEE' else 'high ground'}  E{u['evolve']} level {u['level']}" if EN else f"{o['name']} {o['id']} {int(o['rarity'][-1])}星 {o['profession']}/{o['sub']} {'地面' if o['position'] == 'MELEE' else '高台'}  精{u['evolve']} {u['level']}级"),
           (f"HP {p.get('hp', 0):g} ATK {p.get('atk', 0):g} DEF {p.get('def', 0):g} RES {p.get('res', 0):g} cost {p.get('cost', 0):g} block {p.get('block', 0):g} attack interval {p.get('interval', 0):g} ASPD {p.get('aspd', 100):g} redeploy {p.get('redeploy', 0):g} (actual stats once deployed)" if EN else f"生命 {p.get('hp', 0):g} 攻击 {p.get('atk', 0):g} 防御 {p.get('def', 0):g} 法抗 {p.get('res', 0):g} 费用 {p.get('cost', 0):g} 阻挡 {p.get('block', 0):g} 攻击间隔 {p.get('interval', 0):g} 攻速 {p.get('aspd', 100):g} 再部署 {p.get('redeploy', 0):g}（部署后的实际面板）"),
           ("Trait: " if EN else "特性：") + clean(c.get("description"))]
    ph = c["phases"][u["evolve"]]
    if ph.get("rangeId"):
        out.append(("Attack range (facing right, @ is the operator):\n" if EN else "攻击范围（朝右，@ 是自己）：\n") + grid(ph["rangeId"]))
    for t in c.get("talents") or []:
        best = [x for x in t.get("candidates") or [] if int(str(x["unlockCondition"]["phase"])[-1]) <= u["evolve"]]
        if best and best[-1].get("name"):
            out.append((f"Talent {best[-1]['name']}: " if EN else f"天赋 {best[-1]['name']}：") + fill(best[-1].get("description"), best[-1].get("blackboard")))
    for i, s in enumerate(o["skills"]):
        if not s["id"]:
            continue
        d = cached("skill_" + s["id"], lambda s=s: ask({"op": "table", "name": "skill", "key": s["id"]})["data"])
        l = d["levels"][min(len(d["levels"]), u.get("skill_level", 7)) - 1]
        sp = l.get("spData") or {}
        board = (l.get("blackboard") or []) + [{"key": "duration", "value": l.get("duration", 0)}]
        out.append((f"Skill {i + 1} {l.get('name')} ({ {'MANUAL': 'manual', 'AUTO': 'auto', 'PASSIVE': 'passive'}.get(l.get('skillType'), l.get('skillType')) }, { {'INCREASE_WITH_TIME': 'SP over time', 'INCREASE_WHEN_ATTACK': 'SP per attack', 'INCREASE_WHEN_TAKEN_DAMAGE': 'SP when hit'}.get(sp.get('spType'), sp.get('spType')) }, SP {sp.get('initSp', 0):g}/{sp.get('spCost', 0):g}, lasts {l.get('duration', 0):g} s" if EN else f"技能{i + 1} {l.get('name')}（{ {'MANUAL': '手动', 'AUTO': '自动', 'PASSIVE': '被动'}.get(l.get('skillType'), l.get('skillType')) }，{ {'INCREASE_WITH_TIME': '自动回技力', 'INCREASE_WHEN_ATTACK': '攻击回技力', 'INCREASE_WHEN_TAKEN_DAMAGE': '受击回技力'}.get(sp.get('spType'), sp.get('spType')) }，技力 {sp.get('initSp', 0):g}/{sp.get('spCost', 0):g}，持续 {l.get('duration', 0):g} 秒") + ((f", range {l['rangeId']}" if EN else f"，范围 {l['rangeId']}") if l.get("rangeId") else "") + ("): " if EN else "）：") + fill(l.get("description"), board))
    return "\n".join(out)


def grid(range_id):
    r = cached("range_" + range_id, lambda: ask({"op": "table", "name": "range", "key": range_id})["data"])
    cells = {(g["row"], g["col"]) for g in r["grids"]}
    rows, cols = [a for a, _ in cells] + [0], [b for _, b in cells] + [0]
    return "\n".join("  " + " ".join("@" if (a, b) == (0, 0) else "■" if (a, b) in cells else "·" for b in range(min(cols), max(cols) + 1)) for a in range(max(rows), min(rows) - 1, -1))


RUNS = {}


def keep(job, result):
    i = f"r{len(RUNS) + 1}"
    RUNS[i] = {"job": job, "result": result}
    return i


def summary(r):
    out = [((f"contract score {r['score']}, " if EN else f"合约 {r['score']} 分 ") if "score" in r else "") + (f"{ {'WIN': 'cleared', 'LOSE': 'lost', 'LEAK': 'leaked, stopped early', 'TICK': 'time is up, stopped early', 'ERROR': 'error'}.get(r['result'], r['result']) }: life {r['life']}/{r['life_max']}, leaks {r['leaks']}, kills {r['kills']}/{r['spawned']}, ended at tick {r['ticks']} ({r['ticks'] / 30:.1f} s)" if EN else f"{ {'WIN': '通关', 'LOSE': '失败', 'LEAK': '漏怪，提前停', 'TICK': '到时间，提前停', 'ERROR': '出错'}.get(r['result'], r['result']) }：剩余生命 {r['life']}/{r['life_max']}，漏 {r['leaks']}，击倒 {r['kills']}/{r['spawned']}，第 {r['ticks']} 帧（{r['ticks'] / 30:.1f} 秒）结束")]
    for u in r["units"]:
        out.append((f"  {name_of(u['id'])}@({u['at'][0]},{u['at'][1]}): damage {u['damage']:g} healing {u['heal']:g} taken {u['taken']:g} kills {u['kills']} skill uses {u['skills']}, deployed at tick {u['from']}" if EN else f"  {name_of(u['id'])}@({u['at'][0]},{u['at'][1]})：伤害 {u['damage']:g} 治疗 {u['heal']:g} 承伤 {u['taken']:g} 击倒 {u['kills']} 技能 {u['skills']} 次，{u['from']} 帧上场") + ("" if u["end"] == "ALIVE" else (f", {'went down' if 'HP_ZERO' in u['end'] else 'left'} at tick {u['to']}" if EN else f"，{u['to']} 帧{'倒下' if 'HP_ZERO' in u['end'] else '离场'}")))
    return out


def line(e):
    k, rest = e[1], e[2:]
    if k == "deploy":
        return (f"{e[0]} deploy {name_of(rest[0])} ({rest[1][0]},{rest[1][1]}) {ARROW[rest[2]]}" if EN else f"{e[0]} 部署 {name_of(rest[0])} ({rest[1][0]},{rest[1][1]}) {ARROW[rest[2]]}")
    if k == "damage" or k == "heal":
        return (f"{e[0]} {name_of(rest[0]) if rest[0] else 'environment'} → {name_of(rest[2])}#{rest[3]} {KIND[k]} {rest[4]:.0f}" if EN else f"{e[0]} {name_of(rest[0]) if rest[0] else '环境'} → {name_of(rest[2])}#{rest[3]} {KIND[k]} {rest[4]:.0f}")
    if k == "kill":
        return (f"{e[0]} {name_of(rest[2]) if rest[2] else '?'} kills {name_of(rest[0])}#{rest[1]}" if EN else f"{e[0]} {name_of(rest[2]) if rest[2] else '？'} 击倒 {name_of(rest[0])}#{rest[1]}")
    if k == "spawn":
        return (f"{e[0]} {name_of(rest[0])}#{rest[1]} appears {tuple(rest[2])}" if EN else f"{e[0]} {name_of(rest[0])}#{rest[1]} 出场 {tuple(rest[2])}")
    return f"{e[0]} {name_of(str(rest[0]))} {KIND.get(k, k)}"


def t_run(**p):
    job = script(p)
    r = pool().run([job])[0]
    if "error" in r:
        raise Bad(r["error"].strip())
    i = keep(job, r)
    out = [f"[{i}] " + summary(r)[0], *summary(r)[1:]]
    main = [line(e) for e in r["events"] if e[1] in ("deploy", "skill", "withdraw", "hold", "free", "down", "leave", "leak", "error")]
    out.append(("Timeline (ticks): " if EN else "过程（帧）：") + SEMI.join(main[:60]) + ((f"… {len(main)} in total, see them with inspect" if EN else f"……共 {len(main)} 条，用 inspect 看") if len(main) > 60 else ""))
    if r.get("not_done"):
        out.append(("Steps not done: " if EN else "没做成的步骤：") + SEMI.join(json.dumps(job["actions"][k], ensure_ascii=False) for k in r["not_done"]) + (". Check whether DP ran short, the tile was wrong, the deployment slots were full, or an earlier step was stuck" if EN else "。看看是不是费用不够、格子不对、部署位满了，或者前一步卡住了"))
    for s in r.get("inspect", []):
        out.append((f"Tick {s['tick']}: DP {s['cost']}, life {s['life']}, " if EN else f"第 {s['tick']} 帧：费用 {s['cost']}，生命 {s['life']}，") + SEMI.join((f"{name_of(u['id'])}({u['at'][0]},{u['at'][1]}) HP {u['hp']:.0f}" if EN else f"{name_of(u['id'])}({u['at'][0]},{u['at'][1]}) 血 {u['hp']:.0f}") for u in s["units"]))
    if r.get("engine_errors"):
        out.append(("Note: the engine reported errors, this result may be wrong: " if EN else "注意：引擎里有报错，这一局可能不准：") + r["engine_errors"][0][:200])
    return "\n".join(out)


def t_inspect(run_id, unit="", kinds=None, since=0, until=10**9, limit=80):
    if run_id not in RUNS:
        raise Bad((f"No such run: {run_id}" if EN else f"没有这一局 {run_id}"))
    run = RUNS[run_id]
    if "full" not in run:
        run["full"] = pool().run([dict(run["job"], detail="full")])[0]
    want = find_operator(unit)["id"] if unit and not unit.startswith("enemy_") and "#" not in unit else unit
    rows = []
    for e in run["full"]["events"]:
        if not since <= e[0] <= until or (kinds and e[1] not in kinds):
            continue
        if want and want.split("#")[-1] not in [str(x) for x in e[2:]] and want not in e[2:]:
            continue
        rows.append(line(e))
    return "\n".join(rows[:limit]) + ((f"\n… {len(rows)} in total" if EN else f"\n……共 {len(rows)} 条") if len(rows) > limit else "") or ("No matching records" if EN else "没有符合条件的记录")


def subst(x, values):
    if isinstance(x, str) and x.startswith("$"):
        if x[1:] not in values:
            raise Bad((f"Variable {x} has no values" if EN else f"变量 {x} 没有给取值"))
        return values[x[1:]]
    if isinstance(x, list):
        return [subst(v, values) for v in x]
    if isinstance(x, dict):
        return {k: subst(v, values) for k, v in x.items()}
    return x


def t_sweep(vary, top=10, limit=20000, **p):
    vary = {k.lstrip("$"): v for k, v in vary.items()}
    keys = list(vary)
    lists = [list(range(v["from"], v["to"] + 1, v.get("step", 1))) if isinstance(v, dict) else v for v in vary.values()]
    total = 1
    for v in lists:
        total *= len(v)
    if total > limit:
        raise Bad((f"{total} combinations, over the limit of {limit}. Use fewer values or split the sweep" if EN else f"一共 {total} 种，超过上限 {limit}。减少取值，或者分几次试"))
    p.setdefault("stop", {"leak": 1})
    combos = [dict(zip(keys, c)) for c in itertools.product(*lists)]
    jobs = [script(subst(p, c)) for c in combos]
    t = time.time()
    results = pool().run(jobs)
    t = time.time() - t
    # First whether it leaks, then how far it got, then whether any step was not done, then which finishes first
    score = lambda r: (1, 0, 0, 0) if "error" in r else (0 if r["result"] == "WIN" else 1, r["leaks"], -r["ticks"] if r["result"] != "WIN" else len(r.get("not_done", [])), r["ticks"])
    ranked = sorted(range(total), key=lambda i: score(results[i]))
    wins = sum(r.get("result") == "WIN" and not r["leaks"] for r in results)
    out = [(f"{total} combinations, {t:.1f} s; {wins} clear without leaks" if EN else f"{total} 种，{t:.1f} 秒；不漏怪通关 {wins} 种")]
    for i in ranked[:top]:
        r = results[i]
        if "error" in r:
            out.append((f"  {combos[i]}: error {r['error'][:120]}" if EN else f"  {combos[i]}：出错 {r['error'][:120]}"))
            continue
        out.append(f"  [{keep(jobs[i], r)}] {json.dumps(combos[i], ensure_ascii=False)}{COLON}{summary(r)[0]}" + ((" (some steps were not done)" if EN else "（有步骤没做成）") if r.get("not_done") else ""))
    return "\n".join(out)


def t_solve(stage, roster=None, max_ops=2, runes=(), seconds=120):
    from solve import Solver
    said = []
    s = Solver(stage, roster, runes, said.append, seconds)
    found = s.solve(max_ops)
    for f in found:
        said.append(f"[{keep(f['job'], f['result'])}] " + s.tell(f))
    if not found and s.closest:
        job = s.job(s.closest, real=True)
        del job["stop"]["leak"]
        said.append((f"Nothing without leaks. [{keep(job, pool().run([job])[0])}] closest: {s.names(s.closest)}, leaks {len(s.closest['leak'])}. Get it with script and fine-tune positions and timing" if EN else f"没找到不漏的。[{keep(job, pool().run([job])[0])}] 最接近：{s.names(s.closest)}，漏 {len(s.closest['leak'])} 只。用 script 取出来，细调站位和时机"))
    return "\n".join(said)


def t_fetch(stage):
    from levels import fetch
    levels = {stage: stage} if "/" in stage else {s["id"]: s["level"] for s in all_stages() if s["level"] and s["id"].startswith(stage)}
    if not levels:
        raise Bad((f"No stage id in the stage table starts with {stage}" if EN else f"关卡表里没有 {stage} 开头的编号"))
    done = {}
    for level in levels.values():
        try:
            done[level] = done.get(level) or fetch(level)
        except OSError as e:
            raise Bad((f"Download failed: {e}" if EN else f"取不到：{e}"))
    return "\n".join(f"{i}{COLON}{done[level]}" for i, level in levels.items())


def t_script(run_id):
    if run_id not in RUNS:
        raise Bad((f"No such run: {run_id}" if EN else f"没有这一局 {run_id}"))
    return json.dumps(RUNS[run_id]["job"], ensure_ascii=False)


# ---------- descriptions ----------
STR, INT, ARR, OBJ = {"type": "string"}, {"type": "integer"}, {"type": "array"}, {"type": "object"}
SQUAD = dict(ARR, description=('The squad. An entry can be just a name, "Exusiai" (maxed: top level, mastery 3, full potential and trust, no module), or {"name":"Exusiai","skill":3,"evolve":2,"level":90,"skill_level":10,"module":"uniequip_002_angel","module_level":3}. skill is the number of the skill; the last one is used if left out' if EN else '编队。可以只写名字 "能天使"（按拉满算：满级、专三、潜能信赖满、不带模组），或 {"name":"能天使","skill":3,"evolve":2,"level":90,"skill_level":10,"module":"uniequip_002_angel","module_level":3}。skill 是第几个技能，不写用最后一个'))
ACTIONS = dict(ARR, description=('Actions, done in order: a step waits until the one before it is done, and keeps waiting while DP is short or the skill is not ready. {"op":"deploy","unit":"Exusiai","pos":[row,col],"direction":"LEFT","at":{…}}, {"op":"skill","unit":…}, {"op":"withdraw","unit":…}. at holds conditions that must all be met: tick = from this tick on, after = this many ticks after the previous step, cost = DP reached, kills = enemies killed, spawned = enemies spawned, leaks = enemies leaked, gain = DP gained since the previous step. Left out means as soon as possible. On a skill, "auto":true takes it out of the queue and uses it whenever it is ready; adding "busy":true uses it only while the operator is attacking (or healing). After {"op":"hold","unit":…} the auto skill is kept; {"op":"free","unit":…} releases it again (manual skills only)' if EN else '操作，按顺序做：前一步做成了才轮到下一步，费用不够、技能没好会一直等。'
               '{"op":"deploy","unit":"能天使","pos":[行,列],"direction":"LEFT","at":{…}}、{"op":"skill","unit":…}、{"op":"withdraw","unit":…}。'
               'at 是条件，全部满足才做：tick 第几帧以后、after 上一步做完再过几帧、cost 费用到多少、kills 击倒几只、spawned 出了几只、leaks 漏了几只、gain 从上一步做完起费用又涨了多少。不写就是尽快。'
               '技能加 "auto":true 表示不排队，每次好了就放；再加 "busy":true 表示这名干员正在打人（或奶人）时才放。{"op":"hold","unit":…} 之后他的 auto 技能先留着，{"op":"free","unit":…} 之后照常放（只对手动技能有用）'))
RUNES = dict(ARR, description=('Contingency Contract ids (listed by stage), or your own modifiers {"key":"enemy_attribute_mul","blackboard":[{"key":"max_hp","value":2}]}' if EN else '危机合约的词条编号（stage 里能看到），或者自己写的词条 {"key":"enemy_attribute_mul","blackboard":[{"key":"max_hp","value":2}]}'))
STOP = dict(OBJ, description=('Stop early: {"leak":1} after one leak, {"tick":3000} at that tick' if EN else '提前停：{"leak":1} 漏 1 只就停，{"tick":3000} 到第几帧停'))
TOOLS = {
    "stages": (t_stages, ("Find stages by id, code or name. Past Contingency Contract stages are included (search for \"contract\")" if EN else "按编号或名字查关卡，往期危机合约也在里面（搜“合约”）"), dict(match=STR, limit=INT), []),
    "stage": (t_stage, ("One stage: map, enemy stats and abilities, routes, and when each enemy spawns and reaches the exit; contract stages also list all contracts" if EN else "看一关：地图、敌人数值和能力、路线、每只怪几时出来几时到终点；合约关还有全部词条"), dict(stage=dict(STR, description=("0-8, main_00-08, the name of a past contract stage, a map name such as obt/rune/level_rune_08-01, or your own stage file ….json" if EN else "0-8、main_00-08、往期合约的名字，地图名 obt/rune/level_rune_08-01，或者自己的关卡文件 ….json")), runes=RUNES), ["stage"]),
    "fetch": (t_fetch, ("Download a map the client does not have (past events, old contracts) from a public data repository; afterwards it can be viewed and played. Enemies use the data in your local client, so very old events may differ a little from what they were" if EN else "客户端里没有的图（往期活动、旧合约），从网上公开的数据仓库取下来，之后就能看能打。敌人用的是本机客户端里的数据，很老的活动数值可能和当年不完全一样"), dict(stage=dict(STR, description=("Stage id or the start of one, such as act12side; for old contracts the map name obt/rune/level_rune_08-01" if EN else "关卡编号或它的开头，比如 act12side；旧合约写地图名 obt/rune/level_rune_08-01"))), ["stage"]),
    "operators": (t_operators, ("Find operators by name, branch or class" if EN else "按名字、分支、职业查干员"), dict(match=STR, profession=dict(STR, description="WARRIOR SNIPER TANK MEDIC SUPPORT CASTER SPECIAL PIONEER"), limit=INT), []),
    "operator": (t_operator, ("One operator: actual stats, attack range, talents and skill descriptions" if EN else "看一名干员：实际面板、攻击范围、天赋、各技能说明"), dict(name=STR, evolve=INT, level=INT, skill_level=INT), ["name"]),
    "run": (t_run, ("Play one battle. The result is the game's own result" if EN else "打一局。结果就是游戏的结果"), dict(stage=STR, squad=SQUAD, actions=ACTIONS, seed=dict(INT, description=("random seed, 1 by default" if EN else "随机种子，默认 1")), stop=STOP, runes=RUNES, inspect=dict(ARR, description=("ticks at which to report the field" if EN else "想看哪几帧的场面"))), ["stage", "squad", "actions"]),
    "sweep": (t_sweep, ("Try many variants at once. Write \"$name\" in actions and give its values in vary; every combination is played and the results are ranked. Shared openings are played only once, so it is faster to put the changes in later steps" if EN else "一次试很多种。actions 里写 \"$名字\"，vary 里给取值，所有组合都打，按结果排好。开头相同的部分只打一次，所以把变化放在后面的步骤里更快"),
              dict(stage=STR, squad=SQUAD, actions=ACTIONS, vary=dict(OBJ, description='{"p":[[3,4],[3,5]],"d":["LEFT","UP"],"t":{"from":0,"to":300,"step":30}}'), seed=INT, runes=RUNES, stop=STOP, top=INT), ["stage", "squad", "actions", "vary"]),
    "solve": (t_solve, ("Find low-operator clears automatically: first one operator at a time, then two or three that complement each other, finally a recheck with 10 random seeds. Operators are deployed as soon as DP allows and skills are used when ready and hitting something, so finding nothing does not mean it is impossible; fine-tune the closest result" if EN else "自动找少人方案：先一个人一个人试，再找能互补的两三个人，最后换 10 个随机种子复查。部署是费用够就放，技能是打到人了、技力好了就放，所以没找到不等于做不到，可以拿最接近的那组细调"),
              dict(stage=STR, roster=dict(SQUAD, description=("Operators to choose from, written like a squad, a few up to dozens; if left out, a built-in list of common 6-stars is used" if EN else "可用的干员，写法和编队一样，几个到几十个；不写用自带的一份常见六星")), max_ops=dict(INT, description=("most operators to use, 2 by default" if EN else "最多几个人，默认 2")), runes=RUNES, seconds=dict(INT, description=("time limit in seconds, 120 by default" if EN else "最多花多少秒，默认 120"))), ["stage"]),
    "inspect": (t_inspect, ("Details of one run: every hit, heal and kill" if EN else "看某一局的细节：每次伤害、治疗、击倒"), dict(run_id=STR, unit=dict(STR, description=("operator name, or an enemy's #number" if EN else "干员名字，或敌人的 #编号")), kinds=dict(ARR, description="deploy skill withdraw down leak spawn kill damage heal"), since=INT, until=INT, limit=INT), ["run_id"]),
    "script": (t_script, ("The full plan of one run; save it to a file to replay it from the command line" if EN else "取出某一局的完整方案，可以存成文件用命令行再跑"), dict(run_id=STR), ["run_id"]),
}
GUIDE = ("Offline Arknights simulator running the game's own battle code. All operators, enemies and stages work. Coordinates are (row,col): rows count from the bottom up, columns from left to right, both from 0. 1 second = 30 ticks. Look at the map and waves with stage, at operators with operator, then try with run, and search positions and timing in bulk with sweep." if EN else "明日方舟离线模拟器，底下跑的是游戏自己的战斗代码，全部干员、敌人、关卡都能用。坐标是 (行,列)，行从下往上数，列从左往右数，都从 0 开始。1 秒 = 30 帧。先用 stage 看地图和出怪，用 operator 看干员，再用 run 试，用 sweep 批量找位置和时机。")


def handle(m):
    method = m.get("method")
    if method == "initialize":
        return {"protocolVersion": m["params"].get("protocolVersion", "2024-11-05"), "capabilities": {"tools": {}}, "serverInfo": {"name": "arksim", "version": "2.0"}, "instructions": GUIDE}
    if method == "tools/list":
        return {"tools": [{"name": n, "description": d, "inputSchema": {"type": "object", "properties": props, "required": need}} for n, (_, d, props, need) in TOOLS.items()]}
    if method == "tools/call":
        name, args = m["params"]["name"], m["params"].get("arguments") or {}
        try:
            with _busy:
                text, bad = TOOLS[name][0](**args), False
            later()
        except (Bad, Stop) as e:
            text, bad = str(e), True
        except (KeyError, TypeError, ValueError) as e:
            text, bad = (f"Bad arguments: {type(e).__name__} {e}" if EN else f"参数不对：{type(e).__name__} {e}"), True
        return {"content": [{"type": "text", "text": text}], "isError": bad}
    if method == "ping":
        return {}
    return None


def main():
    sys.stdin.reconfigure(encoding="utf-8")
    sys.stdout.reconfigure(encoding="utf-8")
    for raw in sys.stdin:
        if not raw.strip():
            continue
        m = json.loads(raw)
        if "id" not in m:
            continue
        r = handle(m)
        reply = {"jsonrpc": "2.0", "id": m["id"], **({"result": r} if r is not None else {"error": {"code": -32601, "message": ("No such method" if EN else "没有这个方法")}})}
        print(json.dumps(reply, ensure_ascii=False), flush=True)
    rest()


if __name__ == "__main__":
    main()
