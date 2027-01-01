using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum AutoChessPrepareStepType
{
    NONE = 0,
    INFO_CHECK = 1,
    BAND_CHECK = 2,
    CUSTOM_CHECK = 3,
    BATTLE_CHECK = 4,
}
