using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BuffAfterAffecting : AbilityStandard.Behaviour, IEffectSource, IBuffSource
{
    public BuffData[] _buffs;
    public bool _onlyCheckOnStopAffect;
    public bool m_waitForAffectingEnd;

    [Rva(0x1066c00)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_waitForAffectingEnd=false; }
    [Rva(0x1066800)] public override void OnEvent(AbilityStandard.Event ev) { base.OnEvent(ev);if((int)ev==2)m_waitForAffectingEnd=true; }
    [Rva(0x1066700)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1066700); }
    [Rva(0x1066790)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x1066790); }
    [Rva(0x1066a10)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(_onlyCheckOnStopAffect||!m_waitForAffectingEnd||ability.isAffecting)return;m_waitForAffectingEnd=false;for(int i=0;i<_buffs.Length;i++)owner.AddBuff(_buffs[i],owner,ability,ability.blackboard,null,null,null); }
    [Rva(0x1066880)] public override void OnStopAffect() { if(!_onlyCheckOnStopAffect)return;for(int i=0;i<_buffs.Length;i++)owner.AddBuff(_buffs[i],owner,ability,ability.blackboard,null,null,null); }
    [Rva(0x1066c90)] public BuffAfterAffecting() { throw new NoImpl(0x1066c90); }
}
