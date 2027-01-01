using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfConditions : ActionNode, IActionNodeSource
    {
        public ActionNode[] _conditionsNode;
        public ActionNode[] _succeedNodes;
        public ActionNode[] _failNodes;
        public bool _isAnd;

        public override SourceType allowedSource
        {
            [Rva(0x1218fa0)] get { return SourceType.ALL; }
        }
        [Rva(0x1218ce0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(_conditionsNode==null||_conditionsNode.Length==0)return false;bool b=false;for(int i=0;i<_conditionsNode.Length;i++){b=_conditionsNode[i].Execute(blackboard,sourceType,ref snapshot);if(b!=_isAnd)break;}return ActionUtil.RunActions(b?_succeedNodes:_failNodes,sourceType,blackboard,ref snapshot); }
        [Rva(0x1218e70)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x1218e70); }
        [Rva(0x1218f10)] public IfConditions() { throw new NoImpl(0x1218f10); }
    }
}
