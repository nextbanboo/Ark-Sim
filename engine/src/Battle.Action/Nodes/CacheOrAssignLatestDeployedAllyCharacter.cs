using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CacheOrAssignLatestDeployedAllyCharacter : ActionNode
    {
        public ActionTargetType _ownerType;
        public string _anchorUidKey;

        public override SourceType allowedSource
        {
            [Rva(0x1259510)] get { return SourceType.ALL; }
        }
        [Rva(0x1259300)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1259300); }
        [Rva(0x1259480)] public CacheOrAssignLatestDeployedAllyCharacter() { throw new NoImpl(0x1259480); }
    }
}
