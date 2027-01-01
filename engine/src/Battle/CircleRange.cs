using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CircleRange : PhysicsRange
{
    public bool _scaleble;
    public CircleCollider2D m_circleCollider;
    public float m_originRadius;

    public float radius
    {
        [Rva(0xa146a0)] get { throw new NoImpl(0xa146a0); }
    }
    [Rva(0xa14020)] public override Collider2D[] FetchColliders(Options options) { throw new NoImpl(0xa14020); }
    [Rva(0xa144c0)] public override void UpdateExtend(FP extend, bool force) { if(!extendable||(!force&&extend==m_currentExtend))return;m_currentExtend=extend;if(m_circleCollider!=null)m_circleCollider.radius=(float)m_currentExtend+m_originRadius; }
    [Rva(0xa141c0)] public override void InitCollidersIfNot(Options options) { throw new NoImpl(0xa141c0); }
    [Rva(0xa14640)] public CircleRange() { /* Regular path uses the implicit PhysicsRange constructor. */ }
}
