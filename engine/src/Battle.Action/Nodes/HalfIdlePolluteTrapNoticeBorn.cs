using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdlePolluteTrapNoticeBorn : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _envSystemKey;
        public string _rangeId;

        public override SourceType allowedSource
        {
            [Rva(0x118ec40)] get { return SourceType.ALL; }
        }
        [Rva(0x118e8d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118e8d0); }
        [Rva(0x118eb80)] public HalfIdlePolluteTrapNoticeBorn() { throw new NoImpl(0x118eb80); }
    }
}
