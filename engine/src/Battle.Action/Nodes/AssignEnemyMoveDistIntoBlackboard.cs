using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEnemyMoveDistIntoBlackboard : ActionNode
    {
        public string _blackboardKey;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x10e3460)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x10e3280)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e3280); }
        [Rva(0x10e3400)] public AssignEnemyMoveDistIntoBlackboard() { throw new NoImpl(0x10e3400); }
    }
}
