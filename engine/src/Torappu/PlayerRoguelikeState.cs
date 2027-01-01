using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum PlayerRoguelikeState
{
    NONE = 0,
    GAME_REWARD_RELIC = 1,
    GAME_REWARD_SCENE = 2,
    GAME_REWARD_RECRUIT = 3,
    MOVE_WAIT = 4,
    BUY_WAIT = 5,
    CHOICE_WAIT = 6,
    REWARD_WAIT = 7,
    BATTLE_WAIT_START = 8,
    BATTLE_WAIT_END = 9,
    GAME_END = 10,
}
