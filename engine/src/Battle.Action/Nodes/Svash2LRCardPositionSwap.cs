using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class Svash2LRCardPositionSwap : ActionNode, IBuffSource
    {
        public DeckSelector _selector;
        public DeckSelector _rightSelector;
        public string _countKey;
        public ActionTargetType _sourceType;
        public DeckBuff _deckBuff;
        public string _minCostReduceKey;
        public bool _emitPredefinedLocationReached;

        public override SourceType allowedSource
        {
            [Rva(0x111a650)] get { return SourceType.ALL; }
        }
        [Rva(0x11196e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { var c=GetActionTarget(ref snapshot,_sourceType) as Character;if(c==null)return false;int n=blackboard.GetIntOrDefault(_countKey,1,false);if(n<1)return false;var k=HGString.Format("{0}#{1}",_deckBuff.buff.buffKey,HGString.UInt2Str(c.cardUid));return _SwapCardByCount(c.playerSide,n,_deckBuff,blackboard,k); }
        [Rva(0x1119940)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1119940); }
        [Rva(0x111a0b0)] public bool _SwapCardByCount(PlayerSide side, int cnt, DeckBuff deckbuff, Blackboard blackboard, string buffKey) {
            var battle = BattleController.instance;
            var deck = battle.GetDeck(side);
            if (!deck.AllowOverrideRawCost()) return false;
            var costs = new ListDict<uint, int>();
            GenerateCostDic(cnt, deck, ref _selector, ref _rightSelector, ref costs);
            if (costs.Count == 0) return false;
            var overrides = new Deck.DeckRawCostOverrideData
            {
                overrideCardUidSourceCost = costs,
                minCost = blackboard.GetIntOrDefault(_minCostReduceKey, -1, false)
            };
            deck.AddRawCostOverrider(buffKey, overrides);
            foreach (var entry in costs)
                deck.FindCard(entry.Key).AddDeckBuffWithKey(deckbuff, blackboard, buffKey);
            battle.SortDeckRuntime(deck.playerSide, null);
            deck.OnCardListChanged(null);
            if (_emitPredefinedLocationReached)
            {
                foreach (var entry in costs) battle.OnPredefinedLocationReached(entry.Key);
            }
            return costs.Count > 0;
        }
        [Rva(0x11199e0)] public static void GenerateCostDic(int cnt, Deck deck, ref DeckSelector defaultSelector, ref DeckSelector rightSelector, ref ListDict<uint, int> ret) {
        var list = deck.cards;
        ret.Clear();
        using var pooled = GenericListPool<Deck.Card>.Get(out var cards);
        for (int i = 0; i < CollectionExtensions.SafeCount(list); i++)
            if (list[i] != null && defaultSelector.Verify(list[i], null)) cards.Add(list[i]);
        if (cards.Count < 2) return;
        int right = cards.Count - 1;
        for (int i = 0; i < cnt; i++)
        {
            while (right > i && !rightSelector.Verify(cards[right], null)) right--;
            if (right <= i) break;
            ret[cards[i].uniqueId] = cards[right].rawCostData;
            ret[cards[right].uniqueId] = cards[i].rawCostData;
            if (ret.Count == cnt * 2) return;
        }
        right = cards.Count - 1;
        for (int i = 0; i < cnt; i++)
        {
            if (ret.ContainsKey(cards[i].uniqueId)) continue;
            while (right > i && ret.ContainsKey(cards[right].uniqueId)) right--;
            if (right <= i) return;
            ret[cards[i].uniqueId] = cards[right].rawCostData;
            ret[cards[right].uniqueId] = cards[i].rawCostData;
            if (ret.Count == cnt * 2) return;
        }
    }
        [Rva(0x111a590)] public Svash2LRCardPositionSwap() { throw new NoImpl(0x111a590); }
    }
}
