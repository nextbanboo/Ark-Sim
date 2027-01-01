using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum AutoChessBroadcastType
{
    NONE = 0,
    GOLDEN_CHAR = 1,
    SHOP_LEVEL = 2,
    BOSS_HIT = 3,
    CHAR_DAMAGE = 4,
    CHAR_GIFT = 5,
    BOND_EFFECT = 6,
    GARRISON_EXECUTED = 7,
    PERFECT_BATTLE = 8,
    SKILL_EXECUTED = 9,
    RESTORE_HEALTH = 10,
    BAND_SKILL_FAILED = 11,
}
