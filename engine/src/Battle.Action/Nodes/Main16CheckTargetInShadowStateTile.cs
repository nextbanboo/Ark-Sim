using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Main16CheckTargetInShadowStateTile : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11bf8b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11bf650)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bf650); }
        [Rva(0x11bf840)] public Main16CheckTargetInShadowStateTile() { throw new NoImpl(0x11bf840); }
    }
}
