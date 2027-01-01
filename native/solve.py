"""自动找少人方案。

  python solve.py 1-7                                默认名单，最多 2 人
  python solve.py 1-7 4-4 -n 3 --roster 名单.json    自己的干员，几关一起
  python solve.py 爱国者之死 --runes char_cost_2 enemy_movespeed_2
  python solve.py --all main_0 -n 3 -o 方案           编号以 main_0 开头的主线全跑一遍，跑过的会跳过，最后出一张表
  python solve.py --add 我的方案.json -o 方案         把手写的方案（一局或一行一局）复查 10 个种子，过了就收进文件夹
  python solve.py --check 方案                        把文件夹里存的方案全部重打一遍，看还过不过

名单是一个 JSON 数组，每项是名字，或 {"name": "银灰", "skill": 3, "level": 80, …}，写法和 mcp_server.py 的编队一样。强的写前面，会先试。

做法：
1. 每个干员单独上场，把范围能盖住敌人路线最久的格子和朝向先试 6 个、再 12 个、再 24 个，记下漏了哪几只怪。
2. 一个人就不漏，直接是答案。否则几万种两人组合按"两个人单独打都漏的有几只"排队（在 4-4 上试过 300 组，和真打的结果排名相关 0.95），从最有希望的开始真打。
   两个人不行就用同样的办法推算三个人、四个人的，先找到一个能过的。
3. 剩下的时间拿来减人：最好的几组挪一挪站位、换个朝向、换个先后；还漏几只的动中途的操作：没事做的人撤了换个地方再放，倒下的再放一次，技能留到漏的那几只来的时候，晚一点再上场。每次只从改动的地方接着打，所以很快。
4. 找到的方案换 10 个随机种子再打，看稳不稳（实机每局种子不同）。
部署费用够就放，技能开始打到人了、技力好了就放。没找到不等于做不到，可以拿最接近的那组再细调。
"""
import argparse
import collections
import itertools
import json
import sys
import time
from pathlib import Path

import mcp_server as M
from arksim import Stop, read_jobs

ROSTER = ["莫菲丝", "隐德来希", "斥罪", "左乐", "结城理", "珊比", "赤刃明霄陈", "泥岩", "重岳", "死芒", "棘刺", "赫拉格", "贝洛内", "余", "机械师", "维什戴尔", "忍冬", "老鲤", "帕拉斯", "归溟幽灵鲨", "圣聆初雪", "凛御银灰", "百炼嘉维尔", "阿斯卡纶", "耀骑士临光", "锏", "娜仁图亚", "空弦"]
SEEDS = 10  # 最后换几个种子复查
LONG = 40000


def turn(dr, dc, d):
    """范围表是朝右写的，转到别的朝向"""
    return {"RIGHT": (dr, dc), "LEFT": (-dr, -dc), "UP": (dc, -dr), "DOWN": (-dc, dr)}[d]


def deploy(pick):
    u, (r, c), way = pick
    return {"op": "deploy", "unit": u["id"], "row": r, "col": c, "direction": way}


def team(picks, steps=None):
    """一种打法：谁上场、开始放在哪；操作的先后"""
    return {"pick": list(picks), "steps": steps or [deploy(p) for p in picks]}


def key(t):
    return json.dumps(t["steps"], sort_keys=True)


def who(t):
    return frozenset(u["id"] for u, _, _ in t["pick"])


def score(c):
    """越小越好：漏几只；一样多时看漏的那几只还剩多少血；再看谁先打完"""
    return len(c["leak"]), c["rest"], c["ticks"]


class Solver:
    def __init__(self, stage, roster=None, runes=(), say=print, seconds=600):
        self.stage, self.runes, self.say, self.end = M.find_stage(stage), list(runes), say, time.time() + seconds
        self.began = time.time()
        self.team = [M.member(u) for u in roster or ROSTER]
        if len({u["id"] for u in self.team}) < len(self.team):
            raise M.Bad("名单里有重复的干员")
        self.info = {o["id"]: o for o in M.all_operators()}
        self.scout = M.scout(self.stage["id"], self.runes)
        self.foes = self.number(self.scout["run"]["enemies"])  # 怪的编号：第几只某某
        self.walks = frozenset(i for i, e in self.foes if e["end"] == "REACH_EXIT")  # 没人管的话会走进终点的
        self.bit = {i: 1 << k for k, (i, _) in enumerate(self.foes)}
        self.games, self.known, self.weak, self.stuck = 0, {}, set(), set()  # known：打过的打法 → 结果；weak：换种子就过不了的；stuck：细调不动了的人数
        self.stay = [self.where(e) for _, e in self.foes]  # 每个敌人在每个格子停多久
        self.places = {}

    def left(self):
        return self.end - time.time()

    @staticmethod
    def where(e, since=0):
        """一只怪从某一帧起，在每个格子停多久"""
        t, way = {}, e.get("path") or []
        for a, b in zip(way, way[1:] + [[e["to"], None, None]]):
            n = b[0] - max(a[0], since)
            if n > 0:
                t[a[1], a[2]] = t.get((a[1], a[2]), 0) + n
        return t

    # ---------- 站位 ----------
    def table(self, u):
        return M.cached("char_" + u["id"], lambda: M.ask({"op": "table", "name": "character", "key": u["id"]})["data"])

    def skill(self, u):
        """带的技能在这个等级的数据"""
        if u["skill_index"] < 0:
            return {}
        s = self.table(u)["skills"][u["skill_index"]]["skillId"]
        lv = M.cached("skill_" + s, lambda: M.ask({"op": "table", "name": "skill", "key": s})["data"])["levels"]
        return lv[min(len(lv), u.get("skill_level", 7)) - 1]

    def range_of(self, u):
        """攻击范围：平时的，和开技能时的（有的话）"""
        ids = [self.table(u)["phases"][u["evolve"]].get("rangeId"), self.skill(u).get("rangeId")]
        return [[(g["row"], g["col"]) for g in M.cached("range_" + i, lambda i=i: M.ask({"op": "table", "name": "range", "key": i})["data"])["grids"]] for i in ids if i]

    def cover(self, u, place, way):
        """站在这里朝这边，盖住哪些格子（一层是平时的，一层是技能的）"""
        return [{(place[0] + a, place[1] + b) for a, b in (turn(*g, way) for g in cells)} for cells in self.range_of(u)]

    def spots(self, u, stay=None):
        """能放的格子和朝向，按敌人在范围里待的时间排。stay：只看这些敌人（不写就是全部）"""
        if stay is None and u["id"] in self.places:
            return self.places[u["id"]]
        d = self.scout["level"]["mapData"]
        tiles, rows, melee = d["tiles"], d["map"], self.info[u["id"]]["position"] == "MELEE"
        found = []
        for r, c in itertools.product(range(len(rows)), range(len(rows[0]))):
            t = tiles[rows[len(rows) - 1 - r][c]]
            if t["buildableType"] not in ("ALL", "MELEE" if melee else "RANGED"):
                continue
            block = melee and t["heightType"] == "LOWLAND"
            for way in M.DIRS:
                total, seen = 0.0, 0
                for k, area in enumerate(self.cover(u, (r, c), way)):
                    for s in self.stay if stay is None else stay:
                        n = sum(f for p, f in s.items() if p in area)
                        if block and (r, c) in s:
                            n += 240  # 能挡住，会多待一会儿
                        seen += n > 0
                        total += min(n, 300) * (1 if k == 0 else 0.4)
                if seen:
                    found.append((total, (r, c), way))
        found.sort(key=lambda x: -x[0])
        first, rest, used = [], [], collections.Counter()  # 每格先各取一个朝向，再取第二个，免得全挤在一处
        for s, p, way in found:
            used[p] += 1
            (first if used[p] == 1 else rest if used[p] == 2 else []).append((p, way))
        out = []
        while first or rest:
            out += first[:2] + rest[:1]
            first, rest = first[2:], rest[1:]
        if stay is None:
            self.places[u["id"]] = out
        return out

    # ---------- 打 ----------
    def job(self, t, squad=None, seed=1, real=False, limit=0):
        acts = ([] if real else [{"op": "set_life", "value": 9999}]) + t["steps"]
        acts += [{"op": "skill", "unit": u["id"], "auto": True, "busy": True} for u, _, _ in t["pick"] if u["skill_index"] >= 0]
        j = {"stage": self.stage["id"], "squad": squad or [u for u, _, _ in t["pick"]], "seed": seed, "actions": acts, "stop": {"tick": LONG}}
        if self.runes:
            j["runes"] = self.runes
        if real:
            j["stop"]["leak"] = 1
        else:
            j["detail"], j["stop"]["empty"] = "foes", True
            if limit:
                j["stop"]["leak"] = limit
        return j

    @staticmethod
    def number(enemies):
        """给怪编号：某种怪的第几只。返回 (编号, 那只怪) 的列表"""
        n, out = collections.Counter(), []
        for e in sorted(enemies, key=lambda e: (e["from"], e["uid"])):
            out.append(((e["id"], n[e["id"]]), e))
            n[e["id"]] += 1
        return out

    def judge(self, t, r):
        """从结果里看漏了哪几只"""
        hp = self.scout["run"]["panels"]
        seen = dict(self.number(r.get("enemies", [])))
        leak = {i for i, e in seen.items() if e["end"] == "REACH_EXIT"}
        if r["result"] == "EMPTY":  # 人都没了就不往下打了：还没出来的、还活着的都会走进去
            leak |= {i for i in self.walks if i not in seen or seen[i]["end"] == "ALIVE"}
        hurt = {i: min(1, (seen[i]["taken"] if i in seen else 0) / max(1, hp.get(i[0], {}).get("hp", 1))) for i in leak}  # 漏的各打掉了几成血
        return {"pick": t["pick"], "steps": t["steps"], "full": r["result"] != "LEAK", "leak": frozenset(leak), "bits": sum(self.bit.get(i, 0) for i in leak), "hurt": hurt, "rest": round(sum(max(0.02, 1 - h) for h in hurt.values()), 2), "win": r["result"] == "WIN", "ticks": r["ticks"]}

    def play(self, teams, limit=0):
        """打一批没打过的打法，记下各漏了哪几只。limit：漏到这么多只就不打了。到时间就停"""
        todo = [t for t in {key(t): t for t in teams}.values() if key(t) not in self.known]
        jobs = [self.job(t, self.squad_for(who(t)), limit=limit) for t in todo]
        order = sorted(range(len(jobs)), key=lambda i: json.dumps(jobs[i]["squad"]))
        step = max(24, 12 * len(M.pool().engines))
        for i in range(0, len(order), step):
            if self.left() < 0:
                break
            part = order[i:i + step]
            for k, r in zip(part, M.pool().run([jobs[k] for k in part])):
                self.games += 1
                if "error" not in r and r["result"] in ("WIN", "LOSE", "TICK", "LEAK", "EMPTY") and not r.get("engine_errors"):
                    self.known[key(todo[k])] = self.judge(todo[k], r)
        return [self.known[key(t)] for t in teams if key(t) in self.known]

    def squad_for(self, ids):
        """同一批里尽量共用编队，因为换编队要重新加载。名单 4 人一组，用到的几组合起来，凑满三组"""
        groups = {i // 4 for i, u in enumerate(self.team) if u["id"] in ids}
        for g in range(-(-len(self.team) // 4)):
            if len(groups) < 3:
                groups.add(g)
        return [u for i, u in enumerate(self.team) if i // 4 in groups][:12]

    def verify(self, t):
        """只带这几个人、正常生命、一只不漏，换几个种子打"""
        rs = M.pool().run([self.job(t, seed=s, real=True) for s in range(1, SEEDS + 1)])
        self.games += SEEDS
        good = [r for r in rs if r.get("result") == "WIN" and not r["leaks"] and not r.get("engine_errors")]
        return len(good), (good or rs)[0]

    # ---------- 找 ----------
    def names(self, c):
        return "＋".join(self.info[u["id"]]["name"] for u, _, _ in c["pick"])

    def clean(self, c):
        return c["full"] and c["win"] and not c["leak"] and self.fine(c)

    def fine(self, c):
        """不是那种换个种子就过不了的"""
        return key(c) not in self.weak

    def wave(self, old, a, b):
        """每个干员单独试第 a 到第 b 个站位，一段一段给出结果。逐轮淘汰：第二轮留一半，第三轮留三分之一；几乎一只也打不到的不留"""
        best = {}
        for c in old:
            i = c["pick"][0][0]["id"]
            best[i] = min(best.get(i, 10 ** 9), len(c["leak"]))
        keep = [u for u in sorted(self.team, key=lambda u: best.get(u["id"], 0)) if not a or best.get(u["id"], 0) < 0.97 * len(self.foes)]
        keep = keep[:len(keep) if not a else max(6, len(self.team) // (2 if a < 12 else 3))]
        size = 99 if a else 8  # 名单里强的在前面。简单的关前几个人就够了，不用全试
        for i in range(0, len(keep), size):
            yield self.play([team([(u, p, way)]) for u in keep[i:i + size] for p, way in self.spots(u)[a:b]])

    def join(self, a, b):
        """a 那组加上 b 这一个人"""
        plain = len(a["steps"]) == len(a["pick"])
        n = len(a["pick"])
        return team(self.order(a["pick"] + b["pick"])) if plain else team(a["pick"] + b["pick"], a["steps"][:n] + b["steps"] + a["steps"][n:])

    def guess(self, bases, singles, keep):
        """给每个已有的打法配一个人，按预计漏的只数排。预计 = 两边都漏的那些；一样多时看两边打掉的血加起来还差多少"""
        pairs = []
        for x, a in enumerate(bases):
            ids, cells, bits = who(a), {p for _, p, _ in a["pick"]}, a["bits"]
            for y, b in enumerate(singles):
                u, p, _ = b["pick"][0]
                if u["id"] not in ids and p not in cells:
                    pairs.append(((bits & b["bits"]).bit_count(), x, y))
        pairs.sort()
        near = []
        for n, x, y in pairs[:20 * keep]:
            a, b = bases[x]["hurt"], singles[y]["hurt"]
            near.append((n, round(sum(max(0.02, 1 - a[i] - b[i]) for i in a.keys() & b.keys()), 2), x, y))
        near.sort()
        out, seen, per = [], set(), collections.Counter()
        for n, rest, x, y in near:
            a, b = bases[x], singles[y]
            k = frozenset(json.dumps(s, sort_keys=True) for s in a["steps"] + b["steps"])
            group = who(a) | who(b)
            if k in seen or per[group] >= 4:  # 同样几个人的不同站位先只试最好的几种
                continue
            seen.add(k)
            per[group] += 1
            hurt = {i: min(1, a["hurt"][i] + b["hurt"][i]) for i in a["hurt"].keys() & b["hurt"].keys()}
            out.append({**self.join(a, b), "bits": a["bits"] & b["bits"], "hurt": hurt, "think": (n, rest)})
            if len(out) >= keep:
                break
        return out

    def order(self, picks):
        """先放谁：敌人先走进谁的范围就先放谁，差不多时先放便宜的"""
        def need(x):
            u, p, way = x
            k = (u["id"], p, way)
            if k not in self.places:
                area = self.cover(u, p, way)[0]
                first = min((w[0] for _, e in self.foes for w in e.get("path") or [] if (w[1], w[2]) in area), default=LONG)
                self.places[k] = (first // 300, self.info[u["id"]].get("cost", 0) or 0)
            return self.places[k]
        return sorted(picks, key=need)

    def polish(self, best, singles, limit, rounds=4, width=16):
        """最好的几组：每次只动一个人的站位或朝向，或者换先后"""
        by = collections.defaultdict(list)
        for c in singles:
            by[c["pick"][0][0]["id"]].append(c)
        for _ in range(rounds):
            if self.left() < 0 or not best:
                break
            top, tries = min(score(c) for c in best), []
            for c in best:
                if len(c["steps"]) != len(c["pick"]):
                    continue
                for i, (u, p, way) in enumerate(c["pick"]):
                    rest = [x for k, x in enumerate(c["pick"]) if k != i]
                    alone = [self.known.get(key(team([x]))) for x in rest]
                    other = c["bits"]
                    if rest and all(alone):
                        other = alone[0]["bits"]
                        for a in alone[1:]:
                            other &= a["bits"]
                    cells = {q for _, q, _ in rest}
                    for s in by[u["id"]]:
                        if s["pick"][0][1] not in cells and s["pick"][0][1:] != (p, way):
                            tries.append(((other & s["bits"]).bit_count(), len(s["leak"]), len(tries), c["pick"][:i] + s["pick"] + c["pick"][i + 1:]))
                    tries += [(top[0], 0, len(tries) + k, c["pick"][:i] + [(u, p, w)] + c["pick"][i + 1:]) for k, w in enumerate(M.DIRS) if w != way]
                tries += [(top[0], 0, len(tries) + k, list(q)) for k, q in enumerate(itertools.permutations(c["pick"])) if k]
            tries = [t for t in ((*x[:3], team(x[3])) for x in sorted(tries, key=lambda x: x[:3])) if key(t[3]) not in self.known]
            got = self.play([t[3] for t in tries[:width * len(best)]], limit)
            better = sorted([c for c in got + best if c["full"] and self.fine(c)], key=score)[:len(best)]
            if not better or any(self.clean(c) for c in better) or score(better[0]) >= top:
                return better
            best = better
        return best

    # ---------- 动中途的操作 ----------
    def moves(self, c):
        """这种打法还能动哪里。先打一遍看清楚：漏的那几只什么时候在哪，每个人什么时候在场上"""
        j = self.job(c, self.squad_for(who(c)))
        del j["stop"]["empty"]
        r = M.pool().run([dict(j, paths=True)])[0]
        self.games += 1
        if "error" in r:
            return []
        missed = [e for i, e in self.number(r["enemies"]) if i in c["leak"] and e.get("path")]
        if not missed:
            return []
        done = [e[0] for e in r["events"] if e[1] in ("deploy", "withdraw", "hold", "free")]
        steps = [(done[i] if i < len(done) else LONG, s) for i, s in enumerate(c["steps"])]  # 每一步实际是第几帧做的
        end, out = max(e["to"] for e in missed), []

        def put(*new, drop=None):
            all_ = sorted([s for s in steps if s[1] is not drop] + list(new), key=lambda s: s[0])
            out.append({"pick": c["pick"], "steps": [s for _, s in all_]})
        for n, (u, p, way) in enumerate(c["pick"]):
            mine = [x for x in r["units"] if x["id"] == u["id"]]
            if not mine:
                continue
            now = mine[-1]
            back = int(30 * self.table(u)["phases"][u["evolve"]]["attributesKeyFrames"][-1]["data"].get("respawnTime", 70))
            # 换个地方：倒下的再放一次；还在的，到某个时候撤了再放
            off = [now["to"]] if now["end"] != "ALIVE" and now["to"] >= 0 else [t for t in range(now["from"] + 300, end - back - 90, max(150, (end - back - 90 - now["from"] - 300) // 7 or 1))]
            for t in off:
                stay = [self.where(e, t + back + 60) for e in missed]
                for q, w in self.spots(u, [s for s in stay if s])[:6 if now["end"] != "ALIVE" else 3] if any(stay) else []:
                    if q not in {x for k, (_, x, _) in enumerate(c["pick"]) if k != n}:
                        again = (t + back, deploy((u, q, w)))
                        put(again) if now["end"] != "ALIVE" else put((t, {"op": "withdraw", "unit": u["id"], "at": {"tick": t}}), again)
            # 技能留着：漏的那几只走进范围的时候再放
            here = (now["at"][0], now["at"][1])
            face = next((s["direction"] for _, s in reversed(steps) if s["op"] == "deploy" and s["unit"] == u["id"]), way)
            area = set().union(*self.cover(u, here, face))
            comes = sorted({w[0] for e in missed for w in e["path"] if (w[1], w[2]) in area and now["from"] < w[0] < (now["to"] if now["end"] != "ALIVE" else LONG)})
            if comes and self.skill(u).get("skillType") == "MANUAL" and not any(s["op"] == "hold" and s["unit"] == u["id"] for _, s in steps):
                for a in {comes[0], next((x for x in comes if x > comes[0] + 600), comes[0])}:
                    for h, f in itertools.product((8, 15, 25, 35, 50), (0, 1, 3, 6)):
                        t0, t1 = max(now["from"] + 1, a - 30 * h), a + 30 * f
                        put((t0, {"op": "hold", "unit": u["id"], "at": {"tick": t0}}), (t1, {"op": "free", "unit": u["id"], "at": {"tick": t1}}))
            # 晚点上场
            first = next((s for s in steps if s[1]["op"] == "deploy" and s[1]["unit"] == u["id"]), None)
            if first and first[0] < LONG and "at" not in first[1]:
                for d in (5, 10, 20, 35, 50, 70, 100):
                    if first[0] + 30 * d < end:
                        put((first[0] + 30 * d, dict(first[1], at={"tick": first[0] + 30 * d})), drop=first[1])
        return out

    def mend(self, best, rounds=6):
        """漏得不多的几组，动中途的操作，一步一步改好。有一批里变好了就从新的接着改"""
        best = sorted(best, key=score)
        for _ in range(rounds):
            if not best or self.left() < 0 or any(self.clean(c) for c in best):
                break
            top, got = score(best[0])[:2], []
            for c in best:
                tries = self.moves(c)
                step = max(32, 8 * len(M.pool().engines))
                for i in range(0, len(tries), step):
                    got += [x for x in self.play(tries[i:i + step], len(c["leak"]) + 1) if x["full"] and self.fine(x)]
                    if any(score(x)[:2] < top for x in got):
                        break
                if any(self.clean(x) for x in got):
                    break
            better, seen = [], collections.Counter()
            for x in sorted(got + best, key=score):  # 同样几个人的最多留两种
                seen[who(x)] += 1
                if seen[who(x)] <= 2:
                    better.append(x)
            best = better[:len(best)]
            if score(best[0])[:2] >= top:
                break
        return best

    def solve(self, most=2, spots=24, tries=400):
        """先求有：一个人不行就按推算试两个、三个……找到为止。再求少：剩下的时间拿来减人"""
        s = self.stage
        self.say(f"{s['code']} {s['name']}：{len(self.foes)} 只怪，名单 {len(self.team)} 人")
        singles, got, found, self.closest = [], {n: [] for n in range(1, most + 1)}, [], None
        cuts = sorted({min(n, spots) for n in (6, 12, 24, spots)})
        few = max(3, len(self.foes) // 8)  # 漏这么几只还有救

        def fewer():  # 还能往下减到几个人
            return len(found[0]["pick"]) - 1 if found else most

        def take(n, cs):  # 收下打完的，看有没有不漏的
            nonlocal found
            new = self.check([c for c in cs if self.clean(c)])
            all_ = {key(c): c for c in got[n] + cs if c["full"] and self.fine(c)}
            got[n] = sorted(all_.values(), key=score)
            if got[n]:
                self.closest = min([got[n][0]] + ([self.closest] if self.closest else []), key=score)
            if new:
                found = new
                self.say(f"{n} 个人就够：{'、'.join(self.names(f) for f in new)}；打了 {self.games} 局")
            return bool(new)
        for a, b in zip([0] + cuts, cuts):
            for part in self.wave(list(singles), a, b):
                singles += part
                if take(1, part) or self.left() < 0:
                    break
            if fewer() < 1 or self.left() < 0:
                break
            if not a:
                best = {c["pick"][0][0]["id"]: c for c in reversed(got[1])}
                self.say("一个人：" + "，".join(f"{self.info[i]['name']} 漏 {len(c['leak'])}" for i, c in sorted(best.items(), key=lambda x: score(x[1]))[:8]) + f"；打了 {self.games} 局")
            base = sorted(singles, key=score)
            for n in range(2, fewer() + 1):  # 只靠推算挑，不等少一个人的打完
                base = self.guess(base[:400], singles, tries)
                real = {who(c): c for c in reversed(got[n])}
                if base and take(n, self.play(base[:48 if n == 2 else 24], few + 6)):
                    break
                if self.left() < 0:
                    break
                base = sorted([real.get(who(t), t) for t in base] + got[n][:20], key=lambda c: (len(c["leak"]), c["rest"]) if "leak" in c else c["think"])  # 真打过的用真的
        for n in range(2, most + 1):
            if got[n]:
                self.say(f"{n} 个人：最好漏 {len(got[n][0]['leak'])}（{self.names(got[n][0])}）")
        while self.left() > 0 and fewer() > 0:  # 细调：已经有答案的，从少一个人的开始；还没有的，先调漏得最少的
            sizes = [n for n in range(fewer(), 0, -1) if got[n] and len(got[n][0]["leak"]) <= few and n not in self.stuck]
            if not sizes:
                break
            n = sizes[0] if found else min(sizes, key=lambda n: score(got[n][0]))
            before = score(got[n][0])
            top = self.apart(got[n])[:3]
            if n > 1:
                take(n, self.polish(top, singles, before[0] + 3))
                top = self.apart(got[n])[:3]
            if fewer() < n:
                continue
            ok = take(n, self.mend(top))
            after = score(got[n][0])
            if after < before:
                self.say(f"  {n} 个人，细调：漏 {before[0]} → {after[0]}（{self.names(got[n][0])}）；打了 {self.games} 局")
            if not ok and after[:2] >= before[:2]:
                self.stuck.add(n)
        self.say(f"共 {self.games} 局")
        return found

    @staticmethod
    def apart(cs):
        """每组人只取最好的一种"""
        out, seen = [], set()
        for c in sorted(cs, key=score):
            if who(c) not in seen:
                seen.add(who(c))
                out.append(c)
        return out

    def check(self, wins, keep=5):
        """复查不漏的方案，按稳不稳排；同一组人只留一种"""
        out, seen, bad = [], set(), 0
        for c in sorted(wins, key=lambda c: (len(c["steps"]), c["ticks"])):
            if who(c) in seen:
                continue
            n, r = self.verify(c)
            if n >= SEEDS // 2:
                seen.add(who(c))
                out.append({"pick": c["pick"], "stable": n, "result": r, "job": self.job(c, real=True)})
            else:
                self.weak.add(key(c))
                bad += 1
            if len(out) >= keep or bad >= 12:
                break
        return sorted(out, key=lambda x: -x["stable"])

    # ---------- 说 ----------
    def tell(self, f):
        """给人看的步骤"""
        return f"{len(f['pick'])} 人，{SEEDS} 个种子过了 {f['stable']} 个：" + describe(f["job"], f["result"])

    def report(self, found):
        """存档用"""
        c = self.closest
        near = {"漏": len(c["leak"]), "人": self.names(c), "方案": self.job(c)} if c and not found else None
        return {"关卡": self.stage["id"], "代号": self.stage["code"], "名字": self.stage["name"], "怪": len(self.foes), "打了几局": self.games, "用时": round(time.time() - self.began), "找到": [{"人数": len(f["pick"]), "说明": self.tell(f), "几个种子能过": f["stable"], "方案": f["job"]} for f in found], "最接近": near}


def describe(job, result):
    """把一局说成人能照做的步骤。时间是这一局打出来的，实机差几秒没关系"""
    say = {"deploy": lambda e: f"{M.name_of(e[2])} 放 ({e[3][0]},{e[3][1]}) 朝{M.ARROW[e[4]]}", "withdraw": lambda e: f"撤 {M.name_of(e[2])}", "skill": lambda e: f"{M.name_of(e[2])} 开技能",
           "hold": lambda e: f"{M.name_of(e[2])} 的技能先留着", "free": lambda e: f"{M.name_of(e[2])} 的技能照常放"}
    auto = {a["unit"]: a.get("busy") for a in job["actions"] if a["op"] == "skill" and a.get("auto")}
    lines = [f"第 {e[0] / 30:.0f} 秒 {say[e[1]](e)}" for e in result["events"] if e[1] in say and not (e[1] == "skill" and e[2] in auto)]
    which = "，".join(f"{M.name_of(u['id'])} 带{u['skill_index'] + 1}技能" for u in job["squad"] if u.get("skill_index", -1) >= 0)
    busy, always = "、".join(M.name_of(u) for u, b in auto.items() if b), "、".join(M.name_of(u) for u, b in auto.items() if not b)
    rest = "；".join(filter(None, [busy and busy + " 的技能打到人了、技力好了就开", always and always + " 的技能好了就开"]))
    return "；".join(lines) + f"。{which}" + (f"。{rest}" if rest else "")


def tried(job):
    """正常生命、一只不漏，换 10 个种子打。返回过了几个，和第一局过了的结果"""
    rs = M.pool().run([dict(job, seed=s, stop={"tick": LONG, "leak": 1}, detail="brief") for s in range(1, SEEDS + 1)])
    good = [r for r in rs if r.get("result") == "WIN" and not r["leaks"] and not r.get("engine_errors")]
    return len(good), (good or rs)[0]


def add(files, folder):
    """收录手写的方案：过不了一半种子的不收；同一关留人少的，人一样多留更稳的"""
    ok = True
    for job in [j for f in files for j in read_jobs(f)]:
        job = {k: v for k, v in job.items() if k in ("stage", "squad", "actions", "runes")}
        if any(a["op"] in ("set_cost", "set_life", "fill_sp") for a in job["actions"]):
            raise M.Bad("方案里有只给测试用的操作（set_cost、set_life、fill_sp）")
        s, (n, r) = M.find_stage(job["stage"]), tried(job)
        print(f"{s['code']} {s['name']}：{len(job['squad'])} 人，{SEEDS} 个种子过了 {n} 个" + ("" if n >= SEEDS // 2 else f"，不收。{r['result'] if 'error' not in r else r['error']}"), flush=True)
        if n < SEEDS // 2:
            ok = False
            continue
        file = Path(folder) / (s["id"].replace("/", "_") + ".json")
        old = json.loads(file.read_text(encoding="utf-8")) if file.exists() else {"关卡": s["id"], "代号": s["code"], "名字": s["name"], "找到": []}
        one = {"人数": len(job["squad"]), "说明": f"{len(job['squad'])} 人，{SEEDS} 个种子过了 {n} 个：" + describe(job, r), "几个种子能过": n, "方案": job}
        old["找到"] = sorted(old["找到"] + [one], key=lambda f: (f["人数"], -f["几个种子能过"]))[:5]
        file.parent.mkdir(parents=True, exist_ok=True)
        file.write_text(json.dumps(old, ensure_ascii=False, indent=1), encoding="utf-8")
    table(folder)
    return ok


def check(folder):
    """每关存的第一个方案重打一遍"""
    bad = total = 0
    for p in sorted(Path(folder).glob("*.json")):
        r = json.loads(p.read_text(encoding="utf-8"))
        if r["找到"]:
            f = r["找到"][0]
            n, _ = tried(f["方案"])
            total += 1
            bad += n < SEEDS // 2
            print(f"{r['代号']} {r['名字']}：{f['人数']} 人，{n}/{SEEDS}" + ("" if n == f["几个种子能过"] else f"（存的是 {f['几个种子能过']}）") + ("" if n >= SEEDS // 2 else "  没过"), flush=True)
    print(f"{total} 关有方案，{total - bad} 关复查通过")
    return not bad


def table(folder):
    """把存下来的结果排成一张表"""
    rows = [json.loads(p.read_text(encoding="utf-8")) for p in sorted(Path(folder).glob("*.json"))]
    lines = ["| 关卡 | 人数 | 打法 | 稳不稳 |", "|---|---|---|---|"]
    for r in rows:
        f = r["找到"][0] if r["找到"] else None
        if f:
            lines.append(f"| {r['代号']} {r['名字']} | {f['人数']} | {f['说明'].split('：', 1)[1]} | {f['几个种子能过']}/{SEEDS} |")
        else:
            lines.append(f"| {r['代号']} {r['名字']} | 没找到 | {('最接近：' + r['最接近']['人'] + '，漏 ' + str(r['最接近']['漏'])) if r.get('最接近') else ''} | |")
    done = [r for r in rows if r["找到"]]
    (Path(folder) / "方案表.md").write_text(f"共 {len(rows)} 关，找到 {len(done)} 关。\n\n" + "\n".join(lines) + "\n", encoding="utf-8")
    return len(rows), len(done)


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("stage", nargs="*")
    ap.add_argument("--all", metavar="前缀", help="编号以它开头的关全跑（只跑普通难度）")
    ap.add_argument("--add", nargs="+", metavar="文件", help="收录手写的方案，要配合 -o")
    ap.add_argument("--check", metavar="文件夹", help="重打存着的方案")
    ap.add_argument("-n", type=int, default=2, help="最多几个人")
    ap.add_argument("--roster", help="名单文件")
    ap.add_argument("--runes", nargs="*", default=[])
    ap.add_argument("--spots", type=int, default=24, help="每个干员试几个站位")
    ap.add_argument("--tries", type=int, default=400, help="每一轮组合最多试几种")
    ap.add_argument("--seconds", type=int, default=600, help="每关最多花多久")
    ap.add_argument("-o", help="把方案存到这个文件夹，每关一个文件；已经有的跳过")
    a = ap.parse_args()
    if a.check or a.add:
        ok = check(a.check) if a.check else add(a.add, a.o or ap.error("--add 要配合 -o"))
        M.rest()
        sys.exit(not ok)
    roster = json.loads(Path(a.roster).read_text(encoding="utf-8")) if a.roster else None
    names = list(a.stage)
    if a.all:
        names += [s["id"] for s in M.all_stages() if s["id"].startswith(a.all) and s["difficulty"] == "NORMAL"]
    if not names:
        ap.error("要写关卡，或者 --all")
    for name in names:
        t, file = time.time(), a.o and Path(a.o) / (M.find_stage(name)["id"].replace("/", "_") + ".json")
        if file and file.exists():
            continue
        s = Solver(name, roster, a.runes, lambda x: print(x, flush=True), a.seconds)
        found = s.solve(a.n, a.spots, a.tries)
        for f in found:
            print("  " + s.tell(f), flush=True)
        print("没找到" if not found else "", f"用时 {time.time() - t:.0f} 秒", flush=True)
        if file:
            file.parent.mkdir(parents=True, exist_ok=True)
            file.write_text(json.dumps(s.report(found), ensure_ascii=False, indent=1), encoding="utf-8")
            table(a.o)
    M.rest()


if __name__ == "__main__":
    try:
        main()
    except (M.Bad, Stop) as e:
        sys.exit(str(e))
