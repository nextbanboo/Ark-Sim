using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CheckEnemyAbilityName : ActionNode
    {
        public ActionTargetType _target;
        public string _abilityName;

        public override SourceType allowedSource
        {
            [Rva(0x11f6ca0)] get { return SourceType.ALL; }
        }
        [Rva(0x11f6a60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11f6a60); }
        [Rva(0x11f6c40)] public CheckEnemyAbilityName() { throw new NoImpl(0x11f6c40); }
    }
}
