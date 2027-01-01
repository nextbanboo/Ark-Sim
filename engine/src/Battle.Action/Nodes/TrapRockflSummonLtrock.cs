using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TrapRockflSummonLtrock : ActionNode
    {
        public ActionTargetType _source;
        public string _enemyKey;
        public MotionMode _motionMode;
        public bool _unharmful;
        public bool _alwaysCountAsKilled;
        public float _midPosOffsetAlongDirection;
        public float _endPosOffsetAlongDirection;

        public override SourceType allowedSource
        {
            [Rva(0x1195e40)] get { return SourceType.ALL; }
        }
        [Rva(0x1195770)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1195770); }
        [Rva(0x1195dd0)] public TrapRockflSummonLtrock() { throw new NoImpl(0x1195dd0); }
    }
}
