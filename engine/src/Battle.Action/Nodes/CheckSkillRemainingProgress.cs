using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckSkillRemainingProgress : ActionNode
    {
        public ActionTargetType _ownerType;
        public CompareType _condType;
        public float _compareValue;

        public override SourceType allowedSource
        {
            [Rva(0x12249a0)] get { return SourceType.ALL; }
        }
        [Rva(0x12246f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12246f0); }
        [Rva(0x1224930)] public CheckSkillRemainingProgress() { throw new NoImpl(0x1224930); }
    }
}
