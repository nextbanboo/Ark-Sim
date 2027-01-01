using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BuffToCastTargets : AbilityStandard.Behaviour, IEffectSource, IBuffSource
{
    public bool _limitTargetNum;
    public int _maxNum;
    public FilterUtil.FilterType _postFilter;
    public ExtraCondition _extraCondition;
    public bool _clearBuffWhenChangeTarget;
    public bool _alsoClearBuffWhenCastInterrupted;
    public BuffData[] _buffs;
    public int m_maxTargetNum;
    public readonly List<Entity> m_validCastTargets;
    public ObjectPtr<Entity> m_lastTarget;
    public List<uint> m_lastTargetBuffUids;

    public bool NotFilterTypeAll
    {
        [Rva(0x10681c0)] get { return (uint)_postFilter > 0; }
    }
    public bool NotFilterTypeAllAndLimitTargetNum
    {
        [Rva(0x1068150)] get { return _postFilter != 0 && _limitTargetNum; }
    }
    public bool castTargetsEqualToOne
    {
        [Rva(0x1068220)] get { return _extraCondition == ExtraCondition.VALID_CAST_TARGETS_EQUAL_TO_ONE; }
    }
    public bool clearBuffWhenChangeTarget
    {
        [Rva(0x1068280)] get { return _clearBuffWhenChangeTarget; }
    }
    [Rva(0x1067d60)] public override void SetData(Blackboard blackboard)
    {
        base.SetData(blackboard);
        m_maxTargetNum = _limitTargetNum ? _maxNum : 0x80;
        if (_limitTargetNum && blackboard != null) m_maxTargetNum = blackboard.GetIntOrDefault("max_target", m_maxTargetNum, false);
    }
    [Rva(0x1067a80)] public override void OnEvent(AbilityStandard.Event ev)
    {
        if (ev == AbilityStandard.Event.ON_SPELL_ON)
        {
            m_validCastTargets.Clear();
            for (int i = 0; i < Torappu.CollectionExtensions.SafeCount(castTargets); ++i)
                if (BattleUtil.ValidAndAlive(castTargets[i])) m_validCastTargets.Add(castTargets[i].Lock());
            FilterUtil.Filter(m_validCastTargets, owner, m_maxTargetNum, _postFilter);
            if (_extraCondition == ExtraCondition.VALID_CAST_TARGETS_EQUAL_TO_ONE && m_validCastTargets.Count > 1) m_validCastTargets.Clear();
        }
        else if (ev == AbilityStandard.Event.ON_DETACHED && _clearBuffWhenChangeTarget) _RemoveLastTargetBuffsAndClear();
    }
    [Rva(0x1067730)] public override void OnCastOnTarget(Entity target)
    {
        base.OnCastOnTarget(target);
        if (!m_validCastTargets.Contains(target)) return;
        if (!_clearBuffWhenChangeTarget)
        {
            foreach (var buff in _buffs) target.AddBuff(buff, owner, ability, ability.blackboard, null, null, null);
            return;
        }
        if (m_lastTarget.Lock() != target) _ResetTarget(target);
        target.AddBuffsToIdList(m_lastTargetBuffUids, _buffs, owner, ability, ability.blackboard, null, null);
    }
    [Rva(0x10676a0)] public override void OnCastFinish(Ability.FinishReason reason)
    {
        base.OnCastFinish(reason);
        if (_clearBuffWhenChangeTarget && _alsoClearBuffWhenCastInterrupted && (int)reason != 0) _RemoveLastTargetBuffsAndClear();
    }
    [Rva(0x10675a0)] public void GatherBuffs(List<BuffData> results) { results.AddRange(_buffs); }
    [Rva(0x1067630)] public void GatherEffects(List<string> effects) { ResourceCollector.GatherEffectsFromBuff(effects, this); }
    [Rva(0x1067e20)] public void _RemoveLastTargetBuffsAndClear()
    {
        if (BattleUtil.ValidAndAlive(m_lastTarget)) m_lastTarget.Lock().RemoveBuffs(m_lastTargetBuffUids);
        if (m_lastTargetBuffUids != null && m_lastTargetBuffUids.Count > 0) m_lastTargetBuffUids.Clear();
        m_lastTarget = default;
    }
    [Rva(0x1067f50)] public void _ResetTarget(Entity target)
    {
        _RemoveLastTargetBuffsAndClear();
        m_lastTargetBuffUids ??= new List<uint>();
        m_lastTarget = new ObjectPtr<Entity>(target);
    }
    [Rva(0x1068060)] public BuffToCastTargets() { throw new NoImpl(0x1068060); }

    public enum ExtraCondition
    {
        NONE = 0,
        VALID_CAST_TARGETS_EQUAL_TO_ONE = 1,
    }
}
