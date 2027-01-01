using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SkinHookerDataController
{
    public Dictionary<string, SkinHookerData> m_cache;

    [Rva(0x7299a0)] public void Register(string skinId, SkinHookerData data) { throw new NoImpl(0x7299a0); }
    [Rva(0x729a60)] public bool TryGetData(string skinId, out SkinHookerData data) { data = null; return !string.IsNullOrEmpty(skinId) && m_cache.TryGetValue(skinId, out data); }
    [Rva(0x729b40)] public bool TryHookEffect(string skinId, string originEffectKey, out string newEffectKey) { newEffectKey = null; return TryGetData(skinId, out var data) && BattleUtil.TryHookEffect(data.replaceEffectPairs, originEffectKey, out newEffectKey); }
    [Rva(0x729c70)] public bool TryHookProjectile(string skinId, string originProjectileKey, out string graphicKey, out string logicKey, out Entity.MountPointType muzzle) { throw new NoImpl(0x729c70); }
    [Rva(0x7298f0)] public EffectReplacePair[] GetEffectReplacePairs(string skinId) { throw new NoImpl(0x7298f0); }
    [Rva(0x729870)] public void Clear() { throw new NoImpl(0x729870); }
    [Rva(0x729da0)] public SkinHookerDataController() { throw new NoImpl(0x729da0); }
}
