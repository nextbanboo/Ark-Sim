using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CalculateFeverSpShowBuffRemainingProgress : ActionNode
    {
        public string _feverKey;
        public string _passedTimeBlackboardKey;
        public string _targetBlackboardKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x116f2f0)] get { return SourceType.ALL; }
        }
        [Rva(0x116ee30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x116ee30); }
        [Rva(0x116f210)] public CalculateFeverSpShowBuffRemainingProgress() { throw new NoImpl(0x116f210); }
    }
}
