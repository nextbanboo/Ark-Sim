using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act52SideAssignFireSeedCntToBB : ActionNode
    {
        public ActionTargetType _targetType;
        public string _abilityName;
        public string _key;

        public override SourceType allowedSource
        {
            [Rva(0x10c3d70)] get { return SourceType.ALL; }
        }
        [Rva(0x10c39d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c39d0); }
        [Rva(0x10c3cc0)] public Act52SideAssignFireSeedCntToBB() { throw new NoImpl(0x10c3cc0); }
    }
}
