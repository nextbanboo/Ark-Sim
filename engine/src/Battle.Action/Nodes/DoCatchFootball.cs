using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DoCatchFootball : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11820b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1181db0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1181db0); }
        [Rva(0x1182040)] public DoCatchFootball() { throw new NoImpl(0x1182040); }
    }
}
