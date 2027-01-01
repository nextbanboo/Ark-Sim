using System.Diagnostics; using System.Reflection; using System.Text.Json; using System.Text.RegularExpressions;
namespace Check;

public sealed unsafe class Runner
{
    readonly string file; readonly HashSet<string> skip; readonly HashSet<uint> ids; readonly Dictionary<uint, (string lane, string file, string fn)> lanes; readonly StreamWriter log; long started; volatile bool running; readonly bool all; readonly Dictionary<uint, int> bad = new(), wait = new();
    public Runner(string f, HashSet<string> s, Dictionary<uint, (string, string, string)> n, string logPath, HashSet<uint> ids, bool all) { file = f; skip = s; lanes = n; this.ids = ids; this.all = all; log = new StreamWriter(logPath) { AutoFlush = true }; }
    // Classes that are only graphics, sound or UI: contents are not compared
    // Skeleton poses: battles do not look at real bones, only at how far the animation got and which events fired, so C# neither computes nor compares them
    static readonly Regex Pose = new(@"^Spine\.(Skeleton$|Bone$|Slot$|Animation$|Ik\w*$|Transform\w*$|Path\w*$|ExposedList|Attachments\.)|^Spine\.Unity\.(MeshGenerator|MeshRenderer|SkeletonRendererInstruction|DoubleBuffered)");
    static readonly Regex Wall = new(@"\.m_realPlayTime（|\._unscaled(Delta)?Time（|^DG\.Tweening\.Core\.TweenManager\.\w+ "); // Driven by real time
    static readonly Regex Quiet = new(@"^Torappu\.Battle\.(UI|Dialog)\.|^Torappu\.Battle\.Effects\.(?!Effect(\+|$))|^Torappu\.Battle\.(UIPluginTalent|CameraController|RangeLineEffectHandler|BattleAttackRangeController|ShadowController|SpineAnimatorRenderHelper|SpineAnimatorBatchUpdater|EffectWhenPlayAnimation|DitherIntensitySpineAnimatorBehaviour|BattleLogger|ExtraBattleLogDB|PreviewCursor|Abilities\.(UberEffectEmitter|RangeLineEffectEmitter))(\+|$)|^Torappu\.ObjectPool\.(PoolManager|GameObjectPool)(\+|$)|^Torappu\.Battle\.Projectiles\.(\w*EffectBehaviour|HarpoonRenderer|\w*Renderer\w*|FaceProjectileRotationToTargetDirection)(\+|$)|^UnityEngine\.(Material|Shader|Texture|Sprite|Mesh|Animator|Animation|Audio|Particle|Camera|Canvas|Renderer|LineRenderer|TrailRenderer|SkinnedMeshRenderer|RectTransform|UI\.|EventSystems\.|UIVertex)|^Torappu\.(UI|Audio|AVG|CharWord|Resource|Rendering|SafeArea|Fx|DataBind|Network|Setting)\.|^Torappu\.(Audio\w*|SafeAreaController|UISafeAreaMask|GlobalOptionsHolder)(\+|$)");
    static readonly Regex Data = new(@"^Torappu\.Battle\.Action\.|^Torappu\.(BuffData|BuffTemplateDBData|AttributesData|AttributesDeltaData|AttributeModifierData|EnemyDatabase|CharacterData|SkillDataBundle|LevelData|RangeData|TalentData|ActionNodeArray|SkillLevelData|CharWord\w*|Voice\w*|LevelScenePair|BattleEquipPack|PlayerAvatar\w*|TermDescriptionData|Skin\w*Data|TokenData|UniEquip\w*|Item\w*Data|Stage\w*Data|Zone\w*Data)");
    static bool DataIn(string n) { int i = n.IndexOf('<'); if (i < 0) return false; foreach (var x in n[(i + 1)..].Split(new[] { ',', '<', '>', '[', ']' }, StringSplitOptions.RemoveEmptyEntries)) if (Data.IsMatch(x)) return true; return false; } // Lists and dictionaries that hold data
    public int Go()
    {
        var g = new GrabFile(file); var h = new Heap(g) { IsQuiet = c => Quiet.IsMatch(c.CName) || Pose.IsMatch(c.CName), IsData = c => { var e = c.Kind is 3 or 4 ? g.Classes[(int)c.Elem] : c; return Data.IsMatch(e.CName) || (e.CName.StartsWith("System.Collections.Generic.") || e.CName.StartsWith("Torappu.ListDict")) && DataIn(e.Name); } }; var sw = Stopwatch.StartNew(); g.Next(h); h.Sync();
        log.WriteLine($"信息\t{Path.GetFileName(file)}：起始 {h.Img.Count} 个对象，装好用 {sw.ElapsedMilliseconds} 毫秒" + (h.Lost.Count > 0 ? $"；骨架里没有、当空壳的 {h.Lost.Count} 种" : "")); if (Environment.GetEnvironmentVariable("CHECK_LOST") != null) foreach (var (k, n) in h.Lost.OrderByDescending(x => x.Value).Take(3000)) log.WriteLine($"信息\t   {n} {k}");
        foreach (var (k, v) in h.NoKeys) log.WriteLine($"信息\t   键的 GetHashCode/Equals 还没翻（{v}），这种容器装不进来，用到它的函数会报错：{k}");
        var dog = new Thread(() => { while (true) { Thread.Sleep(500); if (running && Environment.TickCount64 - started > 10000) Environment.Exit(77); } }) { IsBackground = true }; dog.Start();
        void Leave(uint id) { while (g.Next(h)) if (g.Tag == 'X' && g.Sample == id) return; } // Keep reading until this call returns
        while (g.Next(h))
        {
            if (g.Tag != 'E' || !ids.Contains(g.Sample)) continue; uint me = g.Sample;
            var m = g.Methods[g.Mth]; uint rva = g.Rva; string hex = rva.ToString("x"), cls = g.Classes[(int)m.Cls].CName, name = cls.Replace("Torappu.Battle.", "").Replace("Torappu.", "") + "::" + m.Name;
            bool take = !skip.Contains(hex); var mb = take ? h.Fn.Find(m) : null; if (mb != null && (mb.GetCustomAttribute<VisualAttribute>() != null || mb.ContainsGenericParameters)) take = false; if (take && mb == null) { Put(rva, name, "没翻", null, null); take = false; }
            if (take && !all && (wait.ContainsKey(rva) || bad.GetValueOrDefault(rva) >= 3)) take = false; if (!take) continue; h.Sync();
            bool gone = false; object self = null; var a = new object[mb.GetParameters().Length]; int k = 0; var info = mb.GetParameters(); var argCls = new NCls[g.Args.Length]; UnityEngine.Time.Set(g.Time, g.FrameCount);
            for (int i = 0; i < g.Args.Length; i++) { var x = g.Args[i]; var c = argCls[i] = g.Classes[(int)x.Cls]; bool isThis = !m.Static && i == 0; var t = isThis ? mb.DeclaringType : info[k].ParameterType; if (t.IsByRef) t = t.GetElementType(); object v; fixed (byte* p = x.Raw) v = x.Raw.Length == 0 ? null : h.Boxed(t, p, x.Code, c); if (v != null && t.IsEnum && v.GetType() != t) v = Enum.ToObject(t, v); if (v == null && x.Kind == 0 && x.Raw.Length == 8 && (x.Code is 0x0e or 0x12 or 0x1c or 0x1d or 0x14 || c.Kind is 0 or 3 or 4 or 5 or 6) && BitConverter.ToUInt64(x.Raw) != 0) gone = true; /* there is something, but its class cannot be created */ if (isThis) self = v; else a[k++] = v; if (x.Raw.Length == 8 && x.Kind == 0) h.RootObj(BitConverter.ToUInt64(x.Raw), isThis ? "this" : info[k - 1].Name); }
            h.Sync(); // Arguments may bring in objects that were not loaded yet
            log.WriteLine("开始\t" + hex + "\t" + me); object ret = null; Exception err = null; started = Environment.TickCount64; running = true; h.Forget(); int frame = g.Frame, nth = g.Nth; if (!m.Static && self == null) { running = false; Leave(me); continue; } // The class is not in the skeleton, so it is not our concern
            NoImpl.Hit = null; if (gone || !Call.Fit(mb, self, a)) { running = false; Leave(me); continue; } /* the parameter's class is not in the skeleton */ try { if (mb is ConstructorInfo ci) ci.Invoke(self, a); else ret = Call.Do((MethodInfo)mb, self, a); } catch (TargetInvocationException e) { err = e.InnerException; } catch (Exception e) { err = e; } running = false; var args = g.Args; Leave(me);
            while (err is TypeInitializationException && err.InnerException != null) err = err.InnerException;
            if (err == null && NoImpl.Hit != null) err = NoImpl.Hit; if (err is NoImpl no) { if (no.Rva == (int)rva) Put(rva, name, "没翻", null, null); else { wait[rva] = 1; Put(rva, name, "等", null, lanes.TryGetValue((uint)no.Rva, out var w) ? $"{w.lane} 0x{no.Rva:x} {w.fn}" : $"0x{no.Rva:x}" + Where(err)); } h.Repair(); continue; }
            if (err != null) { bad[rva] = bad.GetValueOrDefault(rva) + 1; Put(rva, name, "不对", new[] { $"第 {nth} 次调用（帧 {frame}）抛出 {err.GetType().Name}：{err.Message.Split('\n')[0]}{Where(err)}" }, null); h.Repair(); continue; }
            h.Inner.Clear(); foreach (var x in args) if (x.Kind == 1 && x.Addr != 0) h.Inner.Add((x.Addr, x.Addr + (ulong)x.Raw.Length));
            h.Compare(() =>
            {
                int o = 0; k = 0; for (int i = 0; i < args.Length; i++) { var x = args[i]; bool isThis = !m.Static && i == 0; object mine = isThis ? self : a[k++]; string nm = isThis ? "this" : info[k - 1].Name; var raw = x.Kind == 1 ? g.OutArgs[o++] : x.Raw; if (raw.Length == 0) continue; if (x.Kind == 0 && !(x.Code is 0x0e or 0x12 or 0x1c or 0x1d or 0x14 || argCls[i].Kind is 0 or 3 or 4 or 5 or 6)) continue; if (x.Kind == 1 && !isThis && !info[k - 1].ParameterType.IsByRef) continue; fixed (byte* p = raw) h.CmpBoxed(nm, mine, p, x.Code, argCls[i]); }
                if (g.Ret.Length > 0 && mb is MethodInfo) fixed (byte* p = g.Ret) h.CmpBoxed("返回值", ret, p, g.RetCode, g.Classes[(int)g.RetCls]);
            }, false);
            h.Diffs.RemoveAll(x => Wall.IsMatch(x));
            if (h.Diffs.Count == 0) Put(rva, name, "对", null, null); else { bad[rva] = bad.GetValueOrDefault(rva) + 1; Put(rva, name, "不对", h.Diffs.Take(12).Select((x, i) => i == 0 ? $"第 {nth} 次调用（帧 {frame}）{x}" : x).ToArray(), null); h.Repair(); }
        }
        if (Environment.GetEnvironmentVariable("CHECK_TIME") != null) log.WriteLine($"信息\t{Path.GetFileName(file)} {sw.ElapsedMilliseconds} 毫秒，重装 {h.Repairs} 次 {h.RepairMs:0} 毫秒，比 {h.CompareMs:0} 毫秒，活的 {h.AliveN}");
        log.WriteLine("完"); log.Flush(); return 0;
    }
    static string Where(Exception e) { var f = new StackTrace(e, false).GetFrames().Select(x => x.GetMethod()).Where(x => x?.DeclaringType != null && x.DeclaringType.Assembly == typeof(NoImpl).Assembly).Take(4).Select(x => x.DeclaringType.Name + "." + x.Name); var s = string.Join(" ← ", f); return s == "" ? "" : "　在 " + s; }
    void Put(uint rva, string name, string state, string[] d, string wait) => log.WriteLine($"结果\t{rva:x}\t{name}\t{state}\t{(d == null ? "null" : JsonSerializer.Serialize(d.Select(x => x.Replace('\t', ' ').Replace('\n', ' ')).ToArray()))}\t{wait}");
}
