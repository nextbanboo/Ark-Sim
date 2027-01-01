using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignOverflowDamageToBlackboard : ActionNode
    {
        public ActionTargetType _target;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e61d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10e5ed0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { { var modifier = snapshot.modifier; var target = GetActionTarget(ref snapshot, _target); if (target == null || modifier.isCancelled) return false; blackboard.Assign(_blackboardKey, TSMath.Max((FP)0, modifier.value - target.hp)); return true; } }
        [Rva(0x10e6170)] public AssignOverflowDamageToBlackboard() { throw new NoImpl(0x10e6170); }
    }
}
