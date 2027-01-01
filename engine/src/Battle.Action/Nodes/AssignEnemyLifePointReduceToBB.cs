using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEnemyLifePointReduceToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _targetBlackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e3220)] get { return SourceType.ALL; }
        }
        [Rva(0x10e3000)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e3000); }
        [Rva(0x10e3190)] public AssignEnemyLifePointReduceToBB() { throw new NoImpl(0x10e3190); }
    }
}
