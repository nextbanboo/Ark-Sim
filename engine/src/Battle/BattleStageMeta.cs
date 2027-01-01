using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct BattleStageMeta
{
    public static BattleStageMeta DEFAULT;
    public BusinessType type;

    [Rva(0x6111a0)] public bool DontSaveBattleLog() { throw new NoImpl(0x6111a0); }
    static BattleStageMeta() { } // .cctor 0x611200: static data is imported from original memory

    public enum BusinessType
    {
        DEFAULT = 0,
        CRISIS = 1,
        HANDBOOK = 2,
        DEEPSEA = 3,
        CLIMBTOWER = 4,
        BOSSRUSH = 5,
        ACTCART = 6,
        SIRACUSAMAP = 7,
        SANDBOX = 8,
        ACT24SIDE = 9,
        ACT42D0 = 10,
        CRISIS_V2 = 11,
        SANDBOX_V2 = 12,
        SANDBOX_V2_RACING = 13,
        TRAINING_CAMP = 14,
        VEC_BREAK_OFFENSE = 15,
        VEC_BREAK_DEFENSE = 16,
        AUTOCHESS = 17,
        ACTARCADE = 18,
        ACT_MULTI_V3 = 19,
        VEC_BREAK_OFFENSE_V2 = 20,
        VEC_BREAK_DEFENSE_V2 = 21,
        SIX_STAR = 22,
        ENEMY_DUEL = 23,
        RECAL_RUNE = 24,
        ACT_HALFIDLE_VERIFY1 = 25,
        SANDBOX_V3 = 26,
        ACTFOOTBALL = 27,
        ARK_DEX = 28,
        ARK_ODC = 29,
        ARK_DEX_CAPTURE = 30,
        ACT54SIDE = 31,
        ACT_DP = 32,
    }
}
