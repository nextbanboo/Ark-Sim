using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class SwitchSide : ActionNode
    {
        public ActionTargetType _targetType;
        public SideType _sideType;
        public bool _alwaysShowEnemyHp;
        public bool _markEnemyKilled;

        public override SourceType allowedSource
        {
            [Rva(0x127f2a0)] get { return SourceType.ALL; }
        }
        [Rva(0x127eff0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x127eff0); }
        [Rva(0x127f230)] public SwitchSide() { throw new NoImpl(0x127f230); }
    }
}
