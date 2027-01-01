using System; using UnityEngine;
namespace Torappu.ObjectPool;
/// <summary>All prefabs needed are in memory from the start and found by asset name. If one cannot be found, say exactly which</summary>
public static class _Assets { public static Func<string, GameObject> Find; public static GameObject Prefab(string name) { var p = Find?.Invoke(name); if (p is null) throw new NoImpl(0x2ac9220, (Lang.En ? "prefab not included " : "没带上的预制体 ") + name); return p; } }
