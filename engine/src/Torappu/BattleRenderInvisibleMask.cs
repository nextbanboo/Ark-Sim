using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum BattleRenderInvisibleMask
{
    NONE = 0,
    SPINE = 1,
    NORMAL_HIT_EFFECT = 2,
    PROJECTILE_HIT_EFFECT = 4,
    SPECIFY_EFFECT = 8,
    SHADOW_CONTROLLER = 16,
    UNIT_HUD = 32,
    MODIFIER_TEXT = 64,
    ALL = 127,
}
