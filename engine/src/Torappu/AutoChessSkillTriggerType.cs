using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public enum AutoChessSkillTriggerType
{
    ALWAYS = 0,
    ON_TAKE_DAMAGE = 1,
    ATTACK_RANGE_ENEMY = 2,
    SKILL_RANGE_ENEMY = 3,
    CUSTOM_RANGE_ENEMY = 4,
    ATTACK_RANGE_ALLY = 5,
    SKILL_RANGE_ALLY = 6,
    CUSTOM_RANGE_ALLY = 7,
    COMBAT_OR_ATTACK = 8,
    GLOBAL_RANGE_ENEMY = 9,
    AUTO_STOP = 10,
    MLYSS_S = 11,
    MARCIL_S2 = 12,
    APHRIS_S3 = 13,
    INVALID_IN_SKILL = 14,
}
