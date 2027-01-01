using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EpDamageScale : ActionNode
    {
        public bool _filterElementType;
        public ElementType _elementType;
        public bool _filterApplyWay;
        public SourceApplyWay _applyWayFilter;
        public bool _isOneMinus;
        public bool _isStackable;
        public bool _isValidStackCnt;
        public string _customKey;

        public override SourceType allowedSource
        {
            [Rva(0x1176cb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1176730)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var m = snapshot.modifier;
        if (m.isCancelled || (_filterElementType && m.elementType != _elementType)) return false;
        if (_filterApplyWay && (_applyWayFilter & m.applyWay) != m.applyWay) return false;
        if (_isStackable && snapshot.buff == null)
        {
            DLog.LogError("|EpDamageScale| is stackable, but buff is missing");
            return false;
        }
        var before = snapshot.modifier.value;
        string key = string.IsNullOrEmpty(_customKey) ? (_isOneMinus ? "ep_damage_resistance" : "ep_damage_scale") : _customKey;
        var factor = blackboard.GetFpOrDefault(key, (FP)1f, true);
        int stacks = _isStackable && !_isOneMinus ? (_isValidStackCnt ? snapshot.buff.validStackCnt : snapshot.buff.stackCnt) : 1;
        if (_isOneMinus) factor = TSMath.Max((FP)0, (FP)1 - factor);
        else if (_isStackable) factor = TSMath.Max((FP)0, factor) * (FP)stacks + (FP)1;
        snapshot.modifier.value = before * factor;
        return true;
    }
        [Rva(0x1176c20)] public EpDamageScale() { throw new NoImpl(0x1176c20); }
    }
}
