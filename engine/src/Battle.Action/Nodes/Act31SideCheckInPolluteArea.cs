using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act31SideCheckInPolluteArea : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x10ac9b0)] get { return SourceType.ALL; }
        }
        [Rva(0x10ac750)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ac750); }
        [Rva(0x10ac940)] public Act31SideCheckInPolluteArea() { throw new NoImpl(0x10ac940); }
    }
}
