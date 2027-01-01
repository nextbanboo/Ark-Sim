using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTileOptions : ActionNode
    {
        public bool _ignoreAdvancedBuildableMask;
        public AdvancedBuildableMask _advancedBuildableMask;

        public override SourceType allowedSource
        {
            [Rva(0x11f9b50)] get { return SourceType.ALL; }
        }
        [Rva(0x11f99d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f99d0); }
        [Rva(0x11f9ae0)] public CheckTileOptions() { throw new NoImpl(0x11f9ae0); }
    }
}
