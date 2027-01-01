using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyShowStatusMessage : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x11aaf70)] get { return SourceType.ALL; }
        }
        [Rva(0x11aad10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11aad10); }
        [Rva(0x11aaf00)] public LegionModeOnlyShowStatusMessage() { throw new NoImpl(0x11aaf00); }
    }
}
