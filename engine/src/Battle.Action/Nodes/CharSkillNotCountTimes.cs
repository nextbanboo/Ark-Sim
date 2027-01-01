using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CharSkillNotCountTimes : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11dd730)] get { return SourceType.ALL; }
        }
        [Rva(0x11dd370)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11dd370); }
        [Rva(0x11dd6c0)] public CharSkillNotCountTimes() { throw new NoImpl(0x11dd6c0); }
    }
}
