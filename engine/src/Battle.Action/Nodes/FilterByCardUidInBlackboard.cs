using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterByCardUidInBlackboard : ActionNode
    {
        public string _blackboardKey;

        public override SourceType allowedSource
        {
            [Rva(0x1216390)] get { return SourceType.ALL; }
        }
        [Rva(0x1216170)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1216170); }
        [Rva(0x1216300)] public FilterByCardUidInBlackboard() { throw new NoImpl(0x1216300); }
    }
}
