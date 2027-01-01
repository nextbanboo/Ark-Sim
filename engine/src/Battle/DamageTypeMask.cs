using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public enum DamageTypeMask
{
    NONE = 0,
    PHYSICAL = 2,
    MAGICAL = 4,
    PURE = 8,
    HEAL = 16,
    ELEMENT = 32,
    ANY_ATTACK = 46,
    ANY_HEAL = 16,
    PHYSICAL_AND_MAGICAL = 6,
    ANY_ATTACK_EXCEPT_ELEMENT = 14,
}
