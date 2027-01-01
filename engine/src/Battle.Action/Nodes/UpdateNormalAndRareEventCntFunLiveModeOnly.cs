using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateNormalAndRareEventCntFunLiveModeOnly : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11967f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1196650)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1196650); }
        [Rva(0x1196790)] public UpdateNormalAndRareEventCntFunLiveModeOnly() { throw new NoImpl(0x1196790); }
    }
}
