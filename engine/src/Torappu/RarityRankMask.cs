using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum RarityRankMask
{
    NONE = 0,
    TIER_1 = 1,
    TIER_2 = 2,
    TIER_3 = 4,
    TIER_4 = 8,
    TIER_5 = 16,
    TIER_6 = 32,
    ALL = 63,
}
