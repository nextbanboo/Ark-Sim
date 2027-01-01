using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ReadyEnemySkillEffect : EnemySkill.Behaviour, IEffectSource
{
    public string _effect;
    public bool _stopBeforeCast;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_effectPtr;

    [Rva(0x726130)] public void GatherEffects(List<string> effects) { if (!string.IsNullOrEmpty(_effect)) effects.Add(_effect); }
    [Rva(0x7261d0)] public override void OnAttach() { base.OnAttach();_ClearEffect(); }
    [Rva(0x726340)] public override void OnDetach() { base.OnDetach();_ClearEffect(); }
    [Rva(0x7263b0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(string.IsNullOrEmpty(_effect)||m_effectPtr.isValid)return;if(!skill.CheckAvailable())return;m_effectPtr=BattleController.instance.CreateEffect(_effect,owner,owner,1f); }
    [Rva(0x7262c0)] public override void OnCastStart() { base.OnCastStart();if(_stopBeforeCast)_ClearEffect(); }
    [Rva(0x726240)] public override void OnCastFinish(Ability.FinishReason reason) { base.OnCastFinish(reason);_ClearEffect(); }
    [Rva(0x726590)] public void _ClearEffect() { if(!m_effectPtr.isValid)return;m_effectPtr.Lock().FinishMe(false);m_effectPtr=null; }
    [Rva(0x726670)] [Visual] public ReadyEnemySkillEffect() { }
}
