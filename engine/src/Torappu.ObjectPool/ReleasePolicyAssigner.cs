using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public abstract partial class ReleasePolicyAssigner
{
    public abstract void Assign(ref GameObjectPool.Options option);
    public abstract bool TryMatch(string poolName);
    [Rva(0x52acc0)] public ReleasePolicyAssigner() { }
}
