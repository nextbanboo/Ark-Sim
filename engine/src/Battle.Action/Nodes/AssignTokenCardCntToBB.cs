using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignTokenCardCntToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _countKey;
        public bool _assignMaxCount;

        public override SourceType allowedSource
        {
            [Rva(0x10f36f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10f33c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f33c0); }
        [Rva(0x10f3660)] public AssignTokenCardCntToBB() { throw new NoImpl(0x10f3660); }
    }
}
