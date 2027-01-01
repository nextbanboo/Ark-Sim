using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public enum ActionPurposeMask
{
    NONE = 0,
    DAMAGE = 1,
    HEAL = 2,
    EP_DAMAGE = 4,
    EP_HEAL = 8,
}
