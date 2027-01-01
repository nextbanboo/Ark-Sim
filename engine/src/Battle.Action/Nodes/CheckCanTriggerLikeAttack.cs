using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCanTriggerLikeAttack : ActionNode, IActionNodeSource
    {
        public ActionTargetType _targetType;
        public string _intervalCacheKey;
        public string _attackTimeBlackboardKey;
        public ActionNode[] _attackTriggerNodes;

        public override SourceType allowedSource
        {
            [Rva(0x125a030)] get { return SourceType.ALL; }
        }
        [Rva(0x1259bf0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1259bf0); }
        [Rva(0x1259ed0)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x1259ed0); }
        [Rva(0x1259f70)] public CheckCanTriggerLikeAttack() { throw new NoImpl(0x1259f70); }
    }
}
