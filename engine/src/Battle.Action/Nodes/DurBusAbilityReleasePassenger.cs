using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class DurBusAbilityReleasePassenger : ActionNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public bool _releaseLastOnly;
        public bool _releaseOnProjectileTracePos;
        public bool _releaseOnProjectileCurrentPos;
        public bool _releaseMarkedOnly;

        public override SourceType allowedSource
        {
            [Rva(0x122aec0)] get { return SourceType.ALL; }
        }
        [Rva(0x122aab0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122aab0); }
        [Rva(0x122ae30)] public DurBusAbilityReleasePassenger() { throw new NoImpl(0x122ae30); }
    }
}
