using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act56SideIter2SetDreamkeeperState : Act56SideIter2ActionNodeBase
    {
        public ActionTargetType _characterType;
        public bool _isDreamkeeper;

        [Rva(0x10c9240)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c9240); }
        [Rva(0x10c93e0)] public Act56SideIter2SetDreamkeeperState() { throw new NoImpl(0x10c93e0); }
    }
}
