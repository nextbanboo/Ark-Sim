using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckRootTileAdvBuildableMask : ActionNode
    {
        public ActionTargetType _ownerType;
        public AdvancedBuildableMask _buildableMask;

        public override SourceType allowedSource
        {
            [Rva(0x1224100)] get { return SourceType.ALL; }
        }
        [Rva(0x1223f00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1223f00); }
        [Rva(0x1224090)] public CheckRootTileAdvBuildableMask() { throw new NoImpl(0x1224090); }
    }
}
