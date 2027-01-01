using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfSourceFromEnemyDirection : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public SharedConsts.Direction _direction;

        public override SourceType allowedSource
        {
            [Rva(0x121a350)] get { return SourceType.ALL; }
        }
        [Rva(0x1219b30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1219b30); }
        [Rva(0x121a070)] public Vector2 _GetRowRange(Enemy enemy) { throw new NoImpl(0x121a070); }
        [Rva(0x1219e00)] public Vector2 _GetColRange(Enemy enemy) { throw new NoImpl(0x1219e00); }
        [Rva(0x121a2d0)] public IfSourceFromEnemyDirection() { throw new NoImpl(0x121a2d0); }
    }
}
