using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HasTeammate : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1192600)] get { return SourceType.ALL; }
        }
        [Rva(0x1192430)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1192430); }
        [Rva(0x1192590)] public HasTeammate() { throw new NoImpl(0x1192590); }
    }
}
