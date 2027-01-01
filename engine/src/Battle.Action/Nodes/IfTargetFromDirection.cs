using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class IfTargetFromDirection : ActionNode
    {
        public ActionTargetType _sourceType;
        public ActionTargetType _targetType;
        public SharedConsts.Direction _direction;
        public bool _checkTargetIsFromDirection;

        public override SourceType allowedSource
        {
            [Rva(0x121a8c0)] get { return SourceType.ALL; }
        }
        [Rva(0x121a5a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x121a5a0); }
        [Rva(0x121a840)] public IfTargetFromDirection() { throw new NoImpl(0x121a840); }
    }
}
