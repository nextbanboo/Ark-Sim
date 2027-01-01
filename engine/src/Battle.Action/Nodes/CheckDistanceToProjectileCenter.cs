using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckDistanceToProjectileCenter : ActionNode
    {
        public ActionTargetType _targetType;
        public CompareType _condType;
        public string _distBbKey;
        public bool _useBuffProjectile;

        public override SourceType allowedSource
        {
            [Rva(0x11afe60)] get { return SourceType.FROM_PROJECTILE; }
        }
        [Rva(0x11afb30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11afb30); }
        [Rva(0x11afdd0)] public CheckDistanceToProjectileCenter() { throw new NoImpl(0x11afdd0); }
    }
}
