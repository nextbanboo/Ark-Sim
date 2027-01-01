using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class PauseAbility : ActionNode
    {
        public string _abilityName;
        public ActionTargetType _actionTargetType;
        public bool _recoverFromPauseState;

        public override SourceType allowedSource
        {
            [Rva(0x122ee30)] get { return SourceType.ALL; }
        }
        [Rva(0x122ec20)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x122ec20); }
        [Rva(0x122edd0)] public PauseAbility() { throw new NoImpl(0x122edd0); }
    }
}
