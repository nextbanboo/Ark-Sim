using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAttributeDataRangeOverride : ActionNode
    {
        public ActionTargetType _targetType;
        public AttributeType _attributeType;
        public bool _doClear;
        public string _minValueKey;
        public string _maxValueKey;
        public bool _refresh;

        public override SourceType allowedSource
        {
            [Rva(0x1161f90)] get { return SourceType.ALL; }
        }
        [Rva(0x1161cf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_targetType);if(t==null)return false;if(_doClear){t.attributes.ClearDataRangeOverride(_attributeType,_refresh);return true;}FP? min=null,max=null;if(!string.IsNullOrEmpty(_minValueKey) && blackboard.TryGetFP(_minValueKey,out var a))min=a;if(!string.IsNullOrEmpty(_maxValueKey) && blackboard.TryGetFP(_maxValueKey,out var b))max=b;t.attributes.OverrideDataRange(_attributeType,min,max,_refresh);return true; }
        [Rva(0x1161f20)] public ModifyAttributeDataRangeOverride() { throw new NoImpl(0x1161f20); }
    }
}
