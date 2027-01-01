"""离线原版引擎的命令行和 Python 接口。先跑一次 prepare.py。

  python arksim.py selftest                                    装好以后先跑这个：核对结果、快照能不能用、速度
  python arksim.py run 方案.json [-j 进程数] [-o 结果.jsonl]   跑方案；文件里可以是一个对象、一个数组，或一行一个
  python arksim.py ask '{"op":"stages","match":"0-1"}'         查资料
  python arksim.py bench 200 -j 8                              量速度（200 局，8 个进程）
  python arksim.py check [编号…] [-j 2]                        和实机录像逐字节核对

不写 -j 就按处理器和空闲内存自动定。Python 里用：
  from arksim import Pool
  with Pool() as p:
      results = p.run(jobs)          # jobs 可以有几万个；开头相同的部分只打一次
"""
import argparse
import ctypes
import json
import os
import subprocess
import sys
import threading
import time
from pathlib import Path

import tables

HERE = Path(__file__).resolve().parent
RUN, LOGS = HERE / "run", HERE / "logs"
WINE = os.environ.get("ARKSIM_WINE", "").split()  # 只在 Linux 上调试时用
FLAGS = getattr(subprocess, "BELOW_NORMAL_PRIORITY_CLASS", 0) | getattr(subprocess, "CREATE_NO_WINDOW", 0)
ENGINE_GB = 1.5  # 一个引擎进程要的内存：起步 1.1，跑过几十名干员、存着快照的时候会到这么多
FULL_MB = 2000  # 换过很多不同的干员、关卡以后，内存会慢慢涨；涨到这么多就在两批之间换一个新进程
NOFORK = RUN / "nofork"  # 有这个文件就不用快照：结果一样，只是慢


def free_gb():
    if os.name != "nt":
        return next(int(l.split()[1]) / 1048576 for l in open("/proc/meminfo") if l.startswith("MemAvailable"))

    class Status(ctypes.Structure):
        _fields_ = [("size", ctypes.c_uint32), ("load", ctypes.c_uint32)] + [(k, ctypes.c_uint64) for k in ("total", "avail", "total_page", "avail_page", "total_virtual", "avail_virtual", "ext")]
    m = Status(size=ctypes.sizeof(Status))
    ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(m))
    return min(m.avail, m.avail_page) / 2**30


def how_many(want=None):
    """开几个进程合适：不写就按物理核数；内存不够就少开"""
    room = max(1, int((free_gb() - 1) / ENGINE_GB))
    count = want or max(1, (os.cpu_count() or 2) // 2)
    if want and count > room:
        print(f"空闲内存只够开 {room} 个，不开 {want} 个", file=sys.stderr)
    return min(count, room)


class Stop(Exception):
    """没法继续，要告诉用户原因"""


def path(p):
    return ("Z:" if WINE else "") + str(p)


def located(plan):
    """关卡写的是文件的话，换成完整路径"""
    s = str(plan.get("stage", ""))
    return dict(plan, stage=path(Path(s).resolve())) if s.endswith(".json") and not s.startswith("Z:") else plan


def game_is_open():
    if WINE:
        return False
    r = subprocess.run(["tasklist", "/FI", "IMAGENAME eq Arknights.exe", "/NH"], capture_output=True, text=True, errors="replace", creationflags=FLAGS)
    return "Arknights.exe" in r.stdout


def launch(name, env, **pipes):
    """开一个引擎进程。没有窗口，不联网，不写游戏目录。"""
    if not (RUN / "arksim.exe").exists():
        raise Stop("还没有准备运行目录，先跑 prepare.py")
    if game_is_open():
        raise Stop("游戏开着。先关掉游戏，离线引擎不和它同时跑")
    LOGS.mkdir(exist_ok=True)
    env = {**(dict(HOME=os.environ["HOME"], PATH=os.environ["PATH"], DISPLAY=os.environ["DISPLAY"], WINEPREFIX=os.environ["WINEPREFIX"], WINEDEBUG="-all", **{k: v for k, v in os.environ.items() if k.startswith("ARK_")}) if WINE else os.environ),
           **({"ARK_NOFORK": "1"} if NOFORK.exists() else {}), "ARK_LOG": path(LOGS / f"{name}.log"), "ARK_ENGINELOG": path(LOGS / f"{name}.unity.log"), "ARK_MISSING": path(LOGS / "missing.txt"), "ARK_LEVELS": path(HERE / "levels"), **env}
    return subprocess.Popen([*WINE, str(RUN / "arksim.exe"), "-batchmode", "-nographics", "-job-worker-count", "0", "-logFile", path(LOGS / f"{name}.unity.log")],
                            cwd=RUN, env=env, stderr=subprocess.DEVNULL, creationflags=FLAGS, **pipes)


class Engine:
    """一个常驻的引擎进程：一行一个请求，一行一个结果。"""

    def __init__(self, name="engine", fork=True):
        self.name, self.fork, self.crashes, self.good, self.mb = f"{os.getpid()}-{name}", fork, 0, 0, 0
        self.start()

    def start(self):
        self.p = launch(self.name, {"ARK_SERVE": "1", **({} if self.fork else {"ARK_NOFORK": "1"})}, stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True, encoding="utf-8", errors="replace")

    def send(self, request):
        line = json.dumps(request, ensure_ascii=False) + "\n"
        try:
            self.p.stdin.write(line)
            self.p.stdin.flush()
        except OSError:  # 闲着的时候没了（比如内存不够被系统关掉）：换一个新的再发
            self.replace()
            self.p.stdin.write(line)
            self.p.stdin.flush()

    def receive(self, limit=600):
        """一个结果；进程没了，或者 10 分钟没动静，就返回 None，并换一个新进程。"""
        watchdog = threading.Timer(limit, self.p.kill)
        watchdog.start()
        line = self.p.stdout.readline()
        watchdog.cancel()
        if line:
            self.good += 1
            r = json.loads(line)
            self.mb = r.pop("mb", self.mb)
            return r
        self.replace()
        return None

    def replace(self):
        """进程没了：存好日志，换一个新的。没打几局就崩，多半和快照有关，之后就不用快照；偶尔一次，或者是被系统关掉的（退出码是负数），照旧用"""
        self.p.wait()
        self.crashes += 1
        log = LOGS / f"{self.name}.log"
        self.crash = LOGS / f"crash-{int(time.time())}-{self.name}.log"
        text = log.read_text(encoding="utf-8", errors="replace") if log.exists() else ""
        self.crash.write_text(text, encoding="utf-8")
        if "步骤 布阵" not in text:
            raise Stop(f"引擎起不来（退出码 {self.p.returncode}），日志 {self.crash}")
        print(f"引擎进程没了（退出码 {self.p.returncode}），日志 {self.crash}。换新进程接着跑", file=sys.stderr)
        self.fork, self.good = self.fork and (self.p.returncode < 0 or self.good >= 50), 0
        self.start()

    def ask(self, request):
        self.send(located(request))
        return tables.complete(request, self.receive() or {"id": request.get("id"), "error": f"引擎进程崩溃，日志 {self.crash}"})

    def batch(self, jobs):
        """jobs：编号 → 方案。逐个给出 (编号, 结果)。中途崩了就换新进程接着跑；再崩，剩下的一个一个单独跑。"""
        if self.mb > FULL_MB:
            self.close()
            self.mb = 0
            self.start()
        left = dict(jobs)
        for _ in range(2):
            if not left:
                return
            self.send({"op": "batch", "plans": [dict(located(j), id=i) for i, j in left.items()]})
            while left:
                r = self.receive()
                if r is None:
                    break
                if "id" not in r or r["id"] not in left:  # 整批被拒绝
                    for i in left:
                        yield i, dict(r)
                    return
                left.pop(r["id"])
                yield r["id"], r
        for i, j in left.items():
            yield i, self.ask(dict(j, op="run"))

    def close(self):
        if self.p.poll() is None:
            try:
                self.p.stdin.write('{"op":"quit"}\n')
                self.p.stdin.close()
            except OSError:
                pass
            self.p.wait()
        for tail in (".log", ".unity.log"):
            (LOGS / (self.name + tail)).unlink(missing_ok=True)


def order(plan):
    """开头相同的方案排在一起，引擎就能从分叉的地方接着打。自动技能算在放那个人的那一步里，放下之前它不起作用。"""
    acts, steps, here = plan.get("actions", []), [], set()
    auto = [a for a in acts if a.get("auto")]
    for a in acts:
        if not a.get("auto"):
            new = a["op"] == "deploy" and a["unit"] not in here
            here |= {a["unit"]} if new else set()
            steps.append(json.dumps(a, sort_keys=True) + (json.dumps([b for b in auto if b.get("unit") in here]) if new else ""))
    return [json.dumps(plan.get(k)) for k in ("stage", "squad", "runes", "seed")] + [json.dumps([a for a in auto if a.get("unit") not in here])], steps


class Pool:
    """多开几个引擎，用到才开。一次给很多方案时自动排序、切段、分给各个进程。"""

    def __init__(self, count=None, fork=True):
        self.engines, self.fork = [None] * how_many(count), fork

    def engine(self, i):
        if self.engines[i] is None:
            self.engines[i] = Engine(f"e{i}", self.fork)
        return self.engines[i]

    def _each(self, work, ids):
        wrong = []

        def safe(i):
            try:
                work(i)
            except Exception as e:
                wrong.append(e)
        threads = [threading.Thread(target=safe, args=(i,), daemon=True) for i in ids]
        [t.start() for t in threads]
        [t.join() for t in threads]
        if wrong:
            raise wrong[0]

    def run(self, jobs, progress=None):
        """跑一组方案，结果按提交顺序返回。"""
        jobs = [dict(j, id=j.get("id", i)) for i, j in enumerate(jobs)]
        ranked = sorted(range(len(jobs)), key=lambda i: order(jobs[i]))
        # 开一个新引擎要几秒，方案少就不多开
        ready = [i for i, e in enumerate(self.engines) if e]
        ids = (ready + [i for i, e in enumerate(self.engines) if not e])[:max(len(ready), min(len(self.engines), -(-len(jobs) // 12)))]
        done, lock, taken = {}, threading.Lock(), 0

        def work(n):
            nonlocal taken
            while True:
                with lock:  # 一次拿一段：开始拿多些，越到后面越少，几个引擎就差不多同时干完
                    part = ranked[taken:taken + min(200, max(3, (len(ranked) - taken) // (len(ids) * 3)))]
                    taken += len(part)
                if not part:
                    return
                for i, r in self.engine(n).batch({k: jobs[k] for k in part}):
                    r["id"] = jobs[i]["id"]
                    with lock:
                        done[i] = r
                        if progress:
                            progress(len(done), len(jobs))
        self._each(work, ids)
        return [done[i] for i in range(len(jobs))]

    def ask(self, request):
        return self.engine(0).ask(request)

    def close(self):
        self._each(lambda i: self.engines[i].close(), [i for i, e in enumerate(self.engines) if e])
        self.engines = [None] * len(self.engines)

    def __enter__(self):
        return self

    def __exit__(self, *_):
        self.close()


def read_jobs(file):
    text = Path(file).read_text(encoding="utf-8").strip()
    try:
        j = json.loads(text)
        return j if isinstance(j, list) else [j]
    except json.JSONDecodeError:
        return [json.loads(line) for line in text.splitlines() if line.strip()]


def brief(r):
    if "error" in r:
        return f"{r.get('id')}：出错 {r['error']}"
    units = "；".join(f"{u['id']} 伤害{u['damage']:g} 治疗{u['heal']:g} 承伤{u['taken']:g} 击倒{u['kills']} 技能{u['skills']}次" + ("" if u["end"] == "ALIVE" else f" {u['end']}@{u['to']}") for u in r["units"])
    return f"{r.get('id')}：{r['result']} 剩余生命 {r['life']}/{r['life_max']} 漏怪 {r['leaks']} 击倒 {r['kills']}/{r['spawned']} 帧 {r['ticks']} 用时 {r['ms']} 毫秒｜{units}" + ("｜引擎有异常，结果可能不准" if r.get("engine_errors") else "")


# ---------- 和实机录像核对 ----------
ROOT = HERE.parent


def normal(line):
    """录像工具自己的 BattleEvent 21 号事件和战斗无关，去掉再比。"""
    r = json.loads(line)
    kept = [x for x in r["events"] if not (x.get("event") == 21 and "BattleEvent" in str(x.get("pool")))]
    if len(kept) != len(r["events"]):
        for n, x in enumerate(kept):
            x["seq"] = n
        r["events"] = kept
    return r


def recordings():
    """已授权的录像：编号 → 文件"""
    found = {}
    for m in sorted((ROOT / "traces/holdout").glob("manifest*.json")):
        found.update({k: ROOT / v["path"] for k, v in json.loads(m.read_text(encoding="utf-8")).items()})
    return found


def check(names, count):
    known = recordings()
    names = names or sorted(known)
    out = HERE / "out"
    out.mkdir(exist_ok=True)
    groups, started, same, frames = [names[i::count] for i in range(count)], time.time(), 0, 0
    procs = []
    for i, g in enumerate(groups):
        lines = [f"{path(job_file(k, known[k]))}\t{path(out / (k + '.jsonl'))}\n" for k in g]
        lst = out / f"list{i}.txt"
        lst.write_text("".join(lines), encoding="utf-8")
        procs.append(launch(f"check{i}", {"ARK_LIST": path(lst)}, stdout=subprocess.DEVNULL))
    for p in procs:
        p.wait()
    for k in names:
        mine, real = out / f"{k}.jsonl", known[k]
        n, bad = 0, None
        if mine.exists():
            with open(real, encoding="utf-8") as a, open(mine, encoding="utf-8") as b:
                for x, y in zip(a, b):
                    if x != y and normal(x) != normal(y):
                        bad = n
                        break
                    n += 1
                if bad is None and (a.readline() or b.readline()):
                    bad = f"{n}（长度不同）"
        else:
            bad = "没有输出"
        if bad is None:
            same += 1
            frames += n
            mine.unlink()
        else:
            print(f"hold{k}：第 {bad} 帧起不同")
    print(f"{same}/{len(names)} 局逐字节一致，共 {frames} 帧，{time.time() - started:.0f} 秒")
    return same == len(names)


def job_file(k, real):
    """录像时用的任务。编队以录像开头记的为准：先后不一定和任务文件里写的一样，有一局连人都录错过"""
    job = json.loads((ROOT / f"out/T117-local/jobs/hold{k.rstrip('0123456789')}.json").read_text(encoding="utf-8"))
    with open(real, encoding="utf-8") as f:
        deck = json.loads(f.readline())["header"]["initial_state"]["deck"]
    job["squad"] = [{a: b for a, b in u.items() if a != "uid"} for u in sorted(deck, key=lambda u: u["uid"])]
    p = HERE / "out" / f"job-{k}.json"
    p.write_text(json.dumps(job, ensure_ascii=False), encoding="utf-8")
    return p


def selftest():
    """新机器上先跑这个：结果和在 Linux 上跑出来的一样吗，快照能不能用，多快"""
    jobs, know = read_jobs(HERE / "examples" / "selftest.jsonl"), {r["id"]: r for r in read_jobs(HERE / "examples" / "selftest_expect.jsonl")}
    NOFORK.unlink(missing_ok=True)
    good = {}
    for name, fork in (("不用快照", False), ("用快照", True)):
        t = time.time()
        with Pool(1, fork) as p:
            p.run(jobs[:1])
            boot, t = time.time() - t, time.time()
            results = p.run(jobs)
            t, crashes = time.time() - t, p.engine(0).crashes
        bad = {}
        for r in results:
            diff = [k for k in {*r, *know[r["id"]]} if k != "ms" and r.get(k) != know[r["id"]].get(k)]
            if diff:
                bad[r["id"]] = r.get("error") or diff
        good[fork] = not bad and not crashes
        print(f"{name}：{len(jobs) - len(bad)}/{len(jobs)} 局结果一致，崩溃 {crashes} 次；启动加第一局 {boot:.1f} 秒，之后 {t:.1f} 秒，每秒 {len(jobs) / t:.1f} 局", flush=True)
        for i, d in list(bad.items())[:5]:
            print(f"   {i}：{d if isinstance(d, str) else '、'.join(d) + ' 不同'}")
    if good[False] and not good[True]:
        NOFORK.write_text("快照在这台机器上不能用，关掉了")
        print("快照在这台机器上不能用，已经关掉：以后结果照样对，只是慢一些。把 logs 文件夹交给写引擎的人")
    print("自检通过" if all(good.values()) else "自检没有全过")
    return all(good.values())


def bench(n, count):
    """两种都量：每局都不同（种子不同）；一批方案只有后半段不同"""
    one = json.loads((HERE / "examples" / "0-8.json").read_text(encoding="utf-8"))
    late = []
    for i in range(n):
        j = json.loads(json.dumps(one))
        j["id"], j["actions"][1]["at"] = i, {"tick": 1500 + 10 * i}
        late.append(j)
    t = time.time()
    with Pool(count) as p:
        size = len(p.engines)
        p.run([one] * size * 12)
        print(f"{size} 个进程，启动和热身 {time.time() - t:.1f} 秒", flush=True)
        for name, jobs in (("每局都不同", [dict(one, id=i, seed=i + 1) for i in range(n)]), ("只有后半段不同", late)):
            t = time.time()
            rs = p.run(jobs)
            t = time.time() - t
            ok = [r for r in rs if "error" not in r]
            print(f"{name}：{len(ok)}/{n} 局，共 {sum(r['ticks'] for r in ok)} 帧，{t:.1f} 秒，每秒 {len(ok) / t:.1f} 局", flush=True)


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("what", choices=("selftest", "run", "ask", "bench", "check"))
    ap.add_argument("args", nargs="*")
    ap.add_argument("-j", type=int, help=f"同时开几个进程，每个约占 {ENGINE_GB} GB 内存")
    ap.add_argument("-o", help="把完整结果写到文件，一行一个")
    a = ap.parse_args()
    if a.what == "selftest":
        sys.exit(0 if selftest() else 1)
    if a.what == "check":
        sys.exit(0 if check(a.args, how_many(a.j)) else 1)
    if a.what == "ask":
        with Pool(1) as p:
            print(json.dumps(p.ask(json.loads(a.args[0])), ensure_ascii=False, indent=1))
        return
    if a.what == "bench":
        return bench(int(a.args[0]) if a.args else 100, a.j)
    jobs = [j for f in a.args for j in read_jobs(f)]
    with Pool(a.j) as p, (open(a.o, "w", encoding="utf-8") if a.o else open(os.devnull, "w")) as o:
        for r in p.run(jobs, lambda n, m: print(f"\r{n}/{m}", end="", file=sys.stderr)):
            print(brief(r), flush=True)
            o.write(json.dumps(r, ensure_ascii=False) + "\n")


if __name__ == "__main__":
    try:
        main()
    except Stop as e:
        sys.exit(str(e))
