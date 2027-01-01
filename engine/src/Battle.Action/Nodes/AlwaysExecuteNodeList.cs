using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AlwaysExecuteNodeList : ActionNode, IActionNodeSource
    {
        public List<ActionNode>[] _nodes;
        public bool _failWhenOneFail;

        public override SourceType allowedSource
        {
            [Rva(0x1207660)] get { return SourceType.ALL; }
        }
        [Rva(0x1207410)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { bool ok=true;foreach(var n in _nodes)if(n!=null)ok &=ActionUtil.RunActions(n,sourceType,blackboard,ref snapshot);return !_failWhenOneFail||ok; }
        [Rva(0x1207540)] public void GatherActionNodes(List<ActionNode> results) { throw new NoImpl(0x1207540); }
        [Rva(0x1207600)] public AlwaysExecuteNodeList() { throw new NoImpl(0x1207600); }
    }
}
