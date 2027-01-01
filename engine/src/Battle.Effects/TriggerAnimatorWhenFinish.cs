using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class TriggerAnimatorWhenFinish : Effect.Behaviour
{
    public string _customKey;
    public Animator m_animator;
    public static int s_finishTrigger;
    public int m_finishTrigger;

    [Rva(0x12d7e70)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12d7db0)] [Visual] public void Awake() { }
    [Rva(0x12d8050)] [Visual] public TriggerAnimatorWhenFinish() { }
    static TriggerAnimatorWhenFinish() { } // .cctor 0x12d8000: static data is imported from original memory
}
