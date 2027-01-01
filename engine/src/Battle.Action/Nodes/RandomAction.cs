using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RandomAction : ActionNode, IActionNodeSource
    {
        public string _probKey;
        public ActionNode[] _actions;
        public ActionNode[] _otherwiseActions;

        public override SourceType allowedSource
        {
            [Rva(0x11c22a0)] get { return SourceType.ALL; }
        }
        [Rva(0x11c2030)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c2030); }
        [Rva(0x11c2180)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x11c2180); }
        [Rva(0x11c2210)] public RandomAction() { throw new NoImpl(0x11c2210); }
    }
}
