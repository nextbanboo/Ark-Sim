using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SkinBattleLogicConfig
{
    public bool enabled;
    public bool useSpineIfBakeMuzzleInvalid;
    public string sourceBakePath;
    public string sourcePrefabPath;
    public Entity.MountPointType logicalMuzzlePoint;
    public IgnoredAttackAnimation[] ignoredAttackAnimations;

    public bool inheritsMuzzle
    {
        [Rva(0x729860)] get { return logicalMuzzlePoint != Entity.MountPointType.FOOT; }
    }
    public bool hasValidLogicalMuzzle
    {
        [Rva(0x729840)] get { throw new NoImpl(0x729840); }
    }
    [Rva(0x728ba0)] public bool ShouldIgnoreAttackEvents(string faceKey, string animationName) { throw new NoImpl(0x728ba0); }
    [Rva(0x728ab0)] public bool IsAnimationMissing(string faceKey, string animationName) { throw new NoImpl(0x728ab0); }
    [Rva(0x728a20)] public static string GetSourceBakePath(string unitId) { throw new NoImpl(0x728a20); }
    [Rva(0x728c70)] public bool TryCompose(BakedSpineData skin, BakedSpineData source, out BakedSpineData result, out string error) { throw new NoImpl(0x728c70); }
    [Rva(0x729830)] public SkinBattleLogicConfig() { throw new NoImpl(0x729830); }

    public partial struct IgnoredAttackAnimation
    {
        public string faceKey;
        public string animationName;
        public bool missingAnimation;

    }
}
