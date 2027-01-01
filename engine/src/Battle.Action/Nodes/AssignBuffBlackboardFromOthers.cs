using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBuffBlackboardFromOthers : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public string _valueKey;
        public string _buffKey;
        public bool _filterBuffSource;
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x10de7f0)] get { return SourceType.ALL; }
        }
        public string calculationStr
        {
            [Rva(0x10de850)] get { throw new NoImpl(0x10de850); }
        }
        [Rva(0x10de500)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType);if(x==null||string.IsNullOrEmpty(_buffKey)||string.IsNullOrEmpty(_blackboardKey)||string.IsNullOrEmpty(_valueKey))return false;Buff b;if(_filterBuffSource){var s=GetActionTarget(ref snapshot,_sourceType);if(s==null)return false;b=x.buffContainer.GetFirstBuffByKeyAndSource(_buffKey,s);}else b=x.buffContainer.GetFirstBuffByKey(_buffKey);if(b==null)return false;if(snapshot.buff!=null){if(b.blackboard.TryGetInternalData(_valueKey,out var v)){if(v.isNumericValue)snapshot.buff.blackboard.Assign(_blackboardKey,v.value);else snapshot.buff.blackboard.Assign(_blackboardKey,v.valueStr);}else snapshot.buff.blackboard.Assign(_blackboardKey,0f);}return true; }
        [Rva(0x10de790)] public AssignBuffBlackboardFromOthers() { throw new NoImpl(0x10de790); }
    }
}
