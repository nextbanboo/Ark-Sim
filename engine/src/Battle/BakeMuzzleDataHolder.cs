using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BakeMuzzleDataHolder : SingletonWithMonoHost<BakeMuzzleDataHolder, BattleController>, IDisposable
{
    public Dictionary<string, BakedSpineData> m_cache;
    public HashSet<string> m_failedPaths;

    [Rva(0x68cd00)] public BakeMuzzleDataHolder() { m_cache=new(); m_failedPaths=new(); }
    [Rva(0x68cac0)] public bool Touch(string dataPath) { if (string.IsNullOrEmpty(dataPath)) return false; if (m_cache.ContainsKey(dataPath)) return true; if (m_failedPaths.Contains(dataPath)) return false; if (BakeMuzzleUtil.TryLoadBakeMuzzleData(dataPath, out var data) && data != null) { m_cache[dataPath] = data; return true; } m_failedPaths.Add(dataPath); return false; }
    [Rva(0x68cc20)] public bool TryGetCached(string dataPath, out BakedSpineData data) { data = null; return !string.IsNullOrEmpty(dataPath) && m_cache.TryGetValue(dataPath, out data); }
    [Rva(0x68ca20)] public void Dispose() { throw new NoImpl(0x68ca20); }
}
