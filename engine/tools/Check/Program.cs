// Function by function check. Usage:
//   Check sample.bin[.gz] or folder… [--lane B] [--only address or part of a name,…] [--show 5] [--jobs 4] [--all] [--report folder]
// For each sample: load the memory before the call from the original engine into C# classes, run the translated function, then compare every field with the memory after the original call.
// Calls are nested, and nested ones cannot be checked in the same pass, so a file is read several times, one process per pass.
// Once a function matched 6 samples it is not checked again (--all checks everything), so later files go faster.
using System.Collections.Concurrent; using System.Diagnostics; using System.Reflection; using System.Text; using System.Text.Json;
using Check;
Console.OutputEncoding = Encoding.UTF8; var files = new List<string>(); string only = null, lane = null, child = null, report = null, ids = null; int show = 3, jobs = Math.Clamp(Environment.ProcessorCount / 2, 1, 4); var skip = new HashSet<string>(); bool all = false;
for (int i = 0; i < args.Length; i++)
    switch (args[i])
    {
        case "--only": only = args[++i]; break; case "--lane": lane = args[++i]; break; case "--show": show = int.Parse(args[++i]); break; case "--jobs": jobs = int.Parse(args[++i]); break; case "--all": all = true; break; case "--report": report = args[++i]; break;
        case "--child": child = args[++i]; break; case "--ids": ids = args[++i]; break; case "--skip": foreach (var s in args[++i].Split(',')) skip.Add(s); break;
        default: if (Directory.Exists(args[i])) files.AddRange(Directory.GetFiles(args[i], "*.bin*").OrderBy(x => x)); else files.Add(args[i]); break;
    }
var root = new DirectoryInfo(AppContext.BaseDirectory); while (root != null && !File.Exists(Path.Combine(root.FullName, "need.tsv"))) root = root.Parent; var eng = root.FullName;
var lanes = new Dictionary<uint, (string lane, string file, string fn)>(); foreach (var l in File.ReadLines(Path.Combine(eng, "need.tsv")).Skip(1)) { var a = l.Split('\t'); lanes.TryAdd(Convert.ToUInt32(a[4], 16), (a[0], a[2], a[3])); }
var keep = Path.Combine(eng, "notes", "protected.tsv"); if (File.Exists(keep)) foreach (var l in File.ReadLines(keep).Skip(1)) skip.Add(l.Split('\t')[1]); // Functions touching protected fields are not checked
if (child != null) { int code = 0; var th = new Thread(() => code = new Runner(files[0], skip, lanes, child, File.ReadAllText(ids).Split(',').Select(uint.Parse).ToHashSet(), all).Go(), 512 << 20); th.Start(); th.Join(); return code; }

var clock = Stopwatch.StartNew(); var res = new Dictionary<uint, Res>(); var todo = new ConcurrentQueue<string>(files); int samples = 0, passes = 0, took = 0; var dead = new ConcurrentDictionary<string, byte>(skip.Select(x => new KeyValuePair<string, byte>(x, 0)));
bool Want(uint r)
{
    if (skip.Contains(r.ToString("x"))) return false;
    if (lane != null && !(lanes.TryGetValue(r, out var q) && lane.Contains(q.lane)) || only != null && !only.Split(',').Any(w => w.TrimStart('0').TrimStart('x') == r.ToString("x") || lanes.TryGetValue(r, out var q2) && q2.fn.Contains(w))) return false;
    return all || !res.TryGetValue(r, out var x) || !(x.Ok >= 6 && x.Bad == 0 || x.Bad >= 4 || x.Waiting >= 2 || x.Raw > 0 || x.Crash > 0);
}
Parallel.For(0, jobs, _ =>
{
    while (todo.TryDequeue(out var f))
    {
        var scan = GrabFile.Scan(f); var name = Path.GetFileName(f).Split('.')[0]; var groups = new List<List<uint>>(); // Pick the samples still needed and put nested ones into different passes
        lock (res) { samples += scan.Count / 2; var st = new Stack<bool>(); int d = 0; foreach (var (id, rva, enter) in scan) { if (enter) { bool w = Want(rva); st.Push(w); if (w) { if (groups.Count == d) groups.Add(new()); groups[d++].Add(id); took++; } } else if (st.Pop()) d--; } }
        foreach (var g in groups)
            for (int round = 0; round < 200; round++)
            {
                lock (res) if (round == 0) passes++; var log = Path.GetTempFileName(); var list = Path.GetTempFileName(); File.WriteAllText(list, string.Join(",", g)); var psi = new ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = false, RedirectStandardError = true }; if (Path.GetFileNameWithoutExtension(Environment.ProcessPath) == "dotnet") psi.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);
                void Arg(params string[] a) { foreach (var x in a) psi.ArgumentList.Add(x); } Arg(f, "--child", log, "--ids", list); if (all) Arg("--all"); if (!dead.IsEmpty) Arg("--skip", string.Join(",", dead.Keys));
                psi.Environment["DOTNET_gcServer"] = "0"; psi.Environment["DOTNET_gcConcurrent"] = "0"; using var p = Process.Start(psi); var err = p.StandardError.ReadToEnd(); p.WaitForExit(); uint last = 0, lastId = 0; bool done = false; var part = new Dictionary<uint, Res>();
                foreach (var l in File.ReadLines(log)) { var a = l.Split('\t'); if (a[0] == "begin") { last = Convert.ToUInt32(a[1], 16); lastId = uint.Parse(a[2]); } else if (a[0] == "end") done = true; else if (a[0] == "result") { uint r = Convert.ToUInt32(a[1], 16); if (!part.TryGetValue(r, out var x)) part[r] = x = new Res { Name = a[2] }; x.Add(a[3], a.Length > 4 ? JsonSerializer.Deserialize<string[]>(a[4]) : null, a.Length > 5 ? a[5] : null, name); last = 0; } else if (a[0] == "info" && Environment.GetEnvironmentVariable("CHECK_INFO") != null) Console.WriteLine(a[1]); }
                File.Delete(log); File.Delete(list);
                lock (res)
                {
                    foreach (var (r, x) in part) if (res.TryGetValue(r, out var y)) y.Merge(x); else res[r] = x; if (done) break; if (last == 0) { int at = lastId == 0 ? -1 : g.IndexOf(lastId); Console.WriteLine((Lang.En ? $"  the checker itself crashed ({name}), exit code {p.ExitCode}" : $"  核对程序自己崩了（{name}），退出码 {p.ExitCode}") + (at < 0 ? (Lang.En ? ", pass skipped" : "，这一遍跳过") : (Lang.En ? ", continuing after it" : "，接着往后核")) + (err.Length > 0 ? "\n" + err[^Math.Min(err.Length, 1500)..] : "")); if (at < 0 || at + 1 >= g.Count) break; g.RemoveRange(0, at + 1); continue; }
                    var nm = part.TryGetValue(last, out var z) ? z.Name : lanes.TryGetValue(last, out var q) ? q.fn : "?"; dead[last.ToString("x")] = 0; if (!res.TryGetValue(last, out var y2)) res[last] = y2 = new Res { Name = nm }; g.RemoveRange(0, g.IndexOf(lastId) + 1); /* skip what was already checked */ Console.WriteLine((Lang.En ? $"  crash: 0x{last:x} {nm} ({name}), {clock.Elapsed.TotalSeconds:0} s" : $"  崩：0x{last:x} {nm}（{name}），{clock.Elapsed.TotalSeconds:0} 秒"));  y2.Add("CRASH", new[] { p.ExitCode == 77 ? (Lang.En ? "not finished after 10 s: endless loop" : "跑了 10 秒还没完：死循环") : (Lang.En ? "process crashed, most likely endless recursion, exit code " : "进程崩溃，多半是无限递归，退出码 ") + p.ExitCode }, null, name);
                }
            }
        lock (res) Console.WriteLine((Lang.En ? $"{name}  {groups.Count} passes, {clock.Elapsed.TotalSeconds:0} s so far: ok {res.Values.Count(x => x.State == "OK")}, wrong {res.Values.Count(x => x.State is "WRONG" or "CRASH")}, waiting {res.Values.Count(x => x.State == "WAIT")}" : $"{name}　{groups.Count} 遍，累计 {clock.Elapsed.TotalSeconds:0} 秒：对 {res.Values.Count(x => x.State == "OK")}，不对 {res.Values.Count(x => x.State is "WRONG" or "CRASH")}，等 {res.Values.Count(x => x.State == "WAIT")}"));
    }
});
Console.WriteLine((Lang.En ? $"{samples} samples in {files.Count} files, {took} looked at, {passes} passes" : $"{files.Count} 个文件里 {samples} 份样本，看了 {took} 份，{passes} 遍"));
var by = res.GroupBy(x => x.Value.State).ToDictionary(x => x.Key, x => x.ToList()); int N(string s) => by.TryGetValue(s, out var l) ? l.Count : 0; string LaneOf(uint r) => lanes.TryGetValue(r, out var q) ? q.lane : "-";
IEnumerable<string> Wrong(string l, int n) { foreach (var (r, x) in res.Where(x => x.Value.State is "WRONG" or "CRASH" && (l == null || LaneOf(x.Key) == l)).OrderBy(x => lanes.TryGetValue(x.Key, out var q) ? q.lane + q.file : "~").ThenBy(x => x.Key)) { var w = lanes.TryGetValue(r, out var q) ? $"{q.lane} {q.file}.cs" : ""; yield return (Lang.En ? $"✗ 0x{r:x} {x.Name}  {w}  ok {x.Ok} wrong {x.Bad} ({string.Join(" ", x.From.Take(4))})" : $"✗ 0x{r:x} {x.Name}　{w}　对 {x.Ok} 错 {x.Bad}（{string.Join(" ", x.From.Take(4))}）"); foreach (var d in x.Diffs.Take(n)) yield return "    " + d; } }
foreach (var l in Wrong(null, show)) Console.WriteLine(l);
if (by.TryGetValue("WAIT", out var wait)) { Console.WriteLine((Lang.En ? "— waiting for other functions to be translated first:" : "— 要等别的函数先翻好：")); foreach (var g in wait.GroupBy(x => x.Value.Wait).OrderByDescending(x => x.Count()).Take(40)) Console.WriteLine((Lang.En ? $"    {g.Key}  blocks {g.Count()}: " : $"    {g.Key}　卡住 {g.Count()} 个：") + string.Join(" ", g.Take(6).Select(x => x.Value.Name.Split("::")[^1])) + (g.Count() > 6 ? " …" : "")); }
Console.WriteLine((Lang.En ? $"all ok {N("OK")}, wrong {N("WRONG")}, crashed {N("CRASH")}, waiting for other functions {N("WAIT")}, not translated {N("TODO")}, took {clock.Elapsed.TotalSeconds:0} s" : $"全对 {N("OK")}，不对 {N("WRONG")}，崩 {N("CRASH")}，等别的函数 {N("WAIT")}，自己还没翻 {N("TODO")}，用了 {clock.Elapsed.TotalSeconds:0} 秒")); var dir = Path.Combine(eng, "out"); Directory.CreateDirectory(dir);
File.WriteAllLines(Path.Combine(dir, lane == null && only == null ? "check.tsv" : $"check-{lane ?? "part"}.tsv"), res.OrderBy(x => x.Key).Select(x => $"{x.Key:x}\t{x.Value.State}\t{x.Value.Ok}\t{x.Value.Bad}\t{x.Value.Name}\t{LaneOf(x.Key)}\t{x.Value.Wait}\t{string.Join(" ｜ ", x.Value.Diffs.Take(3))}"));
if (report != null)
{
    Directory.CreateDirectory(report);
    foreach (var l in lanes.Values.Select(x => x.lane).Distinct().OrderBy(x => x))
    {
        var mine = res.Where(x => LaneOf(x.Key) == l).ToList(); int C(string s) => mine.Count(x => x.Value.State == s); int total = lanes.Count(x => x.Value.lane == l);
        File.WriteAllLines(Path.Combine(report, l + ".md"), new[] { (Lang.En ? $"# Function check, lane {l}" : $"# {l} 线逐函数核对"), "", (Lang.En ? $"Compared with real calls of the original engine. {total} addresses on the list: all ok {C("OK")}, wrong {C("WRONG")}, crashed {C("CRASH")}, waiting for other functions {C("WAIT")}, not translated {C("TODO")}, no samples {total - mine.Count}." : $"拿原版引擎的真实调用比的。清单 {total} 个地址：全对 {C("OK")}，不对 {C("WRONG")}，崩 {C("CRASH")}，要等别的函数 {C("WAIT")}，没翻 {C("TODO")}，没取到样本 {total - mine.Count}。"), "", (Lang.En ? "The grab files with failures are in brackets after each entry. `original` is the value after the original engine's call, `ours` the value after running the C#. Fix these first, then translate new ones." : "每条后面括号里是出错的取证文件。`原版` 是原版引擎调用之后的值，`我们` 是跑完 C# 之后的值。先改这些，再翻新的。"), "" }.Concat(Wrong(l, 6)));
    }
}
return N("WRONG") + N("CRASH") > 0 ? 1 : 0;

sealed class Res
{
    public string Name, Wait = ""; public int Ok, Bad, Waiting, Raw, Crash; public List<string> Diffs = new(); public SortedSet<string> From = new();
    public string State => Crash > 0 ? "CRASH" : Bad > 0 ? "WRONG" : Ok > 0 ? "OK" : Waiting > 0 ? "WAIT" : "TODO";
    public void Add(string s, string[] d, string w, string from) { switch (s) { case "OK": Ok++; break; case "WRONG": Bad++; From.Add(from); if (d != null && Diffs.Count < 60) Diffs.AddRange(d); break; case "WAIT": Waiting++; Wait = w ?? Wait; break; case "TODO": Raw++; break; default: Crash++; From.Add(from); Diffs.AddRange(d); break; } }
    public void Merge(Res x) { Ok += x.Ok; Bad += x.Bad; Waiting += x.Waiting; Raw += x.Raw; Crash += x.Crash; Diffs.AddRange(x.Diffs); From.UnionWith(x.From); if (x.Wait != "") Wait = x.Wait; }
}
