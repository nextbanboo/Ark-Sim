using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckIsBuildSlotCharacter : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1214230)] get { return SourceType.ALL; }
        }
        [Rva(0x1213fd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1213fd0); }
        [Rva(0x12141c0)] public CheckIsBuildSlotCharacter() { throw new NoImpl(0x12141c0); }
    }
}
