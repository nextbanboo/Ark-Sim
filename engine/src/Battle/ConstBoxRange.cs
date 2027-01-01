using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ConstBoxRange : AutoLoadBoxRange
{
    public string _rangeId;

    [Rva(0xa15280)] public override Collider2D[] FetchColliders(Options options) { throw new NoImpl(0xa15280); }
    [Rva(0xa15310)] public override void InitCollidersIfNot(Options options) { throw new NoImpl(0xa15310); }
    [Rva(0xa153b0)] public ConstBoxRange() { throw new NoImpl(0xa153b0); }
}
