using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public enum CostLockReason
{
    NONE = 0,
    DIALOG_SHOW = 1,
    AUTOCHESS_REST = 2,
    SANDBOX_V3_WAIT_BASE = 3,
    VASE_MODE = 4,
}
