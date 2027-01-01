using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class BaseCreateCardBuff : ActionNode
    {
        public Deck.Card.CardBuff.LifeType _lifeType;
        public bool _isRatio;
        public bool _enableMaxStackCount;
        public bool _filterIsInHand;
        public bool _useCardBuffKey;
        public string _cardBuffKey;

        public override SourceType allowedSource
        {
            [Rva(0x1107040)] get { return SourceType.FROM_BUFF; }
        }
        public string cardBuffKey
        {
            [Rva(0x11070a0)] get { return _cardBuffKey; }
        }
        public Deck.Card.CardBuff.LifeType lifeType
        {
            [Rva(0x11071c0)] get { return _lifeType; }
        }
        public bool isRatio
        {
            [Rva(0x1107160)] get { return _isRatio; }
        }
        public bool filterIsInHand
        {
            [Rva(0x1107100)] get { return _filterIsInHand; }
        }
        public bool useCardBuffKey
        {
            [Rva(0x1107220)] get { return _useCardBuffKey; }
        }
        [Rva(0x1106e90)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { return true; }
        [Rva(0x1106cc0)] public void DoCreateCardBuff(Buff sourceBuff, Blackboard blackboard, Deck.Card card) { if(_filterIsInHand && !card.isInHand)return;if(_enableMaxStackCount){if(string.IsNullOrEmpty(sourceBuff.overrideKey)||sourceBuff.blackboard==null)return;if(sourceBuff.blackboard.GetIntOrDefault("max_stack_cnt",1,false)<=card.GetCardBuffStackCount(sourceBuff.overrideKey))return;}BattleController.instance.CreateCardBuffWithBlackboard(sourceBuff,blackboard,card,_lifeType,_isRatio,_useCardBuffKey?_cardBuffKey:null); }
        [Rva(0x1106f20)] public string _FetchSourceSkinId(Deck.Card source) { throw new NoImpl(0x1106f20); }
        [Rva(0x1106fe0)] public BaseCreateCardBuff() { throw new NoImpl(0x1106fe0); }
    }
}
