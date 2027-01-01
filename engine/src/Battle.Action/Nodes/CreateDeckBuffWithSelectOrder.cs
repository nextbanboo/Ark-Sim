using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateDeckBuffWithSelectOrder : ActionNode, IBuffSource
    {
        public DeckBuff _deckBuff;
        public ActionTargetType _actionSource;
        public DeckSelector _deckSelector;
        public CardUtil.SelectOrderMask _selectOrder;
        public bool _useTokenAsSouurceCard;

        public override SourceType allowedSource
        {
            [Rva(0x1171b00)] get { return SourceType.ALL; }
        }
        [Rva(0x1171590)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) {
        var unit = GetActionTarget(ref snapshot, _actionSource) as Character;
        if (unit == null) return false;
        var deck = BattleController.instance.GetDeck(unit.playerSide);
        var card = deck.FindCard(_useTokenAsSouurceCard ? unit.tokenOrHostUid : unit.cardUid);
        if (card == null) return false;
        using var pool = GenericListPool<Deck.Card>.Get(out var cards);
        int count = blackboard.GetIntOrDefault("cnt", 0, false);
        CardUtil.CollectBySelectOrder(ref cards, count, unit.playerSide, _selectOrder, _deckSelector, card);
        foreach (var selected in cards) BattleController.instance.AddDeckBuff(selected, _deckBuff, blackboard);
        return cards.Count > 0;
    }
        [Rva(0x11719f0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11719f0); }
        [Rva(0x1171a90)] public CreateDeckBuffWithSelectOrder() { throw new NoImpl(0x1171a90); }
    }
}
