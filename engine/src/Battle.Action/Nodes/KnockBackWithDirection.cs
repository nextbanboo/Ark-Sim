using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class KnockBackWithDirection : ActionNode
    {
        public SharedConsts.Direction _direction;
        public bool _useSourceDirection;
        public bool _useDirectionFromBlackboard;
        public string _directionKey;
        public int _defaultForceLevel;

        public override SourceType allowedSource
        {
            [Rva(0x11bd600)] get { return SourceType.ALL; }
        }
        [Rva(0x11bd1a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11bd1a0); }
        [Rva(0x11bd570)] public KnockBackWithDirection() { throw new NoImpl(0x11bd570); }
    }
}
