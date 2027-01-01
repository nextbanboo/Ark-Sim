using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public partial struct GameObjectPoolStats
{
    public int usingCount;
    public int unusedCount;
    public int totalCount;
    public int preloadSize;
    public int maxCapacity;
    public float lastAllocateAt;
    public float lastRecycleAt;

}
