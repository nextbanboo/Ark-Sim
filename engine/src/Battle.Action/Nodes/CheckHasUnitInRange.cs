using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckHasUnitInRange : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _checkRangeId;
        public string _rangeIdKey;
        public string _rangeId;
        public bool _checkRadius;
        public string _radiusKey;
        public FP _radius;
        public bool _checkSideType;
        public SideType _targetSide;
        public bool _checkContainsBuff;
        public string _buffKey;
        public bool _excludeTarget;

        public override SourceType allowedSource
        {
            [Rva(0x1212e80)] get { return SourceType.ALL; }
        }
        [Rva(0x12129b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12129b0); }
        [Rva(0x1212d80)] public CheckHasUnitInRange() { throw new NoImpl(0x1212d80); }
    }
}
