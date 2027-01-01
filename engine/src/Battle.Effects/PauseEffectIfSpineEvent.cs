using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class PauseEffectIfSpineEvent : Effect.Behaviour
{
    public bool _pauseAtStart;
    public bool _useBehaviourPause;
    public bool _invertSpineEventMapping;
    public string[] onlyCheckedAnimations;
    public UnitAnimator m_animator;

    [Rva(0x12c16a0)] public override void OnPlay()
    {
        base.OnPlay();
        if (owner != null)
        {
            owner.Lock().eventPool.On(Entity.Event.ON_ACTIVATE_EFFECT_EVENT, _OnPlayEffect);
            owner.Lock().eventPool.On(Entity.Event.ON_DEACTIVATE_EFFECT_EVENT, _OnPauseEffect);
            m_animator = ((Unit)owner.Lock()).animator;
        }
        if (_pauseAtStart) _SetPause(true);
    }
    [Rva(0x12c1c40)] public void _OnPlayEffect(object arg) { _SetPause(_invertSpineEventMapping); }
    [Rva(0x12c1bc0)] public void _OnPauseEffect(object arg) { _SetPause(!_invertSpineEventMapping); }
    [Rva(0x12c1450)] public override void OnFinish()
    {
        base.OnFinish();
        if (owner == null) return;
        owner.Lock().eventPool.Remove(Entity.Event.ON_ACTIVATE_EFFECT_EVENT, _OnPlayEffect);
        owner.Lock().eventPool.Remove(Entity.Event.ON_DEACTIVATE_EFFECT_EVENT, _OnPauseEffect);
    }
    [Rva(0x12c1cc0)] public void _SetPause(bool pause) { if (_useBehaviourPause) SetBehaviourPause(pause); else isPaused = pause; }
    [Rva(0x12c1a40)] [Visual] public void Update() { }
    [Rva(0x12c1d50)] public PauseEffectIfSpineEvent() { onlyCheckedAnimations = new string[0]; }
}
