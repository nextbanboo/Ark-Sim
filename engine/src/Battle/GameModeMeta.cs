using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct GameModeMeta
{
    public static GameModeMeta DEFAULT;
    public GameModeType modeType;
    public bool isDeterministic;
    public bool allowManualTick;
    public PlayerSide playerSide;
    public object extraData;

    static GameModeMeta() { } // .cctor 0x6133a0: static data is imported from original memory

    public enum GameModeType : byte
    {
        DEFAULT = 0,
        ROGUELIKE = 1,
        MULTIPLAYER = 2,
        DANMAKU = 3,
        LEGION = 4,
        BOSSRUSH = 5,
        ACT_20_SIDE = 6,
        SANDBOX = 7,
        FUNLIVE = 8,
        ACT_27_SIDE = 9,
        STRIFE = 10,
        ACT_5_FUN = 11,
        RACING = 12,
        COOPERATE = 13,
        ROGUELIKE_DUEL = 14,
        AUTOCHESS = 15,
        GAME_CITY = 16,
        ACT_6_FUN = 17,
        ENEMY_DUEL = 18,
        HALF_IDLE = 19,
        ROGUELIKE_DEIFY = 20,
        ACT_7_FUN = 21,
        SANDBOX_V3 = 22,
        SANDBOX_V3_BUILD = 23,
        FOOTBALL_CUP = 24,
        ARK_DEX = 25,
        ARK_DEX_CAPTURE = 26,
    }
}
