using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Skills;

public partial class BuffAfterSkill : BasicSkill.Behaviour, IEffectSource, IBuffSource
{
    public BuffData[] _buffs;
    public bool m_waitForSkillEnd;

    [Rva(0xd8ab70)] public override void OnSkillStart() { base.OnSkillStart();if(owner==null)return;m_waitForSkillEnd=true; }
    [Rva(0xd8a9b0)] public override void OnSkillEnd() { base.OnSkillEnd();if(!m_waitForSkillEnd)return;foreach(var b in _buffs)owner.AddBuff(b,owner,skill.ability,skill.blackboard,null,null,null);m_waitForSkillEnd=false; }
    [Rva(0xd8a940)] public void GatherEffects(List<string> effects) { throw new NoImpl(0xd8a940); }
    [Rva(0xd8a8b0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xd8a8b0); }
    [Rva(0xd8ac40)] public BuffAfterSkill() { throw new NoImpl(0xd8ac40); }
}
