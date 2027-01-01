using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SkinHookerData
{
    public EffectReplacePair[] replaceEffectPairs;
    public bool useFakeProjectile;
    public ProjectileReplaceEntry[] projectileReplaceEntries;

    [Rva(0x72a0f0)] public SkinHookerData(EffectReplacePair[] effectPairs, bool useFakeProjectile, ProjectileReplaceEntry[] projectileEntries) { throw new NoImpl(0x72a0f0); }
    [Rva(0x729e60)] public bool TryHookEffect(string originEffectKey, out string newEffectKey) { throw new NoImpl(0x729e60); }
    [Rva(0x729f00)] public bool TryHookProjectile(string originProjectileKey, out string graphicProjectileKey, out string logicProjectileKey, out Entity.MountPointType muzzlePoint) { throw new NoImpl(0x729f00); }
    protected SkinHookerData() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct ProjectileReplaceEntry
    {
        public string originProjectileKey;
        public string graphicProjectileKey;
        public string logicProjectileKey;
        public Entity.MountPointType fakeMuzzlePoint;

    }
}
