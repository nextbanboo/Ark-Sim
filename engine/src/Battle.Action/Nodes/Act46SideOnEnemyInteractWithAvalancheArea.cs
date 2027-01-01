using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideOnEnemyInteractWithAvalancheArea : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isEnter;
        public string _areaIndexKey;

        public override SourceType allowedSource
        {
            [Rva(0x10b6260)] get { return SourceType.ALL; }
        }
        [Rva(0x10b5fc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b5fc0); }
        [Rva(0x10b61d0)] public Act46SideOnEnemyInteractWithAvalancheArea() { throw new NoImpl(0x10b61d0); }
    }
}
