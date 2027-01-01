using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceSetToProjectilePosition : ActionNode
    {
        public ActionTargetType _target;
        public bool _useSourceManagedProjectile;
        public bool _checkTargetDelayToProjectile;

        public override SourceType allowedSource
        {
            [Rva(0x119e090)] get { return SourceType.ALL; }
        }
        [Rva(0x119dbc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x119dbc0); }
        [Rva(0x119de60)] public bool _CheckTargetDelayToProjectile(Projectile projectile, Unit target) { throw new NoImpl(0x119de60); }
        [Rva(0x119e030)] public ForceSetToProjectilePosition() { throw new NoImpl(0x119e030); }
    }
}
