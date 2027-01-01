using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ChainedSelectorWithFilter : RangeSelector
{
    public SideType _targetSide;
    public MotionMask _targetMotion;
    public EntityCategory _targetCategory;
    public bool _ignoreTargetFree;
    public int _maxTarget;
    public FilterUtil.FilterType _filterType;
    public bool _useChainPrefix;
    public bool _useAdditionalTargetCount;
    public bool _ignoreHealFree;
    public bool _ignoreAllyTargetFree;
    public TargetValidator _freeJumpValidator;
    public TargetValidator _extraValidator;
    public List<Entity> m_targets;
    public Entity m_lastTarget;
    public int m_maxTarget;
    public bool m_validatorInited;

    public TargetValidator freeJumpValidator
    {
        [Rva(0xa6d160)] get { throw new NoImpl(0xa6d160); }
    }
    public TargetValidator extraValidator
    {
        [Rva(0xa6d0f0)] get { _InitValidatorsIfNot(); return _extraValidator; }
    }
    public override SideType targetSide
    {
        [Rva(0xa6d3b0)] get { return _targetSide; }
    }
    public override MotionMask targetMotion
    {
        [Rva(0xa6d350)] get { return _targetMotion; }
    }
    public override EntityCategory targetCategory
    {
        [Rva(0xa6d2f0)] get { return _targetCategory; }
    }
    public override bool ignoreTargetFree
    {
        [Rva(0xa6d290)] get { return _ignoreTargetFree; }
    }
    public override bool ignoreHealFree
    {
        [Rva(0xa6d230)] get { return _ignoreHealFree; }
    }
    public override bool ignoreAllyTargetFree
    {
        [Rva(0xa6d1d0)] get { return _ignoreAllyTargetFree; }
    }
    [Rva(0xa6c920)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);
        m_maxTarget = _maxTarget;
        if (blackboard != null)
        {
            int extra = _useAdditionalTargetCount ? blackboard.GetIntOrDefault(_useChainPrefix ? "chain.extra_value" : "extra_value", 0, true) : 0;
            m_maxTarget = blackboard.GetIntOrDefault(_useChainPrefix ? "chain.max_target" : "max_target", _maxTarget, true) + extra;
        }
        m_validatorInited = false; }
    [Rva(0xa6c2d0)] public override ReusableList<Entity> DoFindTargets_DISPOSE(Vector2 pos) { m_targets.Clear();
        var result = m_range.FindTargets_DISPOSE(pos, m_targetOptions, validateTargetFunc);
        if (Map.instance.TryGetCharacterByPos(GridPosition.FromVectorPosition(pos), out var first))
        {
            m_lastTarget = first;
            m_targets.Add(m_lastTarget);
            result.Clear();
            int n = _IsFreeJump(m_lastTarget) ? m_maxTarget : m_maxTarget - 1;
            for (int i = 0; i < n; i++)
                using (var near = m_range.FindTargets_DISPOSE(CollectionExtensions.Last(m_targets).mapPosition, m_targetOptions, validateTargetFunc))
                {
                    m_lastTarget = _PickTarget(near);
                    if (m_lastTarget == null)
                        break;
                    if (_IsFreeJump(m_lastTarget))
                        i--;
                    m_targets.Add(m_lastTarget);
                }
            result.AddRange(m_targets);
        }
        else
            result.Clear();
        OnPostFilter(result);
        return result; }
    [Rva(0xa6cf20)] public Entity _PickTarget(List<Entity> targets) { if (targets == null || targets.Count == 0) return null; FilterUtil.Filter(targets, owner, 1, _filterType); return targets.Count == 0 ? null : targets[0]; }
    [Rva(0xa6caa0)] public override bool ValidateTarget(Entity target) { _InitValidatorsIfNot(); if (_extraValidator != null && !extraValidator.Validate(target)) return false; return base.ValidateTarget(target) && !m_targets.Contains(target); }
    [Rva(0xa6c860)] public override void OnPostFilter(List<Entity> candidates) { }
    [Rva(0xa6c8c0)] public override void OnPostFilter(List<Tile> candidates) { }
    [Rva(0xa6cdd0)] public bool _IsFreeJump(Entity target) { if (_freeJumpValidator == null) return false; _InitValidatorsIfNot(); return _freeJumpValidator.Validate(target); }
    [Rva(0xa6cc40)] public void _InitValidatorsIfNot() { if (m_validatorInited) return; if (_freeJumpValidator != null) _freeJumpValidator.SetData(owner, ability.blackboard, false); if (_extraValidator != null) _extraValidator.SetData(owner, ability.blackboard, false); m_validatorInited = true; }
    [Rva(0xa6d030)] public ChainedSelectorWithFilter() { throw new NoImpl(0xa6d030); }
}
