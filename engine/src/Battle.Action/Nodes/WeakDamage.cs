using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class WeakDamage : ActionNode
    {
        public ActionTargetType _sourceType;

        public override SourceType allowedSource
        {
            [Rva(0x117e8b0)] get { return SourceType.ALL; }
        }
        [Rva(0x117e480)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117e480); }
        [Rva(0x117e5c0)] public static bool TryGetWeakDamage(ref Context.Snapshot snapshot, out FP physicalDamage, out FP magicalDamage, ActionTargetType actionTargetType) { throw new NoImpl(0x117e5c0); }
        [Rva(0x117e840)] public WeakDamage() { throw new NoImpl(0x117e840); }
    }
}
