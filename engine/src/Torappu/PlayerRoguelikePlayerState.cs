using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum PlayerRoguelikePlayerState
{
    NONE = 0,
    INIT = 1,
    PENDING = 2,
    WAIT_MOVE = 3,
}
