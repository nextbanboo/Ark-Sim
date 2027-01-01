using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleLhtownTrapNoticeBorn : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public string _envSystemKey;

        public override SourceType allowedSource
        {
            [Rva(0x118e270)] get { return SourceType.ALL; }
        }
        [Rva(0x118df00)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118df00); }
        [Rva(0x118e1b0)] public HalfIdleLhtownTrapNoticeBorn() { throw new NoImpl(0x118e1b0); }
    }
}
