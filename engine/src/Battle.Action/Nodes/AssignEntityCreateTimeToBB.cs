using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class AssignEntityCreateTimeToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10e3f00)] get { return SourceType.ALL; }
        }
        [Rva(0x10e3d50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10e3d50); }
        [Rva(0x10e3e90)] public AssignEntityCreateTimeToBB() { throw new NoImpl(0x10e3e90); }
    }
}
