using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Act56SideIter2ApplySkillStartBurst : Act56SideIter2ActionNodeBase
    {
        public ActionTargetType _characterType;

        [Rva(0x10c8420)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x10c8420); }
        [Rva(0x10c85b0)] public Act56SideIter2ApplySkillStartBurst() { throw new NoImpl(0x10c85b0); }
    }
}
