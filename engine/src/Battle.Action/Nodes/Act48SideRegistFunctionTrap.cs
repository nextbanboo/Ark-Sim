using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act48SideRegistFunctionTrap : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x1269480)] get { return SourceType.ALL; }
        }
        [Rva(0x1269250)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1269250); }
        [Rva(0x1269410)] public Act48SideRegistFunctionTrap() { throw new NoImpl(0x1269410); }
    }
}
