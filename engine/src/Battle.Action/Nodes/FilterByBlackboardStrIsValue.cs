using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByBlackboardStrIsValue : ActionNode
    {
        public ActionTargetType _targetType;
        public string _valueKey;
        public string _valueKeyToCompare;
        public bool _checkIsEqual;
        public bool _useOrdinalIgnoreCase;

        public override SourceType allowedSource
        {
            [Rva(0x11fc5d0)] get { return SourceType.ALL; }
        }
        [Rva(0x11fc3c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var x=GetActionTarget(ref snapshot,_targetType); if(x==null||string.IsNullOrEmpty(_valueKey)||string.IsNullOrEmpty(_valueKeyToCompare))return false;var a=blackboard.GetStringOrDefault(_valueKey,string.Empty,false);var b=blackboard.GetStringOrDefault(_valueKeyToCompare,string.Empty,false);return string.Equals(a,b,_useOrdinalIgnoreCase?StringComparison.OrdinalIgnoreCase:StringComparison.CurrentCulture)==_checkIsEqual; }
        [Rva(0x11fc560)] public FilterByBlackboardStrIsValue() { throw new NoImpl(0x11fc560); }
    }
}
