using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum TickGroupType
{
    ROUGH_LOGIC = 0,
    FRAME = 1,
    INPUT = 2,
    SIMULATE = 3,
    STATE = 4,
    SYNC = 5,
    PRESENT = 6,
}
