using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameLevelEvent : uint
{
    CUSTOM = 0,
    ON_ANY_CHARACTER_BORN = 1,
    ON_ANY_CHARACTER_WITHDRAW = 2,
    ON_ANY_ENEMY_DIE = 3,
    ON_TEMP_VALUE_CHANGED = 4,
    MAX = 5,
}
