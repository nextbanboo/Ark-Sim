using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageViaAttr : ActionNode, IDamageOrHealSourceNode
    {
        public ActionTargetType _targetType;
        public ActionTargetType _sourceType;
        public AttributeType _attributeType;
        public bool _getAttrFromTarget;
        public DamageType _damageType;
        public SourceApplyWay _applyWay;
        public bool _ignoreForSp;
        public bool _isUndeadable;
        public Modifier.SourceAttackType _attackType;
        public string _blackboardKey;
        public bool _multiplierByKey;
        public string _multiplierKey;
        public bool _skipModifierEvent;

        public override SourceType allowedSource
        {
            [Rva(0x115cee0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x115cfa0)] get { throw new NoImpl(0x115cfa0); }
        }
        public bool multiplierByKey
        {
            [Rva(0x115cf40)] get { return _multiplierByKey; }
        }
        [Rva(0x115ca00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
            var target = GetActionTarget(ref snapshot, _targetType);
            var source = GetActionTarget(ref snapshot, _sourceType);
            if (target == null) return false;
            var attrOwner = target;
            if (_getAttrFromTarget)
            {
                if (source == null) return false;
                attrOwner = source;
            }
            FP value = attrOwner.attributes.GetValue(_attributeType);
            if (_multiplierByKey) value *= blackboard.GetFpOrDefault(_multiplierKey, (FP)1, false);
            FP scale = blackboard.GetFpOrDefault(_blackboardKey, FP.Zero, true);
            var modifier = source != null
                ? BattleUtil.CalculateDamageByAtkWithSourceNoOnCalDmg(value, source, target, _damageType, _applyWay, scale, _attackType)
                : BattleUtil.CalculateDamageByAtkNoSource(value, target, _damageType, _applyWay, scale, _attackType);
            modifier.ignoreForSp = _ignoreForSp;
            if (_isUndeadable) modifier.SetSharedFlag(8);
            if (_skipModifierEvent) modifier.SetSharedFlag(0x80);
            return target.ApplyModifier(ref modifier, false);
        }
        [Rva(0x115cdc0)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x115ce20)] public DamageViaAttr() { throw new NoImpl(0x115ce20); }
    }
}
