using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum CheckpointTypeMask
{
    MOVE = 1,
    WAIT_FOR_SECONDS = 2,
    WAIT_FOR_PLAY_TIME = 4,
    WAIT_CURRENT_FRAGMENT_TIME = 8,
    WAIT_CURRENT_WAVE_TIME = 16,
    DISAPPEAR = 32,
    APPEAR_AT_POS = 64,
    ALERT = 128,
    PATROL_MOVE = 256,
}
