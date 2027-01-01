using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum AdditiveSceneState
{
    None = 0,
    PendingLoad = 1,
    Loading = 2,
    Loaded = 3,
    PendingUnload = 4,
    Unloading = 5,
}
