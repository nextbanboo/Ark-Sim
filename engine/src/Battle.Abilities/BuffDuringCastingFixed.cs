using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BuffDuringCastingFixed : AbilityStandard.Behaviour, IEffectSource, IBuffSource
{
    public BuffData[] _buffs;
    public List<uint> m_buffUid;

    [Rva(0x1066ea0)] public override void OnCastStart() { base.OnCastStart();if(owner!=null){_ClearBuffs();owner.AddBuffsToIdList(m_buffUid,_buffs,owner,ability,ability.blackboard,null,null);} }
    [Rva(0x1066e20)] public override void OnCastFinish(Ability.FinishReason reason) { base.OnCastFinish(reason); _ClearBuffs(); }
    [Rva(0x1066db0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1066db0); }
    [Rva(0x1066d20)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1066d20); }
    [Rva(0x10670a0)] public void _ClearBuffs() { if(owner==null)return;owner.RemoveBuffs(m_buffUid);m_buffUid.Clear(); }
    [Rva(0x1067010)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);if((int)ev==1)_ClearBuffs(); }
    [Rva(0x1067190)] public BuffDuringCastingFixed() { throw new NoImpl(0x1067190); }
}
