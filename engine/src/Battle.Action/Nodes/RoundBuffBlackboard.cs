using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RoundBuffBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public string _buffKey;
        public RoundType _roundType;

        public override SourceType allowedSource
        {
            [Rva(0x10eef10)] get { return SourceType.ALL; }
        }
        [Rva(0x10eec20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10eec20); }
        [Rva(0x10eeeb0)] public RoundBuffBlackboard() { throw new NoImpl(0x10eeeb0); }

        public enum RoundType
        {
            Ceil = 0,
            Floor = 1,
            Round = 2,
        }
    }
}
