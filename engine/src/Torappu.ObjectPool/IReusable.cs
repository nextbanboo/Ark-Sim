using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public partial interface IReusable
{
    void OnAllocate();
    void OnRecycle();
}
