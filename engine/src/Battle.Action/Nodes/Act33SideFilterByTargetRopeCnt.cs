using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act33SideFilterByTargetRopeCnt : ActionNode
    {
        public ActionTargetType _targetType;
        public int _valueToCompare;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x10afa80)] get { return SourceType.ALL; }
        }
        [Rva(0x10af740)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10af740); }
        [Rva(0x10afa10)] public Act33SideFilterByTargetRopeCnt() { throw new NoImpl(0x10afa10); }
    }
}
