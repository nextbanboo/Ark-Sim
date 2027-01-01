using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RacingEnemyLockMagnet : ActionNode
    {
        public ActionTargetType _source;
        public ActionTargetType _target;
        public bool _unlock;
        public float _magnetSpeed;

        public override SourceType allowedSource
        {
            [Rva(0x11c1c30)] get { return SourceType.ALL; }
        }
        [Rva(0x11c18f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11c18f0); }
        [Rva(0x11c1bc0)] public RacingEnemyLockMagnet() { throw new NoImpl(0x11c1bc0); }
    }
}
