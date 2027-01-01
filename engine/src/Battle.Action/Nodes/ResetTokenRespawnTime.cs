using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ResetTokenRespawnTime : ActionNode
    {
        public ActionTargetType _target;
        public bool _waitFirstPeriod;

        public override SourceType allowedSource
        {
            [Rva(0x117ae00)] get { return SourceType.ALL; }
        }
        [Rva(0x117ac80)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x117ac80); }
        [Rva(0x117ada0)] public ResetTokenRespawnTime() { throw new NoImpl(0x117ada0); }
    }
}
