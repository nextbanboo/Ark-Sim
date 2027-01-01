using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishCardBuffsByKey : ActionNode
    {
        public string _cardBuffKey;
        public bool _findAllCard;
        public bool _useUid;
        public bool _ignoreOwner;
        public bool _onlyOwner;

        public override SourceType allowedSource
        {
            [Rva(0x1113d20)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x1113930)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var cap=new __c__DisplayClass7_0{__4__this=this};var c=GetActionTarget(ref snapshot,ActionTargetType.BUFF_OWNER) as Character;if(c==null&&!_ignoreOwner)return false;cap.uid=0;if(_useUid&&!uint.TryParse(blackboard.GetString("card_uid"),out cap.uid))return false;if(_findAllCard){BattleController.instance.ForeachActiveDecks(new System.Action<Deck>(cap._Execute_b__0));}else{var d=_ignoreOwner?BattleController.instance.GetDeck((PlayerSide)0):BattleController.instance.GetDeck(c);int n=d.cards?.Length??0;for(int i=0;i<n;i++){var p=d.cards[i];if(!_onlyOwner||c.cardUid==p.uniqueId)p.FinishCardBuffByKey(_cardBuffKey);}}return true; }
        [Rva(0x1113cc0)] public FinishCardBuffsByKey() { throw new NoImpl(0x1113cc0); }

        public sealed partial class __c__DisplayClass7_0
        {
            public FinishCardBuffsByKey __4__this;
            public uint uid;

            [Rva(0x52acc0)] public __c__DisplayClass7_0() { }
            [Rva(0x111b3b0)] public void _Execute_b__0(Deck deck) { int n=deck.cards?.Length??0;for(int i=0;i<n;i++){var c=deck.cards[i];if(!__4__this._useUid||c.uniqueId==uid)c.FinishCardBuffByKey(__4__this._cardBuffKey);} }
        }
    }
}
