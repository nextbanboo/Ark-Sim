using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BuffToOwnerDuringAbility : AbilityStandard.Behaviour, IEffectSource, IBuffSource
{
    public AbilityStandard.Event _startEvent;
    public AbilityStandard.Event _endEvent;
    public BuffData[] _buffs;
    public bool _forceFinishBuffOnCastEnd;
    public List<uint> m_buffUid;
    public bool m_buffAdded;

    [Rva(0x1068370)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1068370); }
    [Rva(0x10682e0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x10682e0); }
    [Rva(0x1068610)] public void _AddBuffs() { throw new NoImpl(0x1068610); }
    [Rva(0x1068770)] public void _ClearBuffs() { if(owner==null)return;owner.RemoveBuffs(m_buffUid);m_buffUid.Clear(); }
    [Rva(0x10683e0)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);if(!m_buffAdded && ev==_startEvent){if(owner!=null){_ClearBuffs();owner.AddBuffsToIdList(m_buffUid,_buffs,owner,ability,ability.blackboard,null,null);}m_buffAdded=true;}if(m_buffAdded && ev==_endEvent){_ClearBuffs();m_buffAdded=false;}if(_forceFinishBuffOnCastEnd && m_buffAdded && (int)ev==3){_ClearBuffs();m_buffAdded=false;}if(m_buffAdded && (int)ev==1){_ClearBuffs();m_buffAdded=false;} }
    [Rva(0x1068860)] public BuffToOwnerDuringAbility() { throw new NoImpl(0x1068860); }
}
