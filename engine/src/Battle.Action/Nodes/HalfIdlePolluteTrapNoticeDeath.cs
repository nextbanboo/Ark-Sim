using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdlePolluteTrapNoticeDeath : ActionNode
    {
        public ActionTargetType _sourceType;
        public string _envSystemKey;

        public override SourceType allowedSource
        {
            [Rva(0x118efe0)] get { return SourceType.ALL; }
        }
        [Rva(0x118eca0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118eca0); }
        [Rva(0x118ef50)] public HalfIdlePolluteTrapNoticeDeath() { throw new NoImpl(0x118ef50); }
    }
}
