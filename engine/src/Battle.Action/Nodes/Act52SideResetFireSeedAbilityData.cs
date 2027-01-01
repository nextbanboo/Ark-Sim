using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideResetFireSeedAbilityData : ActionNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x10c58c0)] get { return SourceType.ALL; }
        }
        [Rva(0x10c55b0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c55b0); }
        [Rva(0x10c5830)] public Act52SideResetFireSeedAbilityData() { throw new NoImpl(0x10c5830); }
    }
}
