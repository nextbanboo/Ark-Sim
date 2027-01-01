using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishSeveralBuffsById : ActionNode
    {
        public ActionTargetType _targetType;
        public string[] _buffKeys;
        public bool _decCntIfStack;
        public bool _updateOverrideMap;

        public override SourceType allowedSource
        {
            [Rva(0x1100480)] get { return SourceType.ALL; }
        }
        [Rva(0x1100290)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1100290); }
        [Rva(0x1100410)] public FinishSeveralBuffsById() { throw new NoImpl(0x1100410); }
    }
}
