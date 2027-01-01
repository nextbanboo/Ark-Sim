using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BlockDamage : ActionNode, IEffectSource
    {
        public bool _filterDamageType;
        public DamageTypeMask _damageMask;
        public bool _useDynamicVar;
        public bool _allowNegativeDynamicVar;
        public bool _useFixedValue;
        public bool _showDamageNumber;
        public string _specifyBlockEffect;
        public bool _useSource;
        public ActionTargetType _sourceType;
        public bool _filterApplyWay;
        public SourceApplyWay _applyWayFilter;
        public bool _showShieldUI;

        public override SourceType allowedSource
        {
            [Rva(0x116e760)] get { return SourceType.ALL; }
        }
        public bool showShieldUI
        {
            [Rva(0x116e820)] get { return _showShieldUI; }
        }
        public DamageTypeMask damageMask
        {
            [Rva(0x116e7c0)] get { return _damageMask; }
        }
        [Rva(0x116dba0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var m = snapshot.modifier;
        if (m.isCancelled || !m.isDamage) return false;
        if (_filterDamageType && !Misc.IndexBelongToBinaryMask((int)m.damageType, (int)_damageMask)) return false;
        if (_filterApplyWay && (_applyWayFilter & m.applyWay) != m.applyWay) return false;
        var reason = _showDamageNumber ? Modifier.CancelReason.BLOCKED_WITH_DAMAGE_NUMBER : Modifier.CancelReason.BLOCKED;
        if (m.CheckIgnoreCancel(reason)) return false;
        var amount = TSMath.Max((FP)0, m.value);
        if (_useDynamicVar || _useFixedValue)
        {
            var limit = blackboard.GetFpOrDefault(_useDynamicVar ? "dynamic" : "value", (FP)0, true);
            amount = TSMath.Min(amount, limit);
            _AssignDynamicVar(blackboard, m, limit, amount);
        }
        var rest = m.value - amount;
        m.extraData += amount;
        if (MathUtil.LE(rest, (FP)0))
        {
            var target = m.target;
            var source = _useSource ? GetActionTarget(ref snapshot, _sourceType) : null;
            var effect = blackboard.GetStringOrDefault("effect", _specifyBlockEffect, false);
            if (m.Cancel(reason) && target != null) target.OnBlockDamage(ref m);
            if (string.IsNullOrEmpty(effect))
            {
                effect = _showDamageNumber ? "common_buff_parry_02" : "common_buff_parry_01";
                source = null;
            }
            BattleController.instance.CreateEffect(effect, target, source, 1f);
            BattleController.PlayAudioAtPos("ON_DAMAGE_BLOCK", null, target != null ? target.worldPosition : Vector3.zero, null);
            rest = (FP)0;
        }
        m.value = rest;
        snapshot.modifier = m;
        return true;
    }
        [Rva(0x116e4f0)] public void _AssignDynamicVar(Blackboard blackboard, Modifier modifier, FP dynamicVar, FP damage) { blackboard.Assign("dynamic",_allowNegativeDynamicVar?dynamicVar-modifier.value:dynamicVar-damage); }
        [Rva(0x116e450)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x116e450); }
        [Rva(0x116e6f0)] public BlockDamage() { throw new NoImpl(0x116e6f0); }
    }
}
