using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckCost : ActionNode
    {
        public CompareType _compareType;
        public string _blackboardKey;
        public bool _considerNegativeCost;

        public override SourceType allowedSource
        {
            [Rva(0x11f66b0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f6340)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f6340); }
        [Rva(0x11f6620)] public CheckCost() { throw new NoImpl(0x11f6620); }
    }
}
