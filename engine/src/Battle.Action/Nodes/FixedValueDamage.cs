using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FixedValueDamage : ActionNode, IDamageOrHealSourceNode
    {
        public DamageType _damageType;
        public string _damageKey;
        public string _atkScaleKey;
        public bool _ignoreForSp;
        public Modifier.SourceAttackType _attackType;
        public bool _skipModifierEvent;
        public bool _considerUnhurtable;
        public bool _noSourceDamage;
        public ActionTargetType _targetType;
        public bool _assignRealDamageToBB;
        public bool _assignFinalDamageToBB;
        public bool _multiplierByKey;
        public string _multiplierKey;
        public ActionTargetType _damageSourceType;
        public ActionTargetType _damageTargetType;
        public bool _triggerOnCalculateDamage;
        public bool _isEnvDamage;
        public Modifier.CancelReasonMask _ignoreCancelReasonMask;
        public bool _forceDisplayDamageNum;
        public bool _undeadable;
        public string _modifierKey;
        public bool _devideDamageFromAbilityCnt;

        public override SourceType allowedSource
        {
            [Rva(0x1160500)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1160560)] get { throw new NoImpl(0x1160560); }
        }
        [Rva(0x115fcc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var target = GetActionTarget(ref snapshot, _targetType);
        var receiver = GetActionTarget(ref snapshot, _damageTargetType);
        var source = GetActionTarget(ref snapshot, _damageSourceType);
        if (target == null || receiver == null) return false;
        var atk = blackboard.GetFpOrDefault(_damageKey, (FP)0, true);
        if (_multiplierByKey) atk *= (FP)blackboard.GetFloatOrDefault(_multiplierKey, 1f, false);
        if (_devideDamageFromAbilityCnt && snapshot.buff != null && snapshot.buff.ability != null)
        {
            var ability = snapshot.buff.ability as AbilityStandard;
            if (ability == null || CollectionExtensions.IsNullOrEmpty(ability.castTargets)) return false;
            atk /= (FP)ability.castTargets.Count;
        }
        var scale = blackboard.GetFpOrDefault(_atkScaleKey, (FP)1, false);
        var m = source == null || _noSourceDamage
            ? BattleUtil.CalculateDamageByAtkNoSource(atk, target, _damageType, 0, scale, _attackType)
            : _triggerOnCalculateDamage
                ? BattleUtil.CalculateDamageByAtkWithSourceOnCalDmg(atk, source, target, _damageType, 0, scale, _attackType)
                : BattleUtil.CalculateDamageByAtkWithSourceNoOnCalDmg(atk, source, target, _damageType, 0, scale, _attackType);
        m.ignoreForSp = _ignoreForSp;
        if (_skipModifierEvent)
        {
            m.SetSharedFlag((Modifier.SharedFlagIndex)7);
            if (_considerUnhurtable) m.SetSharedFlag((Modifier.SharedFlagIndex)15);
        }
        if (_isEnvDamage) m.SetSharedFlag((Modifier.SharedFlagIndex)5);
        m.SetIgnoreCancelReasonMask(_ignoreCancelReasonMask);
        if (_forceDisplayDamageNum) m.SetSharedFlag((Modifier.SharedFlagIndex)11);
        if (_undeadable) m.SetSharedFlag((Modifier.SharedFlagIndex)3);
        m.AddCustomKey(_modifierKey);
        BattleUtil.AddCustomKeyFromBlackboard(ref m, blackboard, null);
        bool result = receiver.ApplyModifier(ref m, false);
        if (_assignRealDamageToBB) blackboard.Assign("value", TSMath.Abs(m.realDelta));
        if (_assignFinalDamageToBB) blackboard.Assign("value", TSMath.Abs(m.finalDelta));
        return result;
    }
        [Rva(0x1160390)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x11603f0)] public FixedValueDamage() { throw new NoImpl(0x11603f0); }
    }
}
