using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Skills;

public partial class BuffDuringSkill : BasicSkill.Behaviour, IEffectSource, IBuffSource
{
    public BuffData[] _buffs;
    public List<uint> m_buffUid;

    [Rva(0xd8ae40)] public override void OnSkillStart() { base.OnSkillStart();if(owner==null)return;_ClearBuffs();owner.AddBuffsToIdList(m_buffUid,_buffs,owner,skill.ability,skill.blackboard,null,null); }
    [Rva(0xd8add0)] public override void OnSkillEnd() { base.OnSkillEnd();_ClearBuffs(); }
    [Rva(0xd8ad60)] public void GatherEffects(List<string> effects) { throw new NoImpl(0xd8ad60); }
    [Rva(0xd8acd0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0xd8acd0); }
    [Rva(0xd8afc0)] public void _ClearBuffs() { if(owner==null)return;owner.RemoveBuffs(m_buffUid);m_buffUid.Clear(); }
    [Rva(0xd8b0b0)] public BuffDuringSkill() { throw new NoImpl(0xd8b0b0); }
}
