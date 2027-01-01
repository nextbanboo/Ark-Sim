using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BuffToOwner : AbilityStandard.Behaviour, IEffectSource, IBuffSource
{
    public ExtraCondition _extraCondition;
    public AbilityStandard.Event _extraConditionTiming;
    public int _maxTarget;
    public bool _loadMaxTargetFromBlackboard;
    public AbilityStandard.Event _runActionOnEvent;
    public BuffData[] _buffs;
    public bool _onlyRunOnce;
    public bool m_run;
    public int m_maxTargetNum;
    public bool m_extraConditionFlag;

    public bool ExtraConditionNotNone
    {
        [Rva(0x10690b0)] get { return _extraCondition != BuffToOwner.ExtraCondition.NONE; }
    }
    public bool ExtraCondition1
    {
        [Rva(0x1069050)] get { return _extraCondition == BuffToOwner.ExtraCondition.VALID_CAST_TARGETS_LESS_THAN_MAX_TARGET; }
    }
    [Rva(0x1068cc0)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);if(_extraCondition==ExtraCondition.VALID_CAST_TARGETS_LESS_THAN_MAX_TARGET)m_maxTargetNum=blackboard==null || !_loadMaxTargetFromBlackboard?_maxTarget:blackboard.GetIntOrDefault("max_target",_maxTarget,false); }
    [Rva(0x1068aa0)] public override void OnEvent(AbilityStandard.Event ev) { if(_extraCondition!=ExtraCondition.NONE && ev==_extraConditionTiming){if(_extraCondition==ExtraCondition.VALID_CAST_TARGETS_LESS_THAN_MAX_TARGET){int n=0;for(int i=0;i<(castTargets?.Count??0);i++)if(BattleUtil.ValidAndAlive(castTargets[i]))n++;m_extraConditionFlag=n<m_maxTargetNum;}else if(_extraCondition==ExtraCondition.DISABLE_OVERRIDE_BUFF){m_extraConditionFlag=true;foreach(var d in _buffs)if(ability.owner.ContainsBuff(d.buffKey)){m_extraConditionFlag=false;break;}}}if(ev==_runActionOnEvent){if(_extraCondition!=ExtraCondition.NONE){if(!m_extraConditionFlag)return;m_extraConditionFlag=false;}if(!_onlyRunOnce||!m_run){_AddBuffs();m_run=true;}} }
    [Rva(0x1068d90)] public void _AddBuffs() { ObjectPtr<Entity> p=ability.owner;for(int i=0;i<_buffs.Length;i++)if(p.isValid)p.Lock().AddBuff(_buffs[i],owner,ability,ability.blackboard,null,null,null); }
    [Rva(0x1068a40)] public override void OnCastStart() { m_run=false; }
    [Rva(0x1068940)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1068940); }
    [Rva(0x10689d0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x10689d0); }
    [Rva(0x1068fb0)] public BuffToOwner() { throw new NoImpl(0x1068fb0); }

    public enum ExtraCondition
    {
        NONE = 0,
        VALID_CAST_TARGETS_LESS_THAN_MAX_TARGET = 1,
        DISABLE_OVERRIDE_BUFF = 2,
    }
}
