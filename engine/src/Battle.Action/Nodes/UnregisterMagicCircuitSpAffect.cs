using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UnregisterMagicCircuitSpAffect : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11ae6b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ae480)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ae480); }
        [Rva(0x11ae640)] public UnregisterMagicCircuitSpAffect() { throw new NoImpl(0x11ae640); }
    }
}
