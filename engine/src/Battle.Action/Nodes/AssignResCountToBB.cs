using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignResCountToBB : ActionNode
    {
        public ActionTargetType _target;
        public string _resourceTypeKey;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11c5db0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c5b40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c5b40); }
        [Rva(0x11c5d50)] public AssignResCountToBB() { throw new NoImpl(0x11c5d50); }
    }
}
