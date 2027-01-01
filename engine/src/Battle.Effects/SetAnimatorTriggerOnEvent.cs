using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class SetAnimatorTriggerOnEvent : Effect.Behaviour
{
    public EffectEvent _event;
    public string _animatorTriggerName;
    public Animator m_animator;

    [Rva(0x12c5cf0)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12c5c70)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12c5da0)] [Visual] public SetAnimatorTriggerOnEvent() { }

    public enum EffectEvent
    {
        ON_FINISH = 0,
    }
}
