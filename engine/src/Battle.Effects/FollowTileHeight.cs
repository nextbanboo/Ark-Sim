using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class FollowTileHeight : Effect.Behaviour
{
    public float _followTileHeightSpeed;
    public bool _useOffset;
    public Vector3 _offset;
    public Vector3 m_appliedOffset;

    [Rva(0x12b5e10)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12b5fa0)] [Visual] public void Update() { }
    [Rva(0x12b5e80)] [Visual] public override void OnRecycle() { base.OnRecycle(); }
    [Rva(0x12b6000)] [Visual] public void _UpdateHeight(bool force) { }
    [Rva(0x12b6400)] [Visual] public FollowTileHeight() { }
}
