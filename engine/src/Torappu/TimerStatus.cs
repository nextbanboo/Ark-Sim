using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum TimerStatus
{
    INACTIVE = 0,
    ACTIVATING = 1,
    ACTIVATED = 2,
    REMOVING = 3,
}
