using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class ForceRechargeToken : ActionNode
    {
        public ActionTargetType _target;
        public string _cntKey;
        public Deck.Card.RechargeTiming _rechargeTiming;
        public bool _refreshRemainingCnt;

        public override SourceType allowedSource
        {
            [Rva(0x11ffbc0)] get { return SourceType.ALL; }
        }
        [Rva(0x11ff9d0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11ff9d0); }
        [Rva(0x11ffb30)] public ForceRechargeToken() { throw new NoImpl(0x11ffb30); }
    }
}
