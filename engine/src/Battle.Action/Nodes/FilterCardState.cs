using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FilterCardState : ActionNode
    {
        public Deck.Card.State _cardState;
        public ActionTargetType _target;
        public bool _filterTokenOrHostCard;

        public override SourceType allowedSource
        {
            [Rva(0x122bbb0)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x122b970)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;uint uid=c.cardUid;if(_filterTokenOrHostCard){if(c.tokenOrHostUid==0)return false;uid=c.tokenOrHostUid;}var card=BattleController.instance.GetDeck(c.playerSide).FindCard(uid);return card!=null&&card.state==_cardState; }
        [Rva(0x122bb40)] public FilterCardState() { throw new NoImpl(0x122bb40); }
    }
}
