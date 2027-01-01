using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HostKillSummonedApopsisEnemy : ActionNode
    {
        public ActionTargetType _source;

        public override SourceType allowedSource
        {
            [Rva(0x11cc890)] get { return SourceType.ALL; }
        }
        [Rva(0x11cc590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11cc590); }
        [Rva(0x11cc820)] public HostKillSummonedApopsisEnemy() { throw new NoImpl(0x11cc820); }
    }
}
