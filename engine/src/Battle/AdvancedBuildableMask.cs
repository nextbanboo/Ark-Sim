using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public enum AdvancedBuildableMask
{
    NONE = 0,
    DEFAULT = 1,
    DEEP_SEA = 2,
    TIDE_SEA = 4,
    NIGHT = 8,
    HIDE = 16,
    WOODRD_HOLE = 32,
    RIDGE_FIELD = 64,
    ENEMY_FTPRG = 128,
    RED_FOG = 256,
    ACT47SIDE_DURING_BALLOON_FLOAT = 512,
    ACT47SIDE_BANNED = 1024,
}
