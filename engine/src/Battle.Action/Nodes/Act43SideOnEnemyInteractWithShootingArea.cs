using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act43SideOnEnemyInteractWithShootingArea : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isEnter;

        public override SourceType allowedSource
        {
            [Rva(0x10b2eb0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b2cd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b2cd0); }
        [Rva(0x10b2e40)] public Act43SideOnEnemyInteractWithShootingArea() { throw new NoImpl(0x10b2e40); }
    }
}
