using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Skills;

public partial class ReadySkillEffect : BasicSkill.Behaviour, IEffectSource
{
    public string[] _effects;
    public bool _stopBeforeCast;
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> m_effects;
    public bool m_effectsCreated;

    public bool effectsCreated
    {
        [Rva(0xd954d0)] get { return m_effectsCreated; }
    }
    public List<ObjectPtr<Torappu.Battle.Effects.Effect>> effects
    {
        [Rva(0xd95530)] get { return m_effects; }
    }
    [Rva(0xd94cf0)] public void GatherEffects(List<string> effects) { foreach(var e in _effects)effects.Add(e); }
    [Rva(0xd94fc0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(m_effectsCreated || !skill.IsAvailable(PlayerSide.DEFAULT))return;foreach(var e in _effects)if(!string.IsNullOrEmpty(e))m_effects.Add(BattleController.instance.CreateEffect(e,owner,owner,1f));m_effectsCreated=true; }
    [Rva(0xd94f40)] public override void OnSkillStart() { base.OnSkillStart();if(_stopBeforeCast)_ClearEffect(); }
    [Rva(0xd94ed0)] public override void OnSkillEnd() { base.OnSkillEnd();_ClearEffect(); }
    [Rva(0xd94de0)] public override void OnInit() { base.OnInit();_ClearEffect(); }
    [Rva(0xd94e50)] public override void OnOwnerFinish(Entity.FinishReason reason) { base.OnOwnerFinish(reason);_ClearEffect(); }
    [Rva(0xd95220)] public void _ClearEffect() { foreach(var p in m_effects)if(p.isValid)p.Lock().FinishMe(false);m_effects.Clear();m_effectsCreated=false; }
    [Rva(0xd95410)] public ReadySkillEffect() { m_effects=new(); }
}
