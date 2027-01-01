using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class SideTypes
{
    public static SideType ALL_SIDE_MASK;
    public static SideType BOTH_ALLY_AND_ENEMY;
    public static SideType ALLY_TO_SAME;
    public static SideType ALLY_TO_OPPOSITE;
    public static SideType ENEMY_TO_SAME;
    public static SideType ENEMY_TO_OPPOSITE;
    public static SideType NEUTRAL_TO_SAME;
    public static SideType NEUTRAL_TO_OPPOSITE;
    public static SideType[] SAME_SIDES;
    public static SideType[] OPPOSITE_SIDES;

    static SideTypes() { } // .cctor 0xb809d0: static data is imported from original memory
}
