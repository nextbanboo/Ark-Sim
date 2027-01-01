using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ResetDataFunLiveModeOnly : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x1193f70)] get { return SourceType.ALL; }
        }
        [Rva(0x1193dd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1193dd0); }
        [Rva(0x1193f10)] public ResetDataFunLiveModeOnly() { throw new NoImpl(0x1193f10); }
    }
}
