using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignAxisRelativeDirectionToBB : ActionNode
    {
        public AxisType _axisType;
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10dd9c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10dd620)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10dd620); }
        [Rva(0x10dd930)] public AssignAxisRelativeDirectionToBB() { throw new NoImpl(0x10dd930); }

        public enum AxisType
        {
            HORIZONTAL = 0,
            VERTICAL = 1,
        }
    }
}
