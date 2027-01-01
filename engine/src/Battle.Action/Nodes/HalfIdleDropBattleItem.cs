using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class HalfIdleDropBattleItem : ActionNode
    {
        public string _poolKeyBB;
        public string _countBB;

        public override SourceType allowedSource
        {
            [Rva(0x118ad10)] get { return SourceType.ALL; }
        }
        [Rva(0x118aaa0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x118aaa0); }
        [Rva(0x118ac60)] public HalfIdleDropBattleItem() { throw new NoImpl(0x118ac60); }
    }
}
