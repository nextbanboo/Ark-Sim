using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCurrentLevelProgressRatio : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _levelProgressKey;
        public CompareType _condType;
        public FP _levelProgressRatio;

        public override SourceType allowedSource
        {
            [Rva(0x11f6a00)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x11f6710)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f6710); }
        [Rva(0x11f6960)] public CheckCurrentLevelProgressRatio() { throw new NoImpl(0x11f6960); }
    }
}
