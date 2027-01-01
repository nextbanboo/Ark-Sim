using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public partial interface IPoolReleasePolicy
{
    float GetCheckIntervalSeconds();
    int EvaluateReleaseCount(GameObjectPoolStats stats, float now);
}
