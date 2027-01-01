using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckUnitSideOfMap : ActionNode
    {
        public ActionTargetType _source;
        public bool _checkLeft;

        public override SourceType allowedSource
        {
            [Rva(0x12832b0)] get { return SourceType.ALL; }
        }
        [Rva(0x12830a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12830a0); }
        [Rva(0x1283240)] public CheckUnitSideOfMap() { throw new NoImpl(0x1283240); }
    }
}
