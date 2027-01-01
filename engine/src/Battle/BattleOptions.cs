using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class BattleOptions
{
    public static bool BATTLE_ROLLBACK_SPEED;
    public static bool STEERING_ENABLED;
    public static bool REACHABLE_CHECK_IGNORE_START_TILE;
    public static bool IS_TRAINING_LEVEL;
    public static bool IS_LIMIT_FPS;
    public static bool SYNC_MAXCOST_CEIL_WITH_MAXCOST;
    public static Color GLOBAL_UNIT_COLOR;
    public static Color GLOBAL_BUILDABLE_COLOR;
    public static Color GLOBAL_TRAP_TINT_COLOR;
    public static Color GLOBAL_EMISSION_COLOR;
    public static Color GLOBAL_HIGHLAND_BUILDABLE_COLOR;
    public static Color GLOBAL_HIGHLAND_EMISSION_COLOR;

    [Rva(0x60fd20)] public static void LoadOptions(LevelData.Options options, MapThemeController mapTheme) { throw new NoImpl(0x60fd20); }
    [Rva(0x610130)] public static bool ModifyMaxCost(int newMaxCost) { throw new NoImpl(0x610130); }
    [Rva(0x610250)] public static bool ModifyMinCost(int newMinCost) { throw new NoImpl(0x610250); }
    [Rva(0x610370)] public static void _LoadMapTheme(MapThemeController mapTheme) { throw new NoImpl(0x610370); }
    static BattleOptions() { } // .cctor 0x610620: static data is imported from original memory
}
