using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class Layers
{
    public static int ALLY_INDEX;
    public static int ENEMY_INDEX;
    public static int NEUTRAL_INDEX;
    public static int MAP_INDEX;
    public static int UI_INDEX;
    public static int TILE_INDEX;
    public static int DEATH_AREA_INDEX;
    public static int EFFECT_INDEX;
    public static int ENEMY_COLLIDER_INDEX;
    public static int PROJECTILE_INDEX;
    public static int UI_RT_PS_INDEX;
    public static int COLLIDER_INDEX;
    public static int ALLY_MASK;
    public static int ENEMY_MASK;
    public static int MAP_MASK;
    public static int TILE_MASK;
    public static int DEATH_AREA_MASK;
    public static int EFFECT_MASK;
    public static int UI_RT_PS_INDEX_MASK;
    public static int NEUTRAL_MASK;
    public static int COLLIDER_MASK;

    [Rva(0x617100)] public static bool BelongToLayerMask(GameObject obj, int layerMask) { return (layerMask & (1 << (obj.layer & 31)))>0; }
    static Layers() { } // .cctor 0x617140: static data is imported from original memory
}
