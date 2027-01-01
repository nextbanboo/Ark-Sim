using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyFootballKickValue : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x1193ab0)] get { return SourceType.ALL; }
        }
        [Rva(0x1193890)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1193890); }
        [Rva(0x1193a40)] public ModifyFootballKickValue() { throw new NoImpl(0x1193a40); }
    }
}
