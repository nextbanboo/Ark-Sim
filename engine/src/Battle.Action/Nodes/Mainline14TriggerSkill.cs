using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Mainline14TriggerSkill : ActionNode
    {
        public string _evnSysKey;
        public bool _isTriggeredByBoss;

        public override SourceType allowedSource
        {
            [Rva(0x12897c0)] get { return SourceType.ALL; }
        }
        [Rva(0x12895a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x12895a0); }
        [Rva(0x1289730)] public Mainline14TriggerSkill() { throw new NoImpl(0x1289730); }
    }
}
