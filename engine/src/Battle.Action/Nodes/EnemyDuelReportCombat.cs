using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyDuelReportCombat : ActionNode
    {
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x11758f0)] get { return SourceType.ALL; }
        }
        [Rva(0x1175710)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1175710); }
        [Rva(0x1175880)] public EnemyDuelReportCombat() { throw new NoImpl(0x1175880); }
    }
}
