using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTileByAdvancedBuildableMask : ActionNode
    {
        public ActionTargetType _targetType;
        public AdvancedBuildableMask[] _advancedBuildableMask;

        public override SourceType allowedSource
        {
            [Rva(0x1226f70)] get { return SourceType.ALL; }
        }
        [Rva(0x1226d50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1226d50); }
        [Rva(0x1226f00)] public CheckTileByAdvancedBuildableMask() { throw new NoImpl(0x1226f00); }
    }
}
