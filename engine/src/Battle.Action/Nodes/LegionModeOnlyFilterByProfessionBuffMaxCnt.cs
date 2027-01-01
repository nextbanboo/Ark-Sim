using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyFilterByProfessionBuffMaxCnt : ActionNode
    {
        public ActionTargetType _targetType;
        public int _valueToCompare;
        public string _valueToCompareKey;
        public CompareType _condType;

        public override SourceType allowedSource
        {
            [Rva(0x11a7080)] get { return SourceType.ALL; }
        }
        [Rva(0x11a6d50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a6d50); }
        [Rva(0x11a7010)] public LegionModeOnlyFilterByProfessionBuffMaxCnt() { throw new NoImpl(0x11a7010); }
    }
}
