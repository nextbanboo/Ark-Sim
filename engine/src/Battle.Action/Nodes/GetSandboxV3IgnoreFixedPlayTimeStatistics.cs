using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class GetSandboxV3IgnoreFixedPlayTimeStatistics : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11e0110)] get { return SourceType.ALL; }
        }
        [Rva(0x11dffd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dffd0); }
        [Rva(0x11e00b0)] public GetSandboxV3IgnoreFixedPlayTimeStatistics() { throw new NoImpl(0x11e00b0); }
    }
}
