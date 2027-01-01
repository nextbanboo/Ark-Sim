using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct BattleVoiceOption
{
    public static BattleVoiceOption INVALID;
    public BattleVoiceType voiceType;
    public int priority;
    public bool overlapIfSamePriority;
    public float cooldown;
    public float delay;

    public bool isValid
    {
        [Rva(0x24645a0)] get { throw new NoImpl(0x24645a0); }
    }
    static BattleVoiceOption() { } // .cctor 0x2464530: static data is imported from original memory

    public enum BattleVoiceType
    {
        BATTLE_START = 0,
        ENCOUNTER_ENEMY = 1,
        PLACE_CHAR = 2,
        FOCUS_CHAR = 3,
        SKILL_ACTIVE = 4,
        SKILL_PASSIVE_IMP = 5,
        SKILL_PASSIVE_NOR = 6,
        NORMAL_ATTACK = 7,
        E_NUM = 8,
    }
}
