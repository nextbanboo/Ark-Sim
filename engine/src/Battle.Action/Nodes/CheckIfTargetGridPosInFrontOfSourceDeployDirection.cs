using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckIfTargetGridPosInFrontOfSourceDeployDirection : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _includeSameLine;

        public override SourceType allowedSource
        {
            [Rva(0x1213f70)] get { return SourceType.ALL; }
        }
        [Rva(0x1213d20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1213d20); }
        [Rva(0x1213f00)] public CheckIfTargetGridPosInFrontOfSourceDeployDirection() { throw new NoImpl(0x1213f00); }
    }
}
