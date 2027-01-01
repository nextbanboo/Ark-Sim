using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class UpdateScoreManually : ActionNode
    {
        public ScoreType _score;

        public override SourceType allowedSource
        {
            [Rva(0x1166fa0)] get { return SourceType.ALL; }
        }
        [Rva(0x1166dd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1166dd0); }
        [Rva(0x1166f40)] public UpdateScoreManually() { throw new NoImpl(0x1166f40); }

        public enum ScoreType
        {
            FAIL = 0,
            BASIC = 3,
            ADVANCE = 4,
        }
    }
}
