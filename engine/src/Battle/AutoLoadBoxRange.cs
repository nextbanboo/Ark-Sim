using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AutoLoadBoxRange : PhysicsRange
{
    public string m_loadedRangeId;

    public string loadedRangeId
    {
        [Rva(0xa126d0)] get { return m_loadedRangeId; }
    }
    [Rva(0xa122f0)] public override Collider2D[] FetchColliders(Options options) { throw new NoImpl(0xa122f0); }
    [Rva(0xa125b0)] public override void InitCollidersIfNot(Options options) { throw new NoImpl(0xa125b0); }
    [Rva(0xa11f30)] public Collider2D[] FetchCollidersByRangeId(string rangeId, Options options) { throw new NoImpl(0xa11f30); }
    [Rva(0xa123b0)] public void InitColliderIfNotByRangeId(string rangeId, Options options) { throw new NoImpl(0xa123b0); }
    [Rva(0xa12670)] public AutoLoadBoxRange() { throw new NoImpl(0xa12670); }
}
