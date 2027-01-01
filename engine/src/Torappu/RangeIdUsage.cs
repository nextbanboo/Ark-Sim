using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum RangeIdUsage : byte
{
    NONE = 0,
    TALENT = 1,
    ATTACK_OR_COMBAT = 2,
    GENERAL_ABILITY = 4,
    ALL = 7,
}
