using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum NpcStrategy
{
    DEFAULT = 0,
    CHOOSE_WIN = 1,
    CHOOSE_ODD = 2,
    FOLLOW_FEWER = 3,
    FOLLOW_MORE = 4,
}
