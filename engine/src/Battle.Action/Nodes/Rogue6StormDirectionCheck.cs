using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Rogue6StormDirectionCheck : ActionNode
    {
        public ActionTargetType _target;

        public override SourceType allowedSource
        {
            [Rva(0x11ccda0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ccb50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ccb50); }
        [Rva(0x11ccd30)] public Rogue6StormDirectionCheck() { throw new NoImpl(0x11ccd30); }
    }
}
