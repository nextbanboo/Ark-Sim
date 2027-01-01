using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceHideSkillRangeToShow : ActionNode
    {
        public ActionTargetType _target;
        public bool _hide;

        public override SourceType allowedSource
        {
            [Rva(0x1287a60)] get { return SourceType.ALL; }
        }
        [Rva(0x1287800)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1287800); }
        [Rva(0x12879f0)] public ForceHideSkillRangeToShow() { throw new NoImpl(0x12879f0); }
    }
}
