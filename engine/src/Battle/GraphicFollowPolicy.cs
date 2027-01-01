using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public enum GraphicFollowPolicy
{
    REJECT_IF_BUSY = 0,
    OVERRIDE_LOWER_ONLY = 1,
    OVERRIDE_ON_TIE_OR_HIGHER = 2,
    OVERRIDE_ALWAYS = 3,
}
