using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsSourceBlackboardEqualWithUnitUid : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public string _buffKey;

        public override SourceType allowedSource
        {
            [Rva(0x10ec670)] get { return SourceType.ALL; }
        }
        [Rva(0x10ec410)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ec410); }
        [Rva(0x10ec600)] public IsSourceBlackboardEqualWithUnitUid() { throw new NoImpl(0x10ec600); }
    }
}
