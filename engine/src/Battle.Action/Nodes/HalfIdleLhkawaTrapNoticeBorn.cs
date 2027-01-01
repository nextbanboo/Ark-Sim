using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleLhkawaTrapNoticeBorn : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _rangeId;
        public string _envSystemKey;

        public override SourceType allowedSource
        {
            [Rva(0x118db00)] get { return SourceType.ALL; }
        }
        [Rva(0x118d790)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118d790); }
        [Rva(0x118da40)] public HalfIdleLhkawaTrapNoticeBorn() { throw new NoImpl(0x118da40); }
    }
}
