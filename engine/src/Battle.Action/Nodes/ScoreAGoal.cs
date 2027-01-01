using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ScoreAGoal : ActionNode
    {
        public SideTypeIndex _sideType;
        public int value;

        public override SourceType allowedSource
        {
            [Rva(0x1194790)] get { return SourceType.ALL; }
        }
        [Rva(0x1194550)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1194550); }
        [Rva(0x1194720)] public ScoreAGoal() { throw new NoImpl(0x1194720); }
    }
}
