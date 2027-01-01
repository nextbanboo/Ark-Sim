using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddAbilityBlackboard : ActionNode
    {
        public string _blackboardKeys;
        public string _addBlackboardKey;
        public bool _fromOwnerBlackBoard;
        public bool _isMinus;
        public bool _isLimitValue;
        public string _limitValueKey;
        public float _limitValue;
        public string _abilityName;
        public ActionTargetType _abilityOwnerType;
        public bool _isUpdateSelector;
        public bool _overwrite;

        public override SourceType allowedSource
        {
            [Rva(0x121cd80)] get { return SourceType.ALL; }
        }
        [Rva(0x121c990)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_abilityOwnerType) as Unit;if(c==null||string.IsNullOrEmpty(_abilityName))return false;c.TryFindFirstAttachedAbility(_abilityName,out var a,false);if(string.IsNullOrEmpty(_blackboardKeys)||a==null||a.blackboard==null)return false;var bb=a.blackboard;float old=bb.GetFloatOrDefault(_blackboardKeys,0f,true);float v=bb.GetFloatOrDefault(_addBlackboardKey,1f,false);if(_fromOwnerBlackBoard)v=blackboard.GetFloatOrDefault(_addBlackboardKey,1f,false);if(!_overwrite){v=_isMinus?old-v:old+v;if(_isLimitValue){var lim=bb.GetFloatOrDefault(_limitValueKey,_limitValue,false);v=_isMinus?MathUtil.Max(v,lim):MathUtil.Min(v,lim);}}bb.Assign(_blackboardKeys,v);if(_isUpdateSelector)a.UpdateSelector();return true; }
        [Rva(0x121ccf0)] public AddAbilityBlackboard() { throw new NoImpl(0x121ccf0); }
    }
}
