using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignSpecialEndPointOrRevert : ActionNode
    {
        public ActionTargetType _target;
        public string _colKey;
        public string _rowKey;
        public bool _revertToDefault;

        public override SourceType allowedSource
        {
            [Rva(0x1199b80)] get { return SourceType.ALL; }
        }
        [Rva(0x1199930)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1199930); }
        [Rva(0x1199b20)] public AssignSpecialEndPointOrRevert() { throw new NoImpl(0x1199b20); }
    }
}
