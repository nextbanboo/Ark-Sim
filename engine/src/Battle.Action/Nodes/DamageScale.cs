using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DamageScale : ActionNode
    {
        public bool _filterDamageType;
        public DamageTypeMask _damageMask;
        public bool _filterApplyWay;
        public SourceApplyWay _applyWayFilter;
        public bool _filterModifierKey;
        public string _modifierKey;
        public bool _isOneMinus;
        public bool _isStackable;
        public bool _isValidStackCnt;
        public string _cachedDeltaValueToBBKey;
        public string _customKey;

        public override SourceType allowedSource
        {
            [Rva(0x1173d10)] get { return SourceType.ALL; }
        }
        [Rva(0x11735c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var m = snapshot.modifier;
        if (m.isCancelled && m.isDamage) return false;
        if (_filterDamageType && !Misc.IndexBelongToBinaryMask((int)m.damageType, (int)_damageMask)) return false;
        if (_filterApplyWay && (_applyWayFilter & m.applyWay) != m.applyWay) return false;
        if (_filterModifierKey && !string.IsNullOrEmpty(_modifierKey) && !m.customKeys.Contains(_modifierKey)) return false;
        if (_isStackable && snapshot.buff == null)
        {
            DLog.LogError("|DamageScale| is stackable, but buff is missing");
            return false;
        }
        var before = snapshot.modifier.value;
        string key = string.IsNullOrEmpty(_customKey) ? (_isOneMinus ? "damage_resistance" : "damage_scale") : _customKey;
        var factor = blackboard.GetFpOrDefault(key, (FP)1f, true);
        int stacks = _isStackable ? (_isValidStackCnt ? snapshot.buff.validStackCnt : snapshot.buff.stackCnt) : 1;
        if (_isOneMinus) factor = TSMath.Max((FP)0, (FP)1 - factor * (FP)stacks);
        else if (_isStackable) factor = TSMath.Max((FP)0, factor) * (FP)stacks + (FP)1;
        snapshot.modifier.value = before * factor;
        if (!string.IsNullOrEmpty(_cachedDeltaValueToBBKey))
        {
            var cached = blackboard.GetFpOrDefault(_cachedDeltaValueToBBKey, (FP)0, false);
            blackboard.Assign(_cachedDeltaValueToBBKey, snapshot.modifier.value - before + cached);
        }
        return true;
    }
        [Rva(0x1173c40)] public DamageScale() { throw new NoImpl(0x1173c40); }
    }
}
