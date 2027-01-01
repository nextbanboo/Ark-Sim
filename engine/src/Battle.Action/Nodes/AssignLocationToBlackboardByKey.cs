using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignLocationToBlackboardByKey : ActionNode
    {
        public string _rowKey;
        public string _colKey;

        public override SourceType allowedSource
        {
            [Rva(0x1255b90)] get { return SourceType.ALL; }
        }
        [Rva(0x12559b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12559b0); }
        [Rva(0x1255b30)] public AssignLocationToBlackboardByKey() { throw new NoImpl(0x1255b30); }
    }
}
