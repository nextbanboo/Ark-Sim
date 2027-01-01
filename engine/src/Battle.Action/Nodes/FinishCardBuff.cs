using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishCardBuff : ActionNode
    {
        public override SourceType allowedSource
        {
            [Rva(0x11138d0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1113600)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var owner=snapshot.buff;if(owner==null)return false;foreach(var p in BattleController.instance.playerDataList){var cards=BattleController.instance.GetDeck(p.playerSide).cards;for(int i=0,n=CollectionExtensions.SafeCount(cards);i<n;i++)cards[i].FinishCardBuffByOwner(owner);}return true; }
        [Rva(0x1113870)] public FinishCardBuff() { throw new NoImpl(0x1113870); }
    }
}
