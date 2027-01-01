using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyDirection : ActionNode
    {
        public ActionTargetType _target;
        public SharedConsts.Direction _direction;
        public bool _useBB;
        public string _bbKey;

        public override SourceType allowedSource
        {
            [Rva(0x120e770)] get { return SourceType.ALL; }
        }
        [Rva(0x120e560)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x120e560); }
        [Rva(0x120e6e0)] public CheckEnemyDirection() { throw new NoImpl(0x120e6e0); }
    }
}
