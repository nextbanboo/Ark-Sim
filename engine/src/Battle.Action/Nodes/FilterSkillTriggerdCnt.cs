using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterSkillTriggerdCnt : ActionNode
    {
        public ActionTargetType _target;
        public CompareType _compareType;
        public int _count;
        public bool _useCurTriggerCnt;

        public override SourceType allowedSource
        {
            [Rva(0x122c7d0)] get { return SourceType.ALL; }
        }
        [Rva(0x122c530)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122c530); }
        [Rva(0x122c770)] public FilterSkillTriggerdCnt() { throw new NoImpl(0x122c770); }
    }
}
