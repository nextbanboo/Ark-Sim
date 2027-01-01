using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act43SideFaceToLOrRViaShootingArea : ActionNode
    {
        public ActionTargetType _ownerType;

        public override SourceType allowedSource
        {
            [Rva(0x10b27d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b2440)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b2440); }
        [Rva(0x10b2760)] public Act43SideFaceToLOrRViaShootingArea() { throw new NoImpl(0x10b2760); }
    }
}
