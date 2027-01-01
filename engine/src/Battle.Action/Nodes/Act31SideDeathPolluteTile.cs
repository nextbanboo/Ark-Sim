using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act31SideDeathPolluteTile : ActionNode
    {
        public ActionTargetType _sourceType;
        public float _rangeRadius;

        public override SourceType allowedSource
        {
            [Rva(0x10ad980)] get { return SourceType.ALL; }
        }
        [Rva(0x10ad410)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10ad410); }
        [Rva(0x10ad910)] public Act31SideDeathPolluteTile() { throw new NoImpl(0x10ad910); }
    }
}
