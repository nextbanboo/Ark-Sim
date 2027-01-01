using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct ContactFilter2D
{
    public bool useTriggers;
    public bool useLayerMask;
    public bool useDepth;
    public bool useOutsideDepth;
    public bool useNormalAngle;
    public bool useOutsideNormalAngle;
    public LayerMask layerMask;
    public float minDepth;
    public float maxDepth;
    public float minNormalAngle;
    public float maxNormalAngle;

    [Rva(0x6f37400)] public ContactFilter2D NoFilter() { throw new NoImpl(0x6f37400); }
    [Rva(0x6f372a0)] public void CheckConsistency() { throw new NoImpl(0x6f372a0); }
    [Rva(0x6f372e0)] public void ClearLayerMask() { throw new NoImpl(0x6f372e0); }
    [Rva(0x6f374d0)] public void SetLayerMask(LayerMask layerMask) { throw new NoImpl(0x6f374d0); }
    [Rva(0x6f37480)] public void SetDepth(float minDepth, float maxDepth) { throw new NoImpl(0x6f37480); }
    [Rva(0x6f372f0)] public static ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth) { throw new NoImpl(0x6f372f0); }
}
