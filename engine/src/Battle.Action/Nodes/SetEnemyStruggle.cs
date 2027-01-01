using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SetEnemyStruggle : ActionNode
    {
        public ActionTargetType _target;
        public bool _isStruggle;

        public override SourceType allowedSource
        {
            [Rva(0x127c200)] get { return SourceType.ALL; }
        }
        [Rva(0x127c040)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127c040); }
        [Rva(0x127c1a0)] public SetEnemyStruggle() { throw new NoImpl(0x127c1a0); }
    }
}
