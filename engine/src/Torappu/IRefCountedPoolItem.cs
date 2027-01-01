using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial interface IRefCountedPoolItem
{
    string key { get; }
    string persistTag { get; }
    int refCount { get; }
    int maxRefAllowed { get; }
    object GetObject();
}
