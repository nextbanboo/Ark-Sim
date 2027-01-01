using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IsCloseToFootball : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _ignoreIsSelected;
        public bool _justCloseNotStop;

        public override SourceType allowedSource
        {
            [Rva(0x11932b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11930d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11930d0); }
        [Rva(0x1193240)] public IsCloseToFootball() { throw new NoImpl(0x1193240); }
    }
}
