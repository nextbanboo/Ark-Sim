using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class MoveEnemyToTargetDirPos : ActionNode
    {
        public ActionTargetType _target;
        public MotionMode _motionMode;
        public float _randomOffset;

        public override SourceType allowedSource
        {
            [Rva(0x1163960)] get { return SourceType.ALL; }
        }
        [Rva(0x1163210)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1163210); }
        [Rva(0x11638f0)] public MoveEnemyToTargetDirPos() { throw new NoImpl(0x11638f0); }
    }
}
