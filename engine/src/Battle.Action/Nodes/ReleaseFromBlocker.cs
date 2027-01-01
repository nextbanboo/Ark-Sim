using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ReleaseFromBlocker : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x12780c0)] get { return SourceType.ALL; }
        }
        [Rva(0x1277f00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1277f00); }
        [Rva(0x1278060)] public ReleaseFromBlocker() { throw new NoImpl(0x1278060); }
    }
}
