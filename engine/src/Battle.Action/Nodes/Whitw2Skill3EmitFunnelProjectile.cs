using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Whitw2Skill3EmitFunnelProjectile : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x1296d90)] get { return SourceType.ALL; }
        }
        [Rva(0x12969c0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12969c0); }
        [Rva(0x1296cf0)] public Whitw2Skill3EmitFunnelProjectile() { throw new NoImpl(0x1296cf0); }
    }
}
