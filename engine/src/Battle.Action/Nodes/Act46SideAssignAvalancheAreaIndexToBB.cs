using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act46SideAssignAvalancheAreaIndexToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x10b5330)] get { return SourceType.ALL; }
        }
        [Rva(0x10b50f0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10b50f0); }
        [Rva(0x10b52a0)] public Act46SideAssignAvalancheAreaIndexToBB() { throw new NoImpl(0x10b52a0); }
    }
}
