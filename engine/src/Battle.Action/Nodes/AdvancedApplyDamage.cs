using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AdvancedApplyDamage : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public DamageType _damageType;
        public string _atkScaleVar;
        public float _defaultAtkScale;
        public SourceApplyWay _applyWay;
        public bool _baseOnHostAtk;
        public bool _emitSourceOnCalculateDamage;
        public Modifier.SourceAttackType _attackType;
        public bool _forceUseProjectileCachedAtk;
        public bool _ignoreForSp;
        public DamageTypeMask _ignoreMissFlag;
        public Modifier.CancelReasonMask _ignoreCancelReasonMask;
        public string _modifierKey;
        public bool _assignRealDamageToBB;
        public bool _assignFinalDamageToBB;
        public bool _skipModifierEvent;
        public bool _noSource;
        public bool _onlyUseSourceOnCalculateDamage;
        public bool _getCachedAtkFromBlackboard;
        public string _cachedAtkKey;
        public bool _useSourceWhenUseCachedAtk;
        public bool _setSharedFlag;
        public Modifier.SharedFlagIndex _sharedFlagIndex;
        public FP m_cachedAtk;

        public override SourceType allowedSource
        {
            [Rva(0x1153070)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x11530d0)] get { return ActionPurposeMask.DAMAGE; }
        }
        [Rva(0x1152240)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var source = GetActionTarget(ref snapshot, _sourceType);
        var target = GetActionTarget(ref snapshot, _targetType);
        if (_forceUseProjectileCachedAtk && _getCachedAtkFromBlackboard)
            m_cachedAtk = blackboard.GetFpOrDefault(_cachedAtkKey, m_cachedAtk, true);
        if (target == null || (source == null && m_cachedAtk < (FP)0)) return false;
        var scale = _SetAtkScale(blackboard, source);
        Modifier m;
        if (_baseOnHostAtk)
        {
            if (source is not Character character || !character.TryGetAtkAsHostBased(out var atk)) return false;
            m = _emitSourceOnCalculateDamage
                ? BattleUtil.CalculateDamageByAtkWithSourceOnCalDmg(atk, source, target, _damageType, _applyWay, scale, _attackType)
                : BattleUtil.CalculateDamageByAtkNoSource(atk, target, _damageType, _applyWay, scale, _attackType);
        }
        else if (_noSource && !_onlyUseSourceOnCalculateDamage)
            m = BattleUtil.CalculateDamageByAtkNoSource(source.atk, target, _damageType, _applyWay, scale, _attackType);
        else if (_forceUseProjectileCachedAtk && _useSourceWhenUseCachedAtk && source != null)
            m = BattleUtil.CalculateDamageByAtkWithSourceOnCalDmg(m_cachedAtk, source, target, _damageType, _applyWay, scale, _attackType);
        else if (source == null || _forceUseProjectileCachedAtk)
            m = BattleUtil.CalculateDamageByAtkNoSource(m_cachedAtk, target, _damageType, _applyWay, scale, _attackType);
        else m = BattleUtil.CalculateDamageBySource(source, target, _damageType, _applyWay, scale, _attackType);
        m.ignoreForSp = _ignoreForSp;
        m.SetIgnoreMissFlag(_ignoreMissFlag, true);
        m.SetIgnoreCancelReasonMask(_ignoreCancelReasonMask);
        m.AddCustomKey(_modifierKey);
        BattleUtil.AddCustomKeyFromBlackboard(ref m, blackboard, null);
        if (_skipModifierEvent) m.SetSharedFlag((Modifier.SharedFlagIndex)7);
        if (_setSharedFlag) m.SetSharedFlag(_sharedFlagIndex);
        if (!_baseOnHostAtk && _noSource && _onlyUseSourceOnCalculateDamage) m.AssignSource((Entity)null);
        bool result = target.ApplyModifier(ref m, false);
        if (_assignRealDamageToBB && blackboard != null) blackboard.Assign("value", TSMath.Abs(m.realDelta));
        if (_assignFinalDamageToBB && blackboard != null) blackboard.Assign("value", TSMath.Abs(m.finalDelta));
        return result;
    }
        [Rva(0x1152ce0)] public virtual FP _SetAtkScale(Blackboard blackboard, Entity source) { return blackboard.GetFpOrDefault(_atkScaleVar,(FP)_defaultAtkScale,true); }
        [Rva(0x1152bf0)] public void PreprocessForProjectile(Entity source) { m_cachedAtk=source!=null?source.atk:(FP)(-1); }
        [Rva(0x1152dd0)] public bool _TryGetAtkAsHostBased(Entity source, out FP atk) { throw new NoImpl(0x1152dd0); }
        [Rva(0x1152f40)] public AdvancedApplyDamage() { throw new NoImpl(0x1152f40); }
    }
}
