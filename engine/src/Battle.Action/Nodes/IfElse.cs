using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfElse : ActionNode, IActionNodeSource
    {
        public ActionNode _conditionNode;
        public ActionNode[] _succeedNodes;
        public ActionNode[] _failNodes;

        public override SourceType allowedSource
        {
            [Rva(0x1219400)] get { return SourceType.ALL; }
        }
        [Rva(0x1219220)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(_conditionNode==null)return false;return ActionUtil.RunActions(_conditionNode.Execute(blackboard,sourceType,ref snapshot)?_succeedNodes:_failNodes,sourceType,blackboard,ref snapshot); }
        [Rva(0x1219300)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x1219300); }
        [Rva(0x12193a0)] public IfElse() { throw new NoImpl(0x12193a0); }
    }
}
