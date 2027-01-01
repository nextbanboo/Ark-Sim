using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RechargeToken : ActionNode
    {
        public string _cntKey;
        public Deck.Card.RechargeTiming _rechargeTiming;
        public bool _refreshRemainingCnt;

        public override SourceType allowedSource
        {
            [Rva(0x12030b0)] get { return SourceType.ALL; }
        }
        [Rva(0x1202ea0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=snapshot.target as Character;return c!=null && c.RechargeToken(blackboard.GetIntOrDefault(_cntKey,1,false),_rechargeTiming,_refreshRemainingCnt); }
        [Rva(0x1203020)] public RechargeToken() { throw new NoImpl(0x1203020); }
    }
}
