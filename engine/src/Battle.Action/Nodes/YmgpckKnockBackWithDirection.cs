using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class YmgpckKnockBackWithDirection : ActionNode
    {
        public SharedConsts.Direction _direction;
        public bool _useSourceDirection;
        public int _defaultForceLevel;
        public bool needUpdateVelocity;

        public override SourceType allowedSource
        {
            [Rva(0x10c2b10)] get { return SourceType.ALL; }
        }
        [Rva(0x10c2700)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c2700); }
        [Rva(0x10c2ab0)] public YmgpckKnockBackWithDirection() { throw new NoImpl(0x10c2ab0); }
    }
}
