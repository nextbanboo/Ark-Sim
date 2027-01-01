using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckAbilityDamageDeadly : ActionNode
    {
        public ActionTargetType _sourceType;
        public DamageType _damageType;

        public override SourceType allowedSource
        {
            [Rva(0x116ff70)] get { return SourceType.ALL; }
        }
        [Rva(0x116fb30)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x116fb30); }
        [Rva(0x116ff00)] public CheckAbilityDamageDeadly() { throw new NoImpl(0x116ff00); }
    }
}
