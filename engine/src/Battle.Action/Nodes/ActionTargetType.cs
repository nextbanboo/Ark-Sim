using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public enum ActionTargetType
    {
        TARGET = 0,
        SOURCE = 1,
        BUFF_SOURCE = 2,
        BUFF_OWNER = 3,
        MODIFIER_TARGET = 4,
        MODIFIER_SOURCE = 5,
        MAIN_TARGET = 6,
        MAINBUFF_SOURCE = 7,
        PROJECTILE_SOURCE = 8,
        PROJECTILE_TRACETARGET = 9,
        ABILITY_OWNER = 10,
        MODIFIER_ORIGINAL_SOURCE = 11,
    }
}
