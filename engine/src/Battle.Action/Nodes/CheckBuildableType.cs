using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBuildableType : ActionNode
    {
        public ActionTargetType _target;
        public BuildableType _buildableType;
        public bool _checkOriginCondition;

        public override SourceType allowedSource
        {
            [Rva(0x12202f0)] get { return SourceType.ALL; }
        }
        [Rva(0x12200f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12200f0); }
        [Rva(0x1220290)] public CheckBuildableType() { throw new NoImpl(0x1220290); }
    }
}
