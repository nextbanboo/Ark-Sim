using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CoopBoatGainScore : ActionNode
    {
        public int _score;
        public bool _loadFromBlackboard;
        public string _scoreKey;
        public bool isMin;

        public override SourceType allowedSource
        {
            [Rva(0x11586a0)] get { return SourceType.ALL; }
        }
        [Rva(0x1158470)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1158470); }
        [Rva(0x1158610)] public CoopBoatGainScore() { throw new NoImpl(0x1158610); }
    }
}
