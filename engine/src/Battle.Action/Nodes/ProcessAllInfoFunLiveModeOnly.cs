using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ProcessAllInfoFunLiveModeOnly : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x1193d70)] get { return SourceType.ALL; }
        }
        [Rva(0x1193b10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1193b10); }
        [Rva(0x1193d00)] public ProcessAllInfoFunLiveModeOnly() { throw new NoImpl(0x1193d00); }
    }
}
