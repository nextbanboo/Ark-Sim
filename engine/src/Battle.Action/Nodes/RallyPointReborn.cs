using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RallyPointReborn : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1263b60)] get { return SourceType.ALL; }
        }
        [Rva(0x12639a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12639a0); }
        [Rva(0x1263b00)] public RallyPointReborn() { throw new NoImpl(0x1263b00); }
    }
}
