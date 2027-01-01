using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public enum SlowMotionReason
{
    NONE = 0,
    MENU_STATE = 1,
    DRAG_AND_PUT_DOWN_STATE = 2,
    DRAG_CAMERA = 3,
    SHOW_CARD = 4,
    CUSTOM_1 = 5,
    ENUM = 6,
}
