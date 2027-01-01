using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CachePointData : Torappu.ObjectPool.IReusable
{
    public GameObject cachePoint;

    [Rva(0x68f620)] public void OnAllocate() { if (cachePoint == null) { cachePoint = new GameObject(); return; } var t = cachePoint.transform; t.localPosition = Vector3.zero; t.localScale = Vector3.one; t.localRotation = Quaternion.identity; }
    [Rva(0x68f6f0)] public void OnRecycle() { throw new NoImpl(0x68f6f0); }
    [Rva(0x68f5d0)] public static CachePointData Create() { return new CachePointData(); }
    [Rva(0x52acc0)] public CachePointData() { }
}
