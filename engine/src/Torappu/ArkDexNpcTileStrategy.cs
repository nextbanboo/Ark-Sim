using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum ArkDexNpcTileStrategy
{
    RANDOM = 0,
    PREFER_NEAR_SELF = 1,
    PREFER_FAR_SELF = 2,
    RANGED_NEAR_MELEE_FAR = 3,
    PREFER_MIDDLE = 4,
    RANDOM_FROM_ALL = 5,
}
