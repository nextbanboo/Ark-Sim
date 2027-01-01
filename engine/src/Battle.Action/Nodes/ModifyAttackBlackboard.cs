using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ModifyAttackBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public int _modeIndex;

        public override SourceType allowedSource
        {
            [Rva(0x1261dd0)] get { return SourceType.ALL; }
        }
        [Rva(0x1261bc0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1261bc0); }
        [Rva(0x1261d60)] public ModifyAttackBlackboard() { throw new NoImpl(0x1261d60); }
    }
}
