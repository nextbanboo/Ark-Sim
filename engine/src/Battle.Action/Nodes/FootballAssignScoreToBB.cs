using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FootballAssignScoreToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;
        public ScoreType _scoreType;

        public override SourceType allowedSource
        {
            [Rva(0x1185c90)] get { return SourceType.ALL; }
        }
        [Rva(0x1185a70)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1185a70); }
        [Rva(0x1185c20)] public FootballAssignScoreToBB() { throw new NoImpl(0x1185c20); }

        public enum ScoreType
        {
            Normal = 0,
            Ahead = 1,
            Behind = 2,
        }
    }
}
