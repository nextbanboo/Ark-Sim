using System; using UnityEngine;
namespace Torappu.ObjectPool;
/// <summary>要用的预制体开局就都在内存里，按资源名找。接不上就说清楚是哪一个</summary>
public static class _Assets { public static Func<string, GameObject> Find; public static GameObject Prefab(string name) { var p = Find?.Invoke(name); if (p is null) throw new NoImpl(0x2ac9220, "没带上的预制体 " + name); return p; } }
