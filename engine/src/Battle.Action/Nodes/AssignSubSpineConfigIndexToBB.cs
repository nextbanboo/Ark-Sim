using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignSubSpineConfigIndexToBB : ActionNode
    {
        public ActionTargetType _target;
        public string _indexKey;

        public override SourceType allowedSource
        {
            [Rva(0x126c0c0)] get { return SourceType.ALL; }
        }
        [Rva(0x126be00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x126be00); }
        [Rva(0x126c030)] public AssignSubSpineConfigIndexToBB() { throw new NoImpl(0x126c030); }
    }
}
