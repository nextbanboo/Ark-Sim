using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class AnimationConsts
{
    public const string IDLE_KEY = "Idle";
    public const string DIE_KEY = "Die";
    public const string BORN_KEY = "Born";
    public const string MOVE_KEY = "Move";
    public const string SKILL_KEY = "Skill";
    public const string DEFAULT_KEY = "Default";
    public const string UNBALANCE_KEY = "Default";
    public const string DISAPPEAR_KEY = "Disappear";
    public const string APPEAR_KEY = "Appear";
    public const string REBORN_KEY = "Reborn";
    public const string STUN_KEY = "Stun";
    public const string HIDE_KEY = "Hide";
    public const string REACHEXIT_KEY = "ReachExit";
    public const string ON_ATTACK_EVENT = "OnAttack";
    public const string ON_ATTACK_FINISHED_EVENT = "OnAttackFinished";
    public const string ON_PLAY_AUDIO_EVENT = "OnPlayAudio";
    public const string ON_PLAY_AUDIO_EVENT_1 = "OnPlayAudio_1";
    public const string ON_PLAY_AUDIO_EVENT_2 = "OnPlayAudio_2";
    public const string ON_PLAY_AUDIO_EVENT_3 = "OnPlayAudio_3";
    public static List<string> ON_PLAY_AUDIO_EVENTS;
    public const string ON_PLAY_EFFECT_EVENT = "OnPlayEffect";
    public const string ON_ACTIVATE_EFFECT_EVENT = "OnActivateEffect";
    public const string ON_DEACTIVATE_EFFECT_EVENT = "OnDeactivateEffect";

    static AnimationConsts() { } // .cctor 0x67f9d0: static data is imported from original memory
}
