using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleCheckOnIrrigatedTile : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _envSystemKey;

        public override SourceType allowedSource
        {
            [Rva(0x118a3c0)] get { return SourceType.ALL; }
        }
        [Rva(0x118a0e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118a0e0); }
        [Rva(0x118a330)] public HalfIdleCheckOnIrrigatedTile() { throw new NoImpl(0x118a330); }
    }
}
