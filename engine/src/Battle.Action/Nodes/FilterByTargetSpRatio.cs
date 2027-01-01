using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByTargetSpRatio : ActionNode
    {
        public ActionTargetType _targetType;
        public CompareType _condType;
        public float _spRatio;

        public override SourceType allowedSource
        {
            [Rva(0x11fdfb0)] get { return SourceType.ALL; }
        }
        [Rva(0x11fdda0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var t=GetActionTarget(ref snapshot,_targetType);return t!=null && MathUtil.GetCompareFuncFP(_condType)(t.spRatio,(FP)_spRatio); }
        [Rva(0x11fdf50)] public FilterByTargetSpRatio() { throw new NoImpl(0x11fdf50); }
    }
}
