using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class PauseEffectDuringCasting : AbstractEffectEmitter
{
    public string _effect;
    public AbilityStandard.Event _startEv;
    public AbilityStandard.Event _endEv;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_effectHolder;

    [Rva(0x1089a70)] public override void OnEvent(AbilityStandard.Event ev) { if (ev == _startEv) _OnPause(); else if (ev == _endEv) _OnUnpause(); }
    [Rva(0x1089a00)] public override void OnCastFinish(Ability.FinishReason reason) { _OnUnpause(); }
    [Rva(0x1089c30)] public void _OnPause() { if (owner == null) return; var fx = owner.GetBuffEffect(_effect); if (fx == null) return; fx.isPaused = true; m_effectHolder = fx; }
    [Rva(0x1089d70)] public void _OnUnpause() { if (!m_effectHolder.isValid) return; m_effectHolder.Lock().isPaused = false; m_effectHolder = null; }
    [Rva(0x1089960)] public override void GatherEffects(List<string> effects) { if (!string.IsNullOrEmpty(_effect)) effects.Add(_effect); }
    [Rva(0x1089e50)] [Visual] public PauseEffectDuringCasting() { }
}
