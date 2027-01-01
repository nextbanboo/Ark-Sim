using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCharSkillUsedUp : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1220eb0)] get { return SourceType.ALL; }
        }
        [Rva(0x1220cb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1220cb0); }
        [Rva(0x1220e50)] public CheckCharSkillUsedUp() { throw new NoImpl(0x1220e50); }
    }
}
