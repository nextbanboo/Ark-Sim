using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum PlayerSideMask : byte
{
    ALL = 0,
    SIDE_A = 2,
    SIDE_B = 4,
    SIDE_C = 8,
    SIDE_D = 16,
    NONE = 255,
}
