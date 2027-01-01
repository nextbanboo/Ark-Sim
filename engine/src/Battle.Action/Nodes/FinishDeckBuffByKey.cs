using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishDeckBuffByKey : ActionNode
    {
        public ActionTargetType _target;
        public string _deckBuffKey;
        public bool _removeFromAllCard;

        public override SourceType allowedSource
        {
            [Rva(0x1178130)] get { return SourceType.ALL; }
        }
        [Rva(0x1177cd0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { if(string.IsNullOrEmpty(_deckBuffKey))return false;if(_removeFromAllCard){BattleController.instance.ForeachCard((PlayerSide)0,new System.Action<Deck.Card[]>(_Execute_b__5_0));return true;}var c=GetActionTarget(ref snapshot,_target) as Character;if(c==null)return false;bool any=false;foreach(var p in BattleController.instance.playerDataList){var card=BattleController.instance.GetDeck(p.playerSide).FindCard(c.data.uniqueId);if(card!=null){card.FinishDeckBuffByKey(_deckBuffKey);any=true;}}return any; }
        [Rva(0x11780d0)] public FinishDeckBuffByKey() { throw new NoImpl(0x11780d0); }
        [Rva(0x1178010)] public void _Execute_b__5_0(Deck.Card[] cards) { int n=cards?.Length??0;for(int i=0;i<n;i++)cards[i].FinishDeckBuffByKey(_deckBuffKey); }
    }
}
