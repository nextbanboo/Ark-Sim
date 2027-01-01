using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AutochessAssignEquipCntToBlackboard : ActionNode
    {
        public bool _onlyGoldenEquip;
        public string _blackboardKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10d7f00)] get { return SourceType.ALL; }
        }
        [Rva(0x10d7d10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10d7d10); }
        [Rva(0x10d7e90)] public AutochessAssignEquipCntToBlackboard() { throw new NoImpl(0x10d7e90); }
    }
}
