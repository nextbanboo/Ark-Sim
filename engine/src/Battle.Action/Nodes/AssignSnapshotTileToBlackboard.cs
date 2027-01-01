using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignSnapshotTileToBlackboard : ActionNode
    {
        public string _rowKey;
        public string _colKey;

        public override SourceType allowedSource
        {
            [Rva(0x1256ef0)] get { return SourceType.ALL; }
        }
        [Rva(0x1256d10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1256d10); }
        [Rva(0x1256e40)] public AssignSnapshotTileToBlackboard() { throw new NoImpl(0x1256e40); }
    }
}
