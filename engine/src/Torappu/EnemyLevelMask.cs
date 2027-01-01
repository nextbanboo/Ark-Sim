using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum EnemyLevelMask
{
    NONE = 0,
    NORMAL = 1,
    ELITE = 2,
    BOSS = 4,
    ELITE_AND_NORMAL = 3,
    ELITE_AND_BOSS = 6,
    ALL = 7,
}
