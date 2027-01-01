using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateDeckBuff : ActionNode, IBuffSource
    {
        public DeckBuff _deckBuff;
        public bool _randomOneDeckCard;
        public bool _filterIsInHand;
        public bool _exceptTokenAndTrap;
        public bool _onlyTokenAndTrap;
        public bool _excludeTarget;
        public bool _onlyToTarget;
        public bool _checkContainsBeforeAdd;
        public ActionTargetType _target;
        public List<Deck.Card> m_cards;

        public override SourceType allowedSource
        {
            [Rva(0x11723d0)] get { return SourceType.ALL; }
        }
        [Rva(0x1171b60)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var cap=new __c__DisplayClass12_0{__4__this=this,target=GetActionTarget(ref snapshot,_target) as Character};if(_deckBuff.buff==null||(_onlyToTarget||_excludeTarget)&&cap.target==null)return false;var side=snapshot.source!=null?snapshot.source.playerSide:0;BattleController.instance.ForeachCard(side,new System.Action<Deck.Card[]>(cap._Execute_b__0));if(_randomOneDeckCard && (m_cards?.Count??0)>0){int i=UnityEngine.Random.Range(0,m_cards.Count);BattleController.instance.AddDeckBuff(m_cards[i],_deckBuff,blackboard);}else{int n=m_cards?.Count??0;for(int i=0;i<n;i++){var c=m_cards[i];if(!_checkContainsBeforeAdd||!c.ContainsDeckBuff(_deckBuff.buff.buffKey))BattleController.instance.AddDeckBuff(c,_deckBuff,blackboard);}}m_cards.Clear();return true; }
        [Rva(0x1172010)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1172010); }
        [Rva(0x11720b0)] public void _CollectCard(Deck.Card[] cards, Character targetCanbeNull) { for(int i=0;i<(cards?.Length??0);i++){var c=cards[i];if(_filterIsInHand&&!c.isInHand)continue;if(_exceptTokenAndTrap&&!BattleUtil.CheckProfessionMask((ProfessionCategory)0x27f,c.data.profession,false))continue;if(_onlyTokenAndTrap&&BattleUtil.CheckProfessionMask((ProfessionCategory)0x27f,c.data.profession,false))continue;if(c.ContainsDeckBuff(_deckBuff.buff.buffKey))continue;if(_excludeTarget&&targetCanbeNull.data.uniqueId==c.uniqueId)continue;if(_onlyToTarget&&targetCanbeNull.data.uniqueId!=c.uniqueId)continue;m_cards.Add(c);} }
        [Rva(0x1172310)] public CreateDeckBuff() { throw new NoImpl(0x1172310); }

        public sealed partial class __c__DisplayClass12_0
        {
            public CreateDeckBuff __4__this;
            public Character target;

            [Rva(0x52acc0)] public __c__DisplayClass12_0() { }
            [Rva(0x117d960)] public void _Execute_b__0(Deck.Card[] cards) { __4__this._CollectCard(cards,target); }
        }
    }
}
