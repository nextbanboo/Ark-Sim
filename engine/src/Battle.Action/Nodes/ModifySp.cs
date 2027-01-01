using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifySp : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _modifyByRatio;
        public float _modifyRatio;
        public bool _modifyByRatioBasedOnCurSP;
        public bool _modifyBySpCost;
        public bool _dontCheckSpType;
        public SpType _spMask;
        public bool _forceFlag;
        public bool _dontShowSpUI;
        public int _modifyValue;
        public string _spString;
        public bool _isMinis;
        public string _customModifierKey;

        public override SourceType allowedSource
        {
            [Rva(0x1118840)] get { return SourceType.ALL; }
        }
        public bool checkSpType
        {
            [Rva(0x11188a0)] get { return _dontCheckSpType == false; }
        }
        [Rva(0x1118340)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var source = snapshot.source;
        var target = GetActionTarget(ref snapshot, _targetType);
        if (target == null || (!_dontCheckSpType && (_spMask & target.spController.spType) == 0)) return false;
        int value;
        if (_modifyByRatio) value = MathUtil.RoundToInt((FP)target.maxSp * blackboard.GetFpOrDefault(_spString, FP.FromFloat(_modifyRatio), false));
        else if (_modifyByRatioBasedOnCurSP) value = MathUtil.RoundToInt(target.sp * blackboard.GetFpOrDefault(_spString, (FP)0, false));
        else value = _modifyBySpCost ? target.spController.spCost : blackboard.GetIntOrDefault(_spString, _modifyValue, false);
        var modifier = Modifier.NewSp((FP)(_isMinis ? -value : value), source, target);
        if (_dontShowSpUI) modifier.SetSharedFlag(4);
        if (!string.IsNullOrEmpty(_customModifierKey)) modifier.AddCustomKey(_customModifierKey);
        BattleUtil.AddCustomKeyFromBlackboard(ref modifier, blackboard, null);
        return target.ApplyModifier(ref modifier, blackboard.GetBoolOrDefault("force_flag", _forceFlag, false));
    }
        [Rva(0x1118780)] public ModifySp() { throw new NoImpl(0x1118780); }
    }
}
