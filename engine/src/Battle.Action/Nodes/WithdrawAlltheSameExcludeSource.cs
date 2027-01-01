using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class WithdrawAlltheSameExcludeSource : ActionNode
    {
        public ActionTargetType _source;
        public bool _skipReborn;

        public override SourceType allowedSource
        {
            [Rva(0x111ba00)] get { return SourceType.ALL; }
        }
        [Rva(0x111b720)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x111b720); }
        [Rva(0x111b9a0)] public WithdrawAlltheSameExcludeSource() { throw new NoImpl(0x111b9a0); }
    }
}
