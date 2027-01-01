using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class FinishEffectIf : Torappu.Battle.Effects.Effect.Behaviour
{
    public bool _finishIfOwnerInvalid;
    public bool _finishIfCurrentAnimFinish;
    public bool _finishIfNotDummy;
    public Animator m_animator;

    [Rva(0x12b1970)] public void Update() { throw new NoImpl(0x12b1970); }
    [Rva(0x12b18e0)] public void Awake() { throw new NoImpl(0x12b18e0); }
    [Rva(0x12b1c00)] public FinishEffectIf() { throw new NoImpl(0x12b1c00); }
}
