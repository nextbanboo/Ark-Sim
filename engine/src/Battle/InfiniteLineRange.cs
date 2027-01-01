using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class InfiniteLineRange : PhysicsRange
{
    public bool _isHorizontalInfinite;
    public float _horizonOffsetFront;
    public float _horizonSize;
    public bool _isVerticalInfinite;
    public float _verticalOffsetFront;
    public float _verticalSize;

    [Rva(0xa21770)] public override Collider2D[] FetchColliders(Options options) { throw new NoImpl(0xa21770); }
    [Rva(0xa21a30)] public InfiniteLineRange() { throw new NoImpl(0xa21a30); }
}
