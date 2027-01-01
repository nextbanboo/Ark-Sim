using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBuffCountIntoBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _buffKey;
        public string _stackCountKey;
        public int _stackCountPeeling;
        public bool _getStackCountFromFirstBuff;
        public bool _showOverrideWarning;
        public bool _checkBuffSource;
        public ActionTargetType _sourceType;
        public bool _useValidStackCount;

        public bool checkBuffSource
        {
            [Rva(0x10df870)] get { return _checkBuffSource; }
        }
        public override SourceType allowedSource
        {
            [Rva(0x10df810)] get { return SourceType.ALL; }
        }
        [Rva(0x10df5b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);if(x==null||string.IsNullOrEmpty(_buffKey))return false;var s=GetActionTarget(ref snapshot,_sourceType);if(_checkBuffSource&&s==null)return false;if(_showOverrideWarning)blackboard.ContainsKey(_stackCountKey);int n;if(!_getStackCountFromFirstBuff)n=_checkBuffSource?x.GetBuffCountByKeyFromAllBuffsWithCertainSource(_buffKey,s):x.GetBuffCountByKeyFromAllBuffs(_buffKey);else if(_useValidStackCount)n=_checkBuffSource?x.GetBuffValidStackCountFromCertainSource(_buffKey,s):x.GetBuffValidStackCount(_buffKey);else n=_checkBuffSource?x.GetBuffStackCountFromCertainSource(_buffKey,s):x.GetBuffStackCount(_buffKey);blackboard.Assign(_stackCountKey,_stackCountPeeling+n);return true; }
        [Rva(0x10df7a0)] public AssignBuffCountIntoBlackboard() { throw new NoImpl(0x10df7a0); }
    }
}
