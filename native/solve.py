"""Search for small-squad strategies.

  python solve.py 1-7                                default roster, at most 2 operators
  python solve.py 1-7 4-4 -n 3 --roster roster.json  your own operators, several stages at once
  python solve.py 爱国者之死 --runes char_cost_2 enemy_movespeed_2
  python solve.py --all main_0 -n 3 -o plans         every main stage whose id starts with main_0; finished ones are skipped, and a table comes at the end
  python solve.py --add mine.json -o plans           re-check hand-written plans (one, or one per line) with 10 seeds and store those that pass
  python solve.py --check plans                      replay every stored plan and see whether it still passes

The roster is a JSON array. Each item is a name, or {"name": "银灰", "skill": 3, "level": 80, …} written like a squad entry in mcp_server.py. Put strong operators first; they are tried first.

Method:
1. Each operator goes in alone. The tiles and facings whose range covers the enemy routes longest are tried, 6 at first, then 12, then 24, and the enemies that leaked are noted.
2. If one operator does not leak, that is an answer. Otherwise tens of thousands of pairs are ranked by "how many enemies leak for both on their own" (on 4-4, 300 pairs gave a rank correlation of 0.95 with real results), and the most promising are played first.
   If two are not enough, three and four are estimated the same way until one works.
3. The remaining time goes into using fewer operators. The best squads try other positions, facings and orders. Those that still leak a few try changes during the battle: withdraw someone idle and redeploy elsewhere, redeploy the fallen, keep a skill for the leaking enemies, deploy later. Only the part after the change is played, so this is fast.
4. Plans found are replayed with 10 more random seeds to see how stable they are (the real game uses a new seed every time).
Operators are deployed as soon as there is enough DP, and skills are used when ready once the operator is hitting something. Finding nothing does not mean it is impossible; take the closest one and adjust it by hand.
"""
import argparse
import collections
import itertools
import json
import re
import sys
import time
from pathlib import Path

import mcp_server as M
from arksim import Stop, read_jobs
from lang import COMMA, EN, LIST, SEMI

ROSTER = ["莫菲丝", "隐德来希", "斥罪", "左乐", "结城理", "珊比", "赤刃明霄陈", "泥岩", "重岳", "死芒", "棘刺", "赫拉格", "贝洛内", "余", "机械师", "维什戴尔", "忍冬", "老鲤", "帕拉斯", "归溟幽灵鲨", "圣聆初雪", "凛御银灰", "百炼嘉维尔", "阿斯卡纶", "耀骑士临光", "锏", "娜仁图亚", "空弦"]
SEEDS = 10  # Finally, re-check with several seeds
LONG = 40000


def turn(dr, dc, d):
    """Ranges are written facing right; rotate them to another facing"""
    return {"RIGHT": (dr, dc), "LEFT": (-dr, -dc), "UP": (dc, -dr), "DOWN": (-dc, dr)}[d]


def deploy(pick):
    u, (r, c), way = pick
    return {"op": "deploy", "unit": u["id"], "row": r, "col": c, "direction": way}


def team(picks, steps=None):
    """A strategy: who goes in and where they start, then the order of actions"""
    return {"pick": list(picks), "steps": steps or [deploy(p) for p in picks]}


def key(t):
    return json.dumps(t["steps"], sort_keys=True)


def who(t):
    return frozenset(u["id"] for u, _, _ in t["pick"])


def score(c):
    """Smaller is better: enemies leaked, then the health those had left, then which finishes first"""
    return len(c["leak"]), c["rest"], c["ticks"]


class Solver:
    def __init__(self, stage, roster=None, runes=(), say=print, seconds=600):
        self.stage, self.runes, self.say, self.end = M.find_stage(stage), list(runes), say, time.time() + seconds
        self.began = time.time()
        self.team = [M.member(u) for u in roster or ROSTER]
        if len({u["id"] for u in self.team}) < len(self.team):
            raise M.Bad(("The roster lists an operator twice" if EN else "名单里有重复的干员"))
        self.info = {o["id"]: o for o in M.all_operators()}
        self.scout = M.scout(self.stage["id"], self.runes)
        self.foes = self.number(self.scout["run"]["enemies"])  # Enemy id: the n-th enemy of a kind
        self.walks = frozenset(i for i, e in self.foes if e["end"] == "REACH_EXIT")  # Those that would reach the goal if nobody stopped them
        self.bit = {i: 1 << k for k, (i, _) in enumerate(self.foes)}
        self.games, self.known, self.weak, self.stuck = 0, {}, set(), set()  # known: strategies already played and their results; weak: fail with another seed; stuck: squad sizes where tuning no longer helps
        self.stay = [self.where(e) for _, e in self.foes]  # How long each enemy stays on each tile
        self.places = {}

    def left(self):
        return self.end - time.time()

    @staticmethod
    def where(e, since=0):
        """How long an enemy stays on each tile from a given frame on"""
        t, way = {}, e.get("path") or []
        for a, b in zip(way, way[1:] + [[e["to"], None, None]]):
            n = b[0] - max(a[0], since)
            if n > 0:
                t[a[1], a[2]] = t.get((a[1], a[2]), 0) + n
        return t

    # ---------- positions ----------
    def table(self, u):
        return M.cached("char_" + u["id"], lambda: M.ask({"op": "table", "name": "character", "key": u["id"]})["data"])

    def skill(self, u):
        """Data of the equipped skill at this level"""
        if u["skill_index"] < 0:
            return {}
        s = self.table(u)["skills"][u["skill_index"]]["skillId"]
        lv = M.cached("skill_" + s, lambda: M.ask({"op": "table", "name": "skill", "key": s})["data"])["levels"]
        return lv[min(len(lv), u.get("skill_level", 7)) - 1]

    def range_of(self, u):
        """Attack ranges: the normal one, and the one during the skill if any"""
        ids = [self.table(u)["phases"][u["evolve"]].get("rangeId"), self.skill(u).get("rangeId")]
        return [[(g["row"], g["col"]) for g in M.cached("range_" + i, lambda i=i: M.ask({"op": "table", "name": "range", "key": i})["data"])["grids"]] for i in ids if i]

    def cover(self, u, place, way):
        """Which tiles are covered from here with this facing (one layer normal, one for the skill)"""
        return [{(place[0] + a, place[1] + b) for a, b in (turn(*g, way) for g in cells)} for cells in self.range_of(u)]

    def spots(self, u, stay=None):
        """Possible tiles and facings, sorted by how long enemies stay in range. stay: only consider these enemies (all by default)"""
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
                            n += 240  # Can block it, so it stays a little longer
                        seen += n > 0
                        total += min(n, 300) * (1 if k == 0 else 0.4)
                if seen:
                    found.append((total, (r, c), way))
        found.sort(key=lambda x: -x[0])
        first, rest, used = [], [], collections.Counter()  # Take one facing per tile first and the second ones later, so they do not crowd into one place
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

    # ---------- playing ----------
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
        """Number the enemies: the n-th of each kind. Returns a list of (id, enemy)"""
        n, out = collections.Counter(), []
        for e in sorted(enemies, key=lambda e: (e["from"], e["uid"])):
            out.append(((e["id"], n[e["id"]]), e))
            n[e["id"]] += 1
        return out

    def judge(self, t, r):
        """Work out from the result which enemies leaked"""
        hp = self.scout["run"]["panels"]
        seen = dict(self.number(r.get("enemies", [])))
        leak = {i for i, e in seen.items() if e["end"] == "REACH_EXIT"}
        if r["result"] == "EMPTY":  # With nobody left there is no point in going on: everything alive or still to come will walk in
            leak |= {i for i in self.walks if i not in seen or seen[i]["end"] == "ALIVE"}
        hurt = {i: min(1, (seen[i]["taken"] if i in seen else 0) / max(1, hp.get(i[0], {}).get("hp", 1))) for i in leak}  # Share of health removed from each leaked enemy
        return {"pick": t["pick"], "steps": t["steps"], "full": r["result"] != "LEAK", "leak": frozenset(leak), "bits": sum(self.bit.get(i, 0) for i in leak), "hurt": hurt, "rest": round(sum(max(0.02, 1 - h) for h in hurt.values()), 2), "win": r["result"] == "WIN", "ticks": r["ticks"]}

    def play(self, teams, limit=0):
        """Play a set of strategies not played before and note what leaked. limit: stop a battle at this many leaks. Ends when time is up"""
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
        """Share squads within a batch where possible, since a new squad means reloading. The roster is split into groups of 4, and the groups needed are merged, up to three"""
        groups = {i // 4 for i, u in enumerate(self.team) if u["id"] in ids}
        for g in range(-(-len(self.team) // 4)):
            if len(groups) < 3:
                groups.add(g)
        return [u for i, u in enumerate(self.team) if i // 4 in groups][:12]

    def verify(self, t):
        """Play with only these operators, normal life points and no leaks, over several seeds"""
        rs = M.pool().run([self.job(t, seed=s, real=True) for s in range(1, SEEDS + 1)])
        self.games += SEEDS
        good = [r for r in rs if r.get("result") == "WIN" and not r["leaks"] and not r.get("engine_errors")]
        return len(good), (good or rs)[0]

    # ---------- searching ----------
    def names(self, c):
        return " + ".join(self.info[u["id"]]["name"] for u, _, _ in c["pick"])

    def clean(self, c):
        return c["full"] and c["win"] and not c["leak"] and self.fine(c)

    def fine(self, c):
        """Not one of those that fail with another seed"""
        return key(c) not in self.weak

    def wave(self, old, a, b):
        """Try positions a to b for each operator on its own, giving results piece by piece. Eliminate round by round: half stay for the second, a third for the third; those that can barely hit anything are dropped"""
        best = {}
        for c in old:
            i = c["pick"][0][0]["id"]
            best[i] = min(best.get(i, 10 ** 9), len(c["leak"]))
        keep = [u for u in sorted(self.team, key=lambda u: best.get(u["id"], 0)) if not a or best.get(u["id"], 0) < 0.97 * len(self.foes)]
        keep = keep[:len(keep) if not a else max(6, len(self.team) // (2 if a < 12 else 3))]
        size = 99 if a else 8  # Strong ones come first in the roster. On easy stages the first few are enough, no need to try everyone
        for i in range(0, len(keep), size):
            yield self.play([team([(u, p, way)]) for u in keep[i:i + size] for p, way in self.spots(u)[a:b]])

    def join(self, a, b):
        """Group a plus the single operator b"""
        plain = len(a["steps"]) == len(a["pick"])
        n = len(a["pick"])
        return team(self.order(a["pick"] + b["pick"])) if plain else team(a["pick"] + b["pick"], a["steps"][:n] + b["steps"] + a["steps"][n:])

    def guess(self, bases, singles, keep):
        """Add one operator to each existing strategy and sort by expected leaks. Expected = those that leak on both sides; on a tie, how much health remains after adding up the damage from both"""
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
            if k in seen or per[group] >= 4:  # For the same operators in different positions, try only the best few first
                continue
            seen.add(k)
            per[group] += 1
            hurt = {i: min(1, a["hurt"][i] + b["hurt"][i]) for i in a["hurt"].keys() & b["hurt"].keys()}
            out.append({**self.join(a, b), "bits": a["bits"] & b["bits"], "hurt": hurt, "think": (n, rest)})
            if len(out) >= keep:
                break
        return out

    def order(self, picks):
        """Whom to deploy first: whoever's range the enemy enters first, and the cheaper one when close"""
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
        """The best few squads: change one operator's position or facing at a time, or swap the order"""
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

    # ---------- changes during the battle ----------
    def moves(self, c):
        """What else can be changed in this strategy. Play it once to see when and where the leaking enemies are and when each operator is on the field"""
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
        steps = [(done[i] if i < len(done) else LONG, s) for i, s in enumerate(c["steps"])]  # The frame each step actually happened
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
            # Another place: redeploy the fallen; withdraw those still there at some point and redeploy
            off = [now["to"]] if now["end"] != "ALIVE" and now["to"] >= 0 else [t for t in range(now["from"] + 300, end - back - 90, max(150, (end - back - 90 - now["from"] - 300) // 7 or 1))]
            for t in off:
                stay = [self.where(e, t + back + 60) for e in missed]
                for q, w in self.spots(u, [s for s in stay if s])[:6 if now["end"] != "ALIVE" else 3] if any(stay) else []:
                    if q not in {x for k, (_, x, _) in enumerate(c["pick"]) if k != n}:
                        again = (t + back, deploy((u, q, w)))
                        put(again) if now["end"] != "ALIVE" else put((t, {"op": "withdraw", "unit": u["id"], "at": {"tick": t}}), again)
            # Keep the skill until the leaking enemies enter the range
            here = (now["at"][0], now["at"][1])
            face = next((s["direction"] for _, s in reversed(steps) if s["op"] == "deploy" and s["unit"] == u["id"]), way)
            area = set().union(*self.cover(u, here, face))
            comes = sorted({w[0] for e in missed for w in e["path"] if (w[1], w[2]) in area and now["from"] < w[0] < (now["to"] if now["end"] != "ALIVE" else LONG)})
            if comes and self.skill(u).get("skillType") == "MANUAL" and not any(s["op"] == "hold" and s["unit"] == u["id"] for _, s in steps):
                for a in {comes[0], next((x for x in comes if x > comes[0] + 600), comes[0])}:
                    for h, f in itertools.product((8, 15, 25, 35, 50), (0, 1, 3, 6)):
                        t0, t1 = max(now["from"] + 1, a - 30 * h), a + 30 * f
                        put((t0, {"op": "hold", "unit": u["id"], "at": {"tick": t0}}), (t1, {"op": "free", "unit": u["id"], "at": {"tick": t1}}))
            # Deploy later
            first = next((s for s in steps if s[1]["op"] == "deploy" and s[1]["unit"] == u["id"]), None)
            if first and first[0] < LONG and "at" not in first[1]:
                for d in (5, 10, 20, 35, 50, 70, 100):
                    if first[0] + 30 * d < end:
                        put((first[0] + 30 * d, dict(first[1], at={"tick": first[0] + 30 * d})), drop=first[1])
        return out

    def mend(self, best, rounds=6):
        """For squads that leak only a few, change actions during the battle and improve step by step. When a batch brings an improvement, continue from it"""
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
            for x in sorted(got + best, key=score):  # Keep at most two for the same operators
                seen[who(x)] += 1
                if seen[who(x)] <= 2:
                    better.append(x)
            best = better[:len(best)]
            if score(best[0])[:2] >= top:
                break
        return best

    def solve(self, most=2, spots=24, tries=400):
        """First find any: if one operator is not enough, try two, three and so on by estimate until something works. Then reduce: the remaining time is spent on using fewer operators"""
        s = self.stage
        self.say((f"{s['code']} {s['name']}: {len(self.foes)} enemies, {len(self.team)} operators on the roster" if EN else f"{s['code']} {s['name']}：{len(self.foes)} 只怪，名单 {len(self.team)} 人"))
        singles, got, found, self.closest = [], {n: [] for n in range(1, most + 1)}, [], None
        cuts = sorted({min(n, spots) for n in (6, 12, 24, spots)})
        few = max(3, len(self.foes) // 8)  # With only this many leaks there is still hope

        def fewer():  # How few operators might still work
            return len(found[0]["pick"]) - 1 if found else most

        def take(n, cs):  # Collect what has finished and see whether any had no leaks
            nonlocal found
            new = self.check([c for c in cs if self.clean(c)])
            all_ = {key(c): c for c in got[n] + cs if c["full"] and self.fine(c)}
            got[n] = sorted(all_.values(), key=score)
            if got[n]:
                self.closest = min([got[n][0]] + ([self.closest] if self.closest else []), key=score)
            if new:
                found = new
                self.say((f"{n} operators are enough: {', '.join(self.names(f) for f in new)}; {self.games} battles played" if EN else f"{n} 个人就够：{'、'.join(self.names(f) for f in new)}；打了 {self.games} 局"))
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
                self.say(("One operator: " if EN else "一个人：") + COMMA.join((f"{self.info[i]['name']} leaks {len(c['leak'])}" if EN else f"{self.info[i]['name']} 漏 {len(c['leak'])}") for i, c in sorted(best.items(), key=lambda x: score(x[1]))[:8]) + (f"; {self.games} battles played" if EN else f"；打了 {self.games} 局"))
            base = sorted(singles, key=score)
            for n in range(2, fewer() + 1):  # Choose by estimate alone, without waiting for the smaller squads to finish
                base = self.guess(base[:400], singles, tries)
                real = {who(c): c for c in reversed(got[n])}
                if base and take(n, self.play(base[:48 if n == 2 else 24], few + 6)):
                    break
                if self.left() < 0:
                    break
                base = sorted([real.get(who(t), t) for t in base] + got[n][:20], key=lambda c: (len(c["leak"]), c["rest"]) if "leak" in c else c["think"])  # Use the real result where there is one
        for n in range(2, most + 1):
            if got[n]:
                self.say((f"{n} operators: best leaks {len(got[n][0]['leak'])} ({self.names(got[n][0])})" if EN else f"{n} 个人：最好漏 {len(got[n][0]['leak'])}（{self.names(got[n][0])}）"))
        while self.left() > 0 and fewer() > 0:  # Tuning: if there is an answer already, start with one operator fewer; otherwise start with the one that leaks least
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
                self.say((f"  {n} operators, fine-tuned: leaks {before[0]} → {after[0]} ({self.names(got[n][0])}); {self.games} battles played" if EN else f"  {n} 个人，细调：漏 {before[0]} → {after[0]}（{self.names(got[n][0])}）；打了 {self.games} 局"))
            if not ok and after[:2] >= before[:2]:
                self.stuck.add(n)
        self.say((f"{self.games} battles in total" if EN else f"共 {self.games} 局"))
        return found

    @staticmethod
    def apart(cs):
        """Keep only the best one for each squad"""
        out, seen = [], set()
        for c in sorted(cs, key=score):
            if who(c) not in seen:
                seen.add(who(c))
                out.append(c)
        return out

    def check(self, wins, keep=5):
        """Re-check plans without leaks and sort by stability; keep one per squad"""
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

    # ---------- describing ----------
    def tell(self, f):
        """Steps for people to read"""
        return (f"{len(f['pick'])} operators, passes {f['stable']} of {SEEDS} seeds: " if EN else f"{len(f['pick'])} 人，{SEEDS} 个种子过了 {f['stable']} 个：") + describe(f["job"], f["result"])

    def report(self, found):
        """For storing"""
        c = self.closest
        near = {"leaks": len(c["leak"]), "who": self.names(c), "plan": self.job(c)} if c and not found else None
        return {"stage": self.stage["id"], "code": self.stage["code"], "name": self.stage["name"], "enemies": len(self.foes), "battles": self.games, "seconds": round(time.time() - self.began), "found": [{"operators": len(f["pick"]), "text": self.tell(f), "seeds_passed": f["stable"], "plan": f["job"]} for f in found], "closest": near}


def body(text):
    """Drop the \"n operators, passes …\" part of a stored description, in either language"""
    return re.split("：|: ", text, maxsplit=1)[1]


def describe(job, result):
    """Describe a battle as steps a person can follow. Times come from this battle; being off by seconds in the real game is fine"""
    say = {"deploy": lambda e: (f"{M.name_of(e[2])} at ({e[3][0]},{e[3][1]}) facing {M.ARROW[e[4]]}" if EN else f"{M.name_of(e[2])} 放 ({e[3][0]},{e[3][1]}) 朝{M.ARROW[e[4]]}"), "withdraw": lambda e: (f"withdraw {M.name_of(e[2])}" if EN else f"撤 {M.name_of(e[2])}"), "skill": lambda e: (f"{M.name_of(e[2])} uses skill" if EN else f"{M.name_of(e[2])} 开技能"),
           "hold": lambda e: (f"hold the skill of {M.name_of(e[2])}" if EN else f"{M.name_of(e[2])} 的技能先留着"), "free": lambda e: (f"release the skill of {M.name_of(e[2])}" if EN else f"{M.name_of(e[2])} 的技能照常放")}
    auto = {a["unit"]: a.get("busy") for a in job["actions"] if a["op"] == "skill" and a.get("auto")}
    lines = [(f"{e[0] / 30:.0f} s {say[e[1]](e)}" if EN else f"第 {e[0] / 30:.0f} 秒 {say[e[1]](e)}") for e in result["events"] if e[1] in say and not (e[1] == "skill" and e[2] in auto)]
    which = COMMA.join((f"{M.name_of(u['id'])} with skill {u['skill_index'] + 1}" if EN else f"{M.name_of(u['id'])} 带{u['skill_index'] + 1}技能") for u in job["squad"] if u.get("skill_index", -1) >= 0)
    busy, always = LIST.join(M.name_of(u) for u, b in auto.items() if b), LIST.join(M.name_of(u) for u, b in auto.items() if not b)
    rest = SEMI.join(filter(None, [busy and busy + (": skill when it is ready and a target is being hit" if EN else " 的技能打到人了、技力好了就开"), always and always + (": skill whenever it is ready" if EN else " 的技能好了就开")]))
    dot = ". " if EN else "。"
    return SEMI.join(lines) + dot + which + (dot + rest if rest else "")


def tried(job):
    """Normal life points, no leaks, 10 other seeds. Returns how many passed and the first result that passed"""
    rs = M.pool().run([dict(job, seed=s, stop={"tick": LONG, "leak": 1}, detail="brief") for s in range(1, SEEDS + 1)])
    good = [r for r in rs if r.get("result") == "WIN" and not r["leaks"] and not r.get("engine_errors")]
    return len(good), (good or rs)[0]


def add(files, folder):
    """Store hand-written plans. Those passing less than half of the seeds are rejected; per stage keep the one with fewer operators, and the more stable one on a tie"""
    ok = True
    for job in [j for f in files for j in read_jobs(f)]:
        job = {k: v for k, v in job.items() if k in ("stage", "squad", "actions", "runes")}
        if any(a["op"] in ("set_cost", "set_life", "fill_sp") for a in job["actions"]):
            raise M.Bad(("The plan contains test-only actions (set_cost, set_life, fill_sp)" if EN else "方案里有只给测试用的操作（set_cost、set_life、fill_sp）"))
        s, (n, r) = M.find_stage(job["stage"]), tried(job)
        print((f"{s['code']} {s['name']}: {len(job['squad'])} operators, passes {n} of {SEEDS} seeds" if EN else f"{s['code']} {s['name']}：{len(job['squad'])} 人，{SEEDS} 个种子过了 {n} 个") + ("" if n >= SEEDS // 2 else (f", not added. {r['result'] if 'error' not in r else r['error']}" if EN else f"，不收。{r['result'] if 'error' not in r else r['error']}")), flush=True)
        if n < SEEDS // 2:
            ok = False
            continue
        file = Path(folder) / (s["id"].replace("/", "_") + ".json")
        old = json.loads(file.read_text(encoding="utf-8")) if file.exists() else {"stage": s["id"], "code": s["code"], "name": s["name"], "found": []}
        one = {"operators": len(job["squad"]), "text": (f"{len(job['squad'])} operators, passes {n} of {SEEDS} seeds: " if EN else f"{len(job['squad'])} 人，{SEEDS} 个种子过了 {n} 个：") + describe(job, r), "seeds_passed": n, "plan": job}
        old["found"] = sorted(old["found"] + [one], key=lambda f: (f["operators"], -f["seeds_passed"]))[:5]
        file.parent.mkdir(parents=True, exist_ok=True)
        file.write_text(json.dumps(old, ensure_ascii=False, indent=1), encoding="utf-8")
    table(folder)
    return ok


def check(folder):
    """Replay the first stored plan of each stage"""
    bad = total = 0
    for p in sorted(Path(folder).glob("*.json")):
        r = json.loads(p.read_text(encoding="utf-8"))
        if r["found"]:
            f = r["found"][0]
            n, _ = tried(f["plan"])
            total += 1
            bad += n < SEEDS // 2
            print((f"{r['code']} {r['name']}: {f['operators']} operators, {n}/{SEEDS}" if EN else f"{r['code']} {r['name']}：{f['operators']} 人，{n}/{SEEDS}") + ("" if n == f["seeds_passed"] else (f" (stored as {f['seeds_passed']})" if EN else f"（存的是 {f['seeds_passed']}）")) + ("" if n >= SEEDS // 2 else ("  failed" if EN else "  没过")), flush=True)
    print((f"{total} stages with a plan, {total - bad} passed the recheck" if EN else f"{total} 关有方案，{total - bad} 关复查通过"))
    return not bad


def table(folder):
    """Put the stored results into a table"""
    rows = [json.loads(p.read_text(encoding="utf-8")) for p in sorted(Path(folder).glob("*.json"))]
    lines = [("| Stage | Operators | How | Stability |" if EN else "| 关卡 | 人数 | 打法 | 稳不稳 |"), "|---|---|---|---|"]
    for r in rows:
        f = r["found"][0] if r["found"] else None
        if f:
            lines.append((f"| {r['code']} {r['name']} | {f['operators']} | {body(f['text'])} | {f['seeds_passed']}/{SEEDS} |" if EN else f"| {r['code']} {r['name']} | {f['operators']} | {body(f['text'])} | {f['seeds_passed']}/{SEEDS} |"))
        else:
            lines.append((f"| {r['code']} {r['name']} | none found | {('closest: ' + r['closest']['who'] + ', leaks ' + str(r['closest']['leaks'])) if r.get('closest') else ''} | |" if EN else f"| {r['code']} {r['name']} | 没找到 | {('最接近：' + r['closest']['who'] + '，漏 ' + str(r['closest']['leaks'])) if r.get('closest') else ''} | |"))
    done = [r for r in rows if r["found"]]
    (Path(folder) / ("plans.md" if EN else "方案表.md")).write_text((f"{len(rows)} stages, plans found for {len(done)}.\n\n" if EN else f"共 {len(rows)} 关，找到 {len(done)} 关。\n\n") + "\n".join(lines) + "\n", encoding="utf-8")
    return len(rows), len(done)


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("stage", nargs="*")
    ap.add_argument("--all", metavar=("PREFIX" if EN else "前缀"), help=("run every stage whose id starts with this (normal difficulty only)" if EN else "编号以它开头的关全跑（只跑普通难度）"))
    ap.add_argument("--add", nargs="+", metavar=("FILE" if EN else "文件"), help=("add hand-written plans; needs -o" if EN else "收录手写的方案，要配合 -o"))
    ap.add_argument("--check", metavar=("FOLDER" if EN else "文件夹"), help=("replay stored plans" if EN else "重打存着的方案"))
    ap.add_argument("-n", type=int, default=2, help=("most operators to use" if EN else "最多几个人"))
    ap.add_argument("--roster", help=("roster file" if EN else "名单文件"))
    ap.add_argument("--runes", nargs="*", default=[])
    ap.add_argument("--spots", type=int, default=24, help=("positions to try per operator" if EN else "每个干员试几个站位"))
    ap.add_argument("--tries", type=int, default=400, help=("most combinations to try per round" if EN else "每一轮组合最多试几种"))
    ap.add_argument("--seconds", type=int, default=600, help=("time limit per stage, in seconds" if EN else "每关最多花多久"))
    ap.add_argument("-o", help=("store plans in this folder, one file per stage; existing ones are skipped" if EN else "把方案存到这个文件夹，每关一个文件；已经有的跳过"))
    a = ap.parse_args()
    if a.check or a.add:
        ok = check(a.check) if a.check else add(a.add, a.o or ap.error(("--add needs -o" if EN else "--add 要配合 -o")))
        M.rest()
        sys.exit(not ok)
    roster = json.loads(Path(a.roster).read_text(encoding="utf-8")) if a.roster else None
    names = list(a.stage)
    if a.all:
        names += [s["id"] for s in M.all_stages() if s["id"].startswith(a.all) and s["difficulty"] == "NORMAL"]
    if not names:
        ap.error(("give a stage, or --all" if EN else "要写关卡，或者 --all"))
    for name in names:
        t, file = time.time(), a.o and Path(a.o) / (M.find_stage(name)["id"].replace("/", "_") + ".json")
        if file and file.exists():
            continue
        s = Solver(name, roster, a.runes, lambda x: print(x, flush=True), a.seconds)
        found = s.solve(a.n, a.spots, a.tries)
        for f in found:
            print("  " + s.tell(f), flush=True)
        print(("Nothing found" if EN else "没找到") if not found else "", (f"took {time.time() - t:.0f} s" if EN else f"用时 {time.time() - t:.0f} 秒"), flush=True)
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
