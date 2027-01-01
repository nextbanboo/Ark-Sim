using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class PauseAnotherEffect : Effect.Behaviour
{
    public string _effect;
    public float _preDelay;
    public bool _checkUpdate;
    public ObjectPtr<Effect> m_effectHolder;
    public bool m_markPreDelay;
    public float m_preDelayCounter;

    [Rva(0x12bf390)] [Visual] public override void OnPlay() { }
    [Rva(0x12bf320)] [Visual] public override void OnFinish() { }
    [Rva(0x12bf560)] [Visual] public void _OnPause() { }
    [Rva(0x12bf6d0)] [Visual] public void _OnUnpause() { }
    [Rva(0x12bf450)] [Visual] public void Update() { }
    [Rva(0x12bf7b0)] [Visual] public PauseAnotherEffect() { }
}
