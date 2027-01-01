using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum PlayerRoguelikePlayerEventType
{
    NONE = -1,
    GAME_INIT_MODE_RELIC = 0,
    GAME_INIT_TEAM = 1,
    GAME_INIT_RELIC = 2,
    GAME_INIT_GIFT = 3,
    GAME_INIT_SUPPORT = 4,
    GAME_INIT_SUPPORT_MULTI = 5,
    GAME_INIT_RECRUIT_SET = 6,
    GAME_INIT_RECRUIT = 7,
    GAME_INIT_EXPLORE_TOOL = 8,
    GAME_INIT_END = 9,
    RECRUIT = 10,
    BATTLE = 11,
    BATTLE_REWARD = 12,
    SCENE = 13,
    SHOP = 14,
    GAME_SETTLE = 15,
    DICE = 16,
    SACRIFICE = 17,
    EXPEDITION = 18,
    BATTLE_SHOP = 19,
    PREDICT = 20,
    ALCHEMY = 21,
    ALCHEMY_REWARD = 22,
    CHANGE_COPPER = 23,
    DRAW_COPPER = 24,
    USE_STASHED_TICKET = 25,
    GILD_COPPER = 26,
}
