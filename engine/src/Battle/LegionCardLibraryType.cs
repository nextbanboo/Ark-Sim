using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public enum LegionCardLibraryType
{
    NULL = 0,
    PENDING = 1,
    USING = 2,
    USED = 3,
    REWARD = 4,
    SPECIFIC_KEY = 5,
}
