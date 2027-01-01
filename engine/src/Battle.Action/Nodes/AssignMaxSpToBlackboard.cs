using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignMaxSpToBlackboard : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10f1c50)] get { return SourceType.ALL; }
        }
        [Rva(0x10f1ad0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10f1ad0); }
        [Rva(0x10f1bf0)] public AssignMaxSpToBlackboard() { throw new NoImpl(0x10f1bf0); }
    }
}
