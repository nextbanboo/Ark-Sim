using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class TriggerTokensAbility : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _abilityName;
        public bool _checkCanUseAblityFlag;

        public override SourceType allowedSource
        {
            [Rva(0x1296120)] get { return SourceType.ALL; }
        }
        [Rva(0x1295d20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1295d20); }
        [Rva(0x1296090)] public TriggerTokensAbility() { throw new NoImpl(0x1296090); }
    }
}
