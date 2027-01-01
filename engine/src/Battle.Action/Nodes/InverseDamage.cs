using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class InverseDamage : ActionNode, IDamageOrHealSourceNode
    {
        public DamageType _damageType;
        public string _damageTypeKey;
        public SideType _sideMask;
        public Modifier.SourceAttackType _attackType;
        public bool _hasSource;
        public bool _skipSourceEvent;
        public ActionTargetType _sourceType;
        public bool _skipModifierEvent;
        public bool _fixValue;
        public string _damageValueKey;
        public bool _filterModifierCancelled;

        public override SourceType allowedSource
        {
            [Rva(0x11616b0)] get { return SourceType.ALL; }
        }
        public ActionPurposeMask purposeMask
        {
            [Rva(0x1161770)] get { throw new NoImpl(0x1161770); }
        }
        public bool fixValue
        {
            [Rva(0x1161710)] get { return _fixValue; }
        }
        [Rva(0x1161010)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        ref var original = ref snapshot.modifier;
        if (!original.isDamage || original.source == null || original.target == null || (_filterModifierCancelled && original.isCancelled)) return false;
        var source = GetActionTarget(ref snapshot, _sourceType);
        var target = original.source;
        if (source == null || target == null || (source.side & BattleUtil.ConvertSideType(target.side, _sideMask)) != source.side) return false;
        var scale = blackboard.GetFpOrDefault("atk_scale", (FP)1f, true);
        var type = string.IsNullOrEmpty(_damageTypeKey) ? _damageType : (DamageType)blackboard.GetIntOrDefault(_damageTypeKey, (int)_damageType, true);
        Modifier m;
        if (!_fixValue && _hasSource && !_skipSourceEvent)
            m = BattleUtil.CalculateDamageBySource(source, target, type, original.applyWay, scale, _attackType);
        else
        {
            var atk = _fixValue ? blackboard.GetFpOrDefault(_damageValueKey, (FP)0, true) : _hasSource ? source.atk : original.value;
            m = _hasSource
                ? BattleUtil.CalculateDamageByAtkWithSourceNoOnCalDmg(atk, source, target, type, original.applyWay, scale, _attackType)
                : BattleUtil.CalculateDamageByAtkNoSource(atk, target, type, original.applyWay, scale, _attackType);
        }
        if (_skipModifierEvent) m.SetSharedFlag((Modifier.SharedFlagIndex)7);
        return target.ApplyModifier(ref m, false);
    }
        [Rva(0x1161580)] public void PreprocessForProjectile(Entity source) { }
        [Rva(0x11615e0)] public InverseDamage() { throw new NoImpl(0x11615e0); }
    }
}
