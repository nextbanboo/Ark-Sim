using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class EnemyDurcarCheckOverlapWithHighland : ActionNode
    {
        public bool _ignoreCheckSomeTiles;
        public AdvancedBuildableMask _ignoredAdvancedBuildMask;
        public bool _checkStartOrExit;
        public bool _checkHeightType;
        public bool _ignoreHole;
        public const float CHECK_RADIUS = 0.150000006f;

        public override SourceType allowedSource
        {
            [Rva(0x1185250)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1184bb0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1184bb0); }
        [Rva(0x11851e0)] public EnemyDurcarCheckOverlapWithHighland() { throw new NoImpl(0x11851e0); }
    }
}
