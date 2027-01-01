using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum PlayerSandboxV3GameState
{
    NONE = -1,
    BAND_SELECT = 0,
    INIT_GAP = 1,
    IN_BATTLE = 2,
    GAP_REPORT = 3,
    EXPEDITION = 4,
    NORM_GAP = 5,
    GAME_FINISH = 6,
}
