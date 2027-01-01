using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignBranchStartLocationToBlackboard : ActionNode
    {
        public string _branchId;
        public int _actionIndex;
        public bool _loadFromBlackboard;
        public string _branchIdKey;
        public string _actionIndexKey;
        public string _blackboardKey;
        public string _rowKey;
        public string _colKey;

        public override SourceType allowedSource
        {
            [Rva(0x1254810)] get { return SourceType.ALL; }
        }
        [Rva(0x12544b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12544b0); }
        [Rva(0x1254710)] public AssignBranchStartLocationToBlackboard() { throw new NoImpl(0x1254710); }
    }
}
