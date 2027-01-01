using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum UniEquipTarget
{
    NONE = 0,
    TRAIT = 1,
    TRAIT_DATA_ONLY = 2,
    TALENT = 3,
    TALENT_DATA_ONLY = 4,
    DISPLAY = 5,
    OVERWRITE_BATTLE_DATA = 6,
}
