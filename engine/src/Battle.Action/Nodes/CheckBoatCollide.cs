using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckBoatCollide : ActionNode
    {
        public ActionTargetType _target;
        public float _radius;
        public bool _setCollideTileToBB;
        public bool _calculateCollidePosToBB;

        public override SourceType allowedSource
        {
            [Rva(0x1156ef0)] get { return SourceType.ALL; }
        }
        [Rva(0x1156590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1156590); }
        [Rva(0x1156b10)] public bool _CheckTargetTile(Enemy target, GridPosition targetPos, Polygon2DPhysicsUtil.CircleStruct circle, Blackboard blackboard) { throw new NoImpl(0x1156b10); }
        [Rva(0x1156880)] public void _CalculateCollideTile(Tile target, Enemy source, Blackboard blackboard) { throw new NoImpl(0x1156880); }
        [Rva(0x1156e80)] public CheckBoatCollide() { throw new NoImpl(0x1156e80); }
    }
}
