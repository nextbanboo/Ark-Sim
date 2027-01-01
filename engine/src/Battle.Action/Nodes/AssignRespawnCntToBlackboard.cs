using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignRespawnCntToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f29f0)] get { return SourceType.ALL; }
        }
        [Rva(0x10f2860)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var target = GetActionTarget(ref snapshot, _targetType); if (target == null || string.IsNullOrEmpty(_blackboardKey)) return false; blackboard.Assign(_blackboardKey, (float)target.respawnCnt); return true; }
        [Rva(0x10f2980)] public AssignRespawnCntToBlackboard() { throw new NoImpl(0x10f2980); }
    }
}
