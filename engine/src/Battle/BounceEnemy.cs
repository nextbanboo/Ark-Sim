using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BounceEnemy : Enemy
{
    public PhysicsMaterial2D m_physicsMaterial;

    public override bool disableUIUnitHud
    {
        [Rva(0xab76f0)] get { return true; }
    }
    [Rva(0xab7490)] public override void OnInit(float initHeight) { throw new NoImpl(0xab7490); }
    [Rva(0xab7540)] public override void OnRecycle() { throw new NoImpl(0xab7540); }
    [Rva(0xab7320)] public override bool BeginPull(BObject source, Vector2 direction, float force) { throw new NoImpl(0xab7320); }
    [Rva(0xab73f0)] public override void EndPull(BObject source) { throw new NoImpl(0xab73f0); }
    [Rva(0xab7670)] public BounceEnemy() { throw new NoImpl(0xab7670); }
}
