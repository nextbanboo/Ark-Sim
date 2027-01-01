using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CharacterSkinHooker : MonoBehaviour, IEffectSource, IProjectileSource
{
    public EffectReplacePair[] _replaceEffectPairs;
    public bool _useFakeProjectile;
    public FakeProjectileConfig[] _fakeProjectileConfigs;
    public SkinBattleLogicConfig _battleLogicConfig;

    public SkinBattleLogicConfig battleLogicConfig
    {
        [Rva(0x719db0)] get { return _battleLogicConfig; }
    }
    public bool useFakeProjectile
    {
        [Rva(0x719e70)] get { return _useFakeProjectile; }
    }
    public EffectReplacePair[] replaceEffectPairs
    {
        [Rva(0x719e10)] get { return _replaceEffectPairs; }
    }
    [Rva(0x719290)] public SkinHookerData ExportData() { throw new NoImpl(0x719290); }
    [Rva(0x719a90)] public bool TryHookEffect(string originEffectKey, out string newEffectKey) { throw new NoImpl(0x719a90); }
    [Rva(0x719b30)] public bool TryHookProjectile(string originProjectileKey, out string graphicProjectileKey, out string logicProjectileKey, out Entity.MountPointType muzzlePoint) { throw new NoImpl(0x719b30); }
    [Rva(0x7197b0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x7197b0); }
    [Rva(0x719580)] public void GatherEffectsBlackList(List<string> blackList, List<string> blackListIncludeSkin) { throw new NoImpl(0x719580); }
    [Rva(0x7198d0)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x7198d0); }
    [Rva(0x719d50)] public CharacterSkinHooker() { throw new NoImpl(0x719d50); }

    public partial class FakeProjectileConfig
    {
        public string originProjectileKey;
        public string graphicProjectileKey;
        public string logicProjecitleKey;
        public Entity.MountPointType _fakeMuzzlePoint;

        [Rva(0x71f270)] public override string ToString() { throw new NoImpl(0x71f270); }
        [Rva(0x52acc0)] public FakeProjectileConfig() { }
    }
}
