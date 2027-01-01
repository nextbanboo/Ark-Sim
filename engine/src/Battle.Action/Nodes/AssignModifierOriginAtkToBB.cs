using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignModifierOriginAtkToBB : ActionNode
    {
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f1e00)] get { return SourceType.ALL; }
        }
        [Rva(0x10f1cb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f1cb0); }
        [Rva(0x10f1da0)] public AssignModifierOriginAtkToBB() { throw new NoImpl(0x10f1da0); }
    }
}
