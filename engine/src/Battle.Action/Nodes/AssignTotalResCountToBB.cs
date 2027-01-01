using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignTotalResCountToBB : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x11c7170)] get { return SourceType.ALL; }
        }
        [Rva(0x11c6f00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c6f00); }
        [Rva(0x11c70e0)] public AssignTotalResCountToBB() { throw new NoImpl(0x11c70e0); }
    }
}
