using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.ObjectPool;

public enum NotificationEvent
{
    ON_ALLOCATE = 0,
    ON_RECYCLE = 1,
}
