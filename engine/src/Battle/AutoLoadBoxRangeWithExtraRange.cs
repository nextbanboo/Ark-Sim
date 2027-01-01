using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class AutoLoadBoxRangeWithExtraRange : AutoLoadBoxRange
{
    public string _extraRangeId;
    public string[] m_rangeIds;

    [Rva(0xa11ca0)] public override Collider2D[] FetchColliders(Options options) { if(!string.IsNullOrEmpty(_extraRangeId)&&_extraRangeId!=options.rangeId){m_rangeIds[0]=options.rangeId;m_rangeIds[1]=_extraRangeId;return FetchCollidersByRangeIds(m_rangeIds,options);}return base.FetchColliders(options); }
    [Rva(0xa11920)] public Collider2D[] FetchCollidersByRangeIds(string[] rangeIds, Options options) { throw new NoImpl(0xa11920); }
    [Rva(0xa11e60)] public AutoLoadBoxRangeWithExtraRange() { throw new NoImpl(0xa11e60); }
}
