using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act44SideAssignRushTimeProgressToBlackboard : ActionNode
    {
        public string _envSysKey;
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10b33d0)] get { return SourceType.ALL; }
        }
        [Rva(0x10b3150)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b3150); }
        [Rva(0x10b3310)] public Act44SideAssignRushTimeProgressToBlackboard() { throw new NoImpl(0x10b3310); }
    }
}
