using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum ArkDexNpcCardStrategy
{
    RANDOM = 0,
    FIXED_ORDER = 1,
    PREFER_ELEMENT_0 = 2,
    PREFER_ELEMENT_1 = 3,
    PREFER_ELEMENT_2 = 4,
    PREFER_RANGED = 5,
    PREFER_RARITY = 6,
    COUNTER_PLAYER_MAJOR = 7,
    COUNTERED_BY_PLAYER_MAJOR = 8,
    BAG_MIN_ELEMENT = 9,
    BAG_MAX_ELEMENT = 10,
    RANDOM_FROM_ALL = 11,
}
