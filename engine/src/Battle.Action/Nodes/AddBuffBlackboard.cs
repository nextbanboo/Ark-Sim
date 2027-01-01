using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AddBuffBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public string _buffKey;
        public float _addition;
        public string _additionKey;
        public bool _useCurBuffBBWhenDoAddition;
        public bool _useCurBuffBBWhenCheckMaxValue;
        public string _maxValueKey;
        public bool _isMinus;
        public bool _checkBuffSource;

        public override SourceType allowedSource
        {
            [Rva(0x10dbcc0)] get { return _checkBuffSource?SourceType.FROM_BUFF:SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10dbd30)] get { throw new NoImpl(0x10dbd30); }
        }
        [Rva(0x10db930)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_targetType);if(t==null||string.IsNullOrEmpty(_buffKey)||string.IsNullOrEmpty(_blackboardKey))return false;var b=_checkBuffSource && snapshot.buff!=null && snapshot.buff.source!=null?t.buffContainer.GetFirstBuffByKeyAndSource(_buffKey,snapshot.buff.source):t.buffContainer.GetFirstBuffByKey(_buffKey);if(b==null)return false;var bb=b.blackboard;float old=bb.ContainsKey(_blackboardKey)?bb.GetFloatOrDefault(_blackboardKey,0,false):0;float add=(_useCurBuffBBWhenDoAddition?blackboard:bb).GetFloatOrDefault(_additionKey,_addition,false);float value=_isMinus?old-add:old+add;if(!string.IsNullOrEmpty(_maxValueKey))value=MathUtil.Min(value,(_useCurBuffBBWhenCheckMaxValue?blackboard:bb).GetFloatOrDefault(_maxValueKey,0,false));bb.Assign(_blackboardKey,value);return true; }
        [Rva(0x10dbc60)] public AddBuffBlackboard() { throw new NoImpl(0x10dbc60); }
    }
}
