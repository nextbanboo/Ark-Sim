// Reads sample files (written by grab in native): classes, methods, memory changes, entry and exit of every call
using System.Text;
namespace Check;

public sealed class NFld { public string Name; public byte Code; public uint Type; public int Off; public bool Static; public uint Decl; }
public sealed class NCls
{
    public uint Id, Parent, Elem; public string Name, CName; public byte Kind, Unity; public bool Follow; public int Size; public NFld[] F, S; // Kind: 0 class, 1 struct, 2 enum, 3 array, 4 two-dimensional array, 5 string, 6 delegate
    public Type T; public bool Mapped; public int Need, StNeed; /* the content needs at least this many bytes */ public Leaves L; public Fill Fill; public Cmp Cmp; public SFill SFill; public SCmp SCmp; public Action<nint, Heap> StFill; public Action<nint, Heap> StCmp; public Leaves StL; public bool Quiet, Data, Looked; public IBox Box;
}
public sealed class NMth { public uint Id, Cls, Rva; public string Name, Ret; public string[] P; public bool Static; public System.Reflection.MethodBase M; public bool Looked; }
public struct NArg { public byte Kind, Code; public uint Cls; public byte[] Raw; public ulong Addr; } // Kind 1: an address was passed, and Raw is the content there
public sealed class Obj
{
    public ulong Addr; public NCls C; public byte[] Raw; public object Cs; public int Seen; public bool Stale, Known; public int Rows, Cols; public (ulong t, uint m)[] Del; public Obj Owner; // Owner: when the backing array of a dictionary or set changes, its owner is refilled with it
    public byte UKind, UA, UB; public int UId; /* instance id */ public int ULayer; public ulong UGo, UParent; public ulong[] UComps; /* object: components; transform: children */ public float[] UF; public string Nm; /* name of the Unity object */ public Obj From; public NCls FromStatic; public int FromLeaf, Mark; public bool UStale; public (string Name, float Len)[] UClips; /* clips of the Animation */ public byte[] UCam, UPhys; /* camera matrices, colliders and bodies */
}
public sealed class GrabFile
{
    readonly byte[] d; int p; public readonly List<NCls> Classes = new() { null }; public readonly Dictionary<uint, NMth> Methods = new();
    public GrabFile(string path) { d = path.EndsWith(".gz") ? Unzip(path) : File.ReadAllBytes(path); if (Encoding.ASCII.GetString(d, 0, 8) != "ARKGRAB2") throw new Exception((Lang.En ? "not a grab file: " : "不是取证文件：") + path); p = 8; }
    static byte[] Unzip(string path) { using var z = new System.IO.Compression.GZipStream(File.OpenRead(path), System.IO.Compression.CompressionMode.Decompress); var m = new MemoryStream(200 << 20); z.CopyTo(m); return m.ToArray(); }
    readonly Dictionary<uint, NArg[]> open = new(); // Calls that have not returned yet
    /// <summary>Only list which samples there are, in order: (sample id, function address, entry or exit)</summary>
    public static List<(uint id, uint rva, bool enter)> Scan(string path) { var g = new GrabFile(path); var r = new List<(uint, uint, bool)>(); while (g.Next(null)) if (g.Tag == 'E') r.Add((g.Sample, g.Rva, true)); else if (g.Tag == 'X') r.Add((g.Sample, 0, false)); return r; }
    public bool End => p >= d.Length;
    byte B() => d[p++]; ushort U2() { var v = BitConverter.ToUInt16(d, p); p += 2; return v; } int I4() { var v = BitConverter.ToInt32(d, p); p += 4; return v; } uint U4() => (uint)I4(); ulong U8() { var v = BitConverter.ToUInt64(d, p); p += 8; return v; } float R4() { var v = BitConverter.ToSingle(d, p); p += 4; return v; }
    string S() { int n = U2(); var s = Encoding.UTF8.GetString(d, p, n); p += n; return s; } byte[] Raw(int n) { var r = new byte[n]; Buffer.BlockCopy(d, p, r, 0, n); p += n; return r; }
    public char Tag; public uint Sample, Mth, Rva; public int Frame, Nth; public float[] Time; public int FrameCount; public NArg[] Args; public byte RetCode; public uint RetCls; public byte[] Ret; public List<byte[]> OutArgs = new();
    /// <summary>Read up to the next entry, exit or start marker, handing memory changes on the way to heap. Returns false when there is nothing left</summary>
    public bool Next(Heap h)
    {
        while (p < d.Length)
        {
            char t = (char)d[p++];
            switch (t)
            {
                case 'C':
                {
                    var c = new NCls { Id = U4(), Name = S(), CName = S(), Kind = B(), Follow = B() != 0, Unity = B(), Parent = U4(), Elem = U4(), Size = I4() }; int n = U2(); var f = new List<NFld>(); var s = new List<NFld>();
                    for (int i = 0; i < n; i++) { var x = new NFld { Name = S(), Code = B(), Type = U4(), Off = I4(), Static = B() != 0, Decl = U4() }; (x.Static ? s : f).Add(x); }
                    c.F = f.ToArray(); c.S = s.ToArray(); while (Classes.Count <= c.Id) Classes.Add(null); Classes[(int)c.Id] = c; break;
                }
                case 'M': { var m = new NMth { Id = U4(), Cls = U4(), Name = S(), Rva = U4(), Static = B() != 0 }; m.P = new string[B()]; for (int i = 0; i < m.P.Length; i++) m.P[i] = S(); m.Ret = S(); Methods[m.Id] = m; break; }
                case 'O': { ulong a = U8(); uint c = U4(); int n = I4(); if (h == null) p += n; else h.OnObject(a, Classes[(int)c], Raw(n)); break; }
                case 'B': { ulong a = U8(); int x = I4(), y = I4(); h?.OnBounds(a, x, y); break; }
                case 'D': { ulong a = U8(); uint c = U4(); var v = new (ulong, uint)[U2()]; for (int i = 0; i < v.Length; i++) v[i] = (U8(), U4()); h?.OnDelegate(a, Classes[(int)c], v); break; }
                case 'Z': { ulong a = U8(); uint c = U4(); h?.OnOpaque(a, Classes[(int)c]); break; }
                case 'S': { uint c = U4(); int n = I4(); if (h == null) p += n; else h.OnStatic(Classes[(int)c], Raw(n)); break; }
                case 'U':
                {
                    ulong a = U8(); byte k = B(); if (h == null) { if (k == 1) { p += 14; int q = U2(); p += 8 * q; } else if (k == 2) { p += 56; int q = U2(); p += 8 * q; } else if (k == 3) p += 9; break; } var o = h.Unity(a); o.UKind = k; o.UStale = true;
                    if (k == 1) { o.UA = B(); o.UB = B(); o.ULayer = I4(); o.UParent = U8(); int n = U2(); if (n > 0) { o.UComps = new ulong[n]; for (int i = 0; i < n; i++) o.UComps[i] = U8(); } }
                    else if (k == 2) { o.UGo = U8(); o.UParent = U8(); o.UF = new float[10]; for (int i = 0; i < 10; i++) o.UF[i] = R4(); o.UComps = new ulong[U2()]; for (int i = 0; i < o.UComps.Length; i++) o.UComps[i] = U8(); }
                    else if (k == 3) { o.UGo = U8(); o.UA = B(); }
                    break;
                }
                case 'N': { ulong a = U8(); var n = S(); if (h != null) { var o = h.Unity(a); o.Nm = n; o.UStale = true; } break; }
                case 'a': { ulong a = U8(); var v = new (string, float)[U2()]; for (int i = 0; i < v.Length; i++) v[i] = (S(), R4()); if (h != null) { var o = h.Unity(a); o.UClips = v; o.UStale = true; } break; }
                case 'I': { ulong a = U8(); int id = I4(); if (h != null) { var o = h.Unity(a); o.UId = id; o.UStale = true; } break; }
                case 'E':
                    Tag = 'E'; Sample = U4(); Mth = U4(); Rva = U4(); Frame = I4(); Nth = I4(); Time = new[] { R4(), R4(), R4(), R4(), R4() }; FrameCount = I4(); Args = new NArg[B()];
                    for (int i = 0; i < Args.Length; i++) { Args[i].Kind = B(); Args[i].Cls = U4(); Args[i].Code = B(); int z = U2(); Args[i].Addr = Args[i].Kind == 1 ? U8() : 0; Args[i].Raw = Raw(z); }
                    open[Sample] = Args; return true;
                case 'X': Tag = 'X'; Sample = U4(); RetCode = B(); RetCls = U4(); Ret = Raw(U2()); OutArgs.Clear(); open.Remove(Sample, out Args); foreach (var a in Args) if (a.Kind == 1) OutArgs.Add(Raw(U2())); return true;
                case 'Y': Raw(I4()); break; // Lists of 2D physics, not needed when checking function by function
                case '.': Tag = '.'; return true;
                default: throw new Exception((Lang.En ? $"grab file not understood at {p - 1}: {(int)t}" : $"取证文件在 {p - 1} 处看不懂：{(int)t}"));
            }
        }
        Tag = '\0'; return false;
    }
}
