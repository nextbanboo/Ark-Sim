using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class Defaults
{
    public const float WITHDRAW_COST_RECOVER_RATIO = 0.5f;
    public const float MAX_WITHDRAW_COST_RATIO_OF_RAW_COST = 1f;
    public const int UNIT_SP_REDUCE_DELTA = 1;
    public const SharedConsts.Direction UNIT_FOUR_DIRECTION = (SharedConsts.Direction)(3);
    public const SharedConsts.Direction UNIT_L_OR_R_DIRECTION = (SharedConsts.Direction)(3);
    public const SharedConsts.Direction SPINE_STANDARD_FACE = (SharedConsts.Direction)(1);
    public const SharedConsts.Direction PROJECTILE_MAIN_DIRECTION = (SharedConsts.Direction)(1);
    public const SharedConsts.Direction MESH_STANDARD_DIRECTION = (SharedConsts.Direction)(0);
    public static Vector3 EFFECT_DIRECTION;
    public static Torappu.Battle.Action.ActionNode[] EMPTY_ACTION_ARRAY;
    public static string[] EMPTY_STRING_ARRAY;
    public const float UNIT_COLOR_TWEEN_DURATION = 0.300000012f;
    public const float RANGE_RADIUS = -1f;
    public const float HIGHLAND_HEIGHT = 0.400000006f;
    public const float LAYER_HEIGHT = 9f;

    static Defaults() { } // .cctor 0x6125b0: static data is imported from original memory
}
