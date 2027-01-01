using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class RechargeTokenByKey : ActionNode
    {
        public string _tokenKey;
        public string _cntKey;
        public Deck.Card.RechargeTiming _rechargeTiming;
        public bool _refreshRemainingCnt;

        public override SourceType allowedSource
        {
            [Rva(0x1202e40)] get { return SourceType.ALL; }
        }
        [Rva(0x1202c50)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1202c50); }
        [Rva(0x1202db0)] public RechargeTokenByKey() { throw new NoImpl(0x1202db0); }
    }
}
