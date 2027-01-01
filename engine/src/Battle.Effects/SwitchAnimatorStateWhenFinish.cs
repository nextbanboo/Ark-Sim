using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class SwitchAnimatorStateWhenFinish : Effect.Behaviour
{
    public Animator m_animator;
    public string _stateName;

    [Rva(0x12cc5b0)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12cc530)] [Visual] public void Awake() { }
    [Rva(0x12cc6f0)] [Visual] public SwitchAnimatorStateWhenFinish() { }
}
