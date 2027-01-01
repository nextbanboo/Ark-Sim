using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckTargetSkillDurationType : ActionNode
    {
        public ActionTargetType _targetType;
        public SkillDurationType[] _checkTypes;

        public override SourceType allowedSource
        {
            [Rva(0x11de580)] get { return SourceType.ALL; }
        }
        [Rva(0x11de320)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11de320); }
        [Rva(0x11de510)] public CheckTargetSkillDurationType() { throw new NoImpl(0x11de510); }
    }
}
