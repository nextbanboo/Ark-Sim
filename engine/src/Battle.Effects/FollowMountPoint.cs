using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class FollowMountPoint : Effect.Behaviour
{
    public const float LOCAL_SCALE_NEAR_ZERO_THRESHOLD = 0.0199999996f;
    public Entity.MountPointType _mountPointType;
    public bool _followScaleSign;
    public bool _followScale;
    public float _scaleMultiplier;
    public bool _pauseWhenFollowScaleNearlyZero;
    public bool _pauseWhenMountPointInvalid;
    public bool _onlyPauseWhenMountPointInvalid;
    public bool _keepOriginRotation;
    public bool _useBehaviourPause;

    [Rva(0x12b4a80)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12b49a0)] [Visual] public void LateUpdate() { }
    [Rva(0x12b4b60)] [Visual] public void _FollowMountPoint(Entity owner) { }
    [Rva(0x12b4f80)] [Visual] public static bool _IsLocalScaleNearlyZero(Vector3 localScale) { return default; }
    [Rva(0x12b5010)] [Visual] public FollowMountPoint() { }
}
