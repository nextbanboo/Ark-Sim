using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateDeckCardBuffsWithSelectOrderList : BaseCreateCardBuff, IBuffSource
    {
        public bool _createCardBuff;
        public bool _createDeckBuff;
        public DeckBuff _deckBuff;
        public ActionTargetType _actionSource;
        public List<CardUtil.SelectOrderSelector> _selectors;
        public bool _useTokenAsSouurceCard;

        public override SourceType allowedSource
        {
            [Rva(0x1110430)] get { return SourceType.ALL; }
        }
        [Rva(0x110fd10)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var buff = snapshot.buff;
        if (buff == null) return false;
        var unit = GetActionTarget(ref snapshot, _actionSource) as Character;
        if (unit == null) return false;
        var deck = BattleController.instance.GetDeck(unit.playerSide);
        var card = deck.FindCard(_useTokenAsSouurceCard ? unit.tokenOrHostUid : unit.cardUid);
        if (card == null) return false;
        using var pool = GenericListPool<Deck.Card>.Get(out var cards);
        int count = blackboard.GetIntOrDefault("cnt", 0, false);
        CardUtil.CollectBySelectOrderSelectorList(ref cards, unit.playerSide, _selectors, card, count);
        if (_createDeckBuff)
        {
            _deckBuff.skinId = card.data?.skinData?.skinId;
            foreach (var selected in cards) BattleController.instance.AddDeckBuff(selected, _deckBuff, blackboard);
        }
        if (_createCardBuff) foreach (var selected in cards) DoCreateCardBuff(buff, blackboard, selected);
        return cards.Count > 0;
    }
        [Rva(0x11102d0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11102d0); }
        [Rva(0x1110380)] public CreateDeckCardBuffsWithSelectOrderList() { throw new NoImpl(0x1110380); }
    }
}
