using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act51SideSetTower : ActionNode
    {
        public ActionTargetType _targetType;
        public bool _isRemove;
        public string _stateKey;

        public override SourceType allowedSource
        {
            [Rva(0x10c0920)] get { return SourceType.ALL; }
        }
        [Rva(0x10c0680)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c0680); }
        [Rva(0x10c0890)] public Act51SideSetTower() { throw new NoImpl(0x10c0890); }
    }
}
