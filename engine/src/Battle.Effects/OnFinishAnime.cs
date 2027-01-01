using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class OnFinishAnime : Effect.Behaviour
{
    public string _triggerName;
    public bool _isTrigger;
    public bool _triggerValue;
    public bool _isInt;
    public bool _needStopParticleSystemWhenRecycle;
    public Animator m_animator;
    public int m_property;

    public override bool needStopParticleSystemWhenRecycle
    {
        [Rva(0x12bd930)] [Visual] get { return default; }
    }
    [Rva(0x12bd6e0)] [Visual] public override void Init(Effect effect) { base.Init(effect); }
    [Rva(0x12bd7d0)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12bd8a0)] [Visual] public OnFinishAnime() { }
}
