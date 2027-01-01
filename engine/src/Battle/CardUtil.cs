using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public static partial class CardUtil
{
    [Rva(0x6faeb0)] public static void CollectBySelectOrderSelectorList(ref List<Deck.Card> resultCards, PlayerSide side, List<SelectOrderSelector> selectors, Deck.Card sourceCard, int targetCnt) { if(selectors==null || selectors.Count==0)return;foreach(var s in selectors){CollectBySelectOrderSelector(ref resultCards,side,s,sourceCard);if(resultCards.Count>targetCnt){resultCards.RemoveRange(targetCnt,resultCards.Count-targetCnt);return;}} }
    [Rva(0x6fb0b0)] public static void CollectBySelectOrderSelector(ref List<Deck.Card> resultCards, PlayerSide side, SelectOrderSelector selector, Deck.Card sourceCard) {
        var cards = BattleController.instance.GetDeck(side).m_cards;
        using (GenericListPool<Deck.Card>.Get(out var candidates))
        {
            for (int i = 0; i < Torappu.CollectionExtensions.SafeCount(cards); i++)
            {
                var candidate = cards[i];
                if (selector.deckSelector.Verify(candidate, sourceCard) || (sourceCard.isShowInCardList && candidate == sourceCard))
                    candidates.Add(candidate);
            }
            int count = candidates.Count;
            for (int i = 0; i < candidates.Count; ++i)
            {
                var order = new OrderParam { cnt = 1, sourceCard = sourceCard };
                if (_IsInOrderMask(count, order, selector.selectOrder, i, candidates))
                    resultCards.Add(candidates[i]);
            }
        }
    }
    [Rva(0x6fb420)] public static void CollectBySelectOrder(ref List<Deck.Card> resultCards, int selectCount, PlayerSide side, SelectOrderMask selectOrderMask, DeckSelector selector, Deck.Card sourceCard) {
        var cards = BattleController.instance.GetDeck(side).m_cards;
        using (GenericListPool<Deck.Card>.Get(out var candidates))
        {
            for (int i = 0; i < Torappu.CollectionExtensions.SafeCount(cards); i++)
            {
                var candidate = cards[i];
                if (selector.Verify(candidate, sourceCard) || (sourceCard.isShowInCardList && candidate == sourceCard))
                    candidates.Add(candidate);
            }
            int count = candidates.Count;
            for (int i = 0; i < candidates.Count; ++i)
            {
                var order = new OrderParam { cnt = selectCount, sourceCard = sourceCard };
                if (_IsInOrderMask(count, order, selectOrderMask, i, candidates))
                    resultCards.Add(candidates[i]);
            }
        }
    }
    [Rva(0x6facb0)] public static void CollectByDeckSelector(ref List<Deck.Card> cards, Deck.Card sourceCard, DeckSelector selector) { throw new NoImpl(0x6facb0); }
    [Rva(0x6fb980)] public static bool _IsInOrder(int maxCnt, OrderParam param, SelectOrder selectOrder, int currentIndex, List<Deck.Card> cards) { int source=param.sourceCard!=null?cards.IndexOf(param.sourceCard):-1;switch(selectOrder){case SelectOrder.FROM_LEFT:return currentIndex<param.cnt;case SelectOrder.MIDDLE:int start=Math.Max(0,maxCnt-param.cnt)/2;return currentIndex>=start && currentIndex<Math.Min(start+param.cnt,maxCnt);case SelectOrder.FROM_RIGHT:return currentIndex>maxCnt-param.cnt-1;case SelectOrder.NEXT_TO_RIGHT:return source>=0 && currentIndex<=source+param.cnt && currentIndex>source;case SelectOrder.NEXT_TO_LEFT:return source>=0 && currentIndex>=source-param.cnt && currentIndex<source;default:return false;} }
    [Rva(0x6fb800)] public static bool _IsInOrderMask(int maxCnt, OrderParam param, SelectOrderMask selectOrderMask, int currentIndex, List<Deck.Card> cards) { for(int i=0;i<(int)SelectOrder.ENUM;i++)if((((int)selectOrderMask>>i)&1)!=0 && _IsInOrder(maxCnt,param,(SelectOrder)i,currentIndex,cards))return true;return false; }

    public partial class SelectOrderSelector
    {
        public SelectOrderMask selectOrder;
        public DeckSelector deckSelector;

        [Rva(0x52acc0)] public SelectOrderSelector() { }
    }

    public enum SelectOrder
    {
        NONE = 0,
        FROM_LEFT = 1,
        MIDDLE = 2,
        FROM_RIGHT = 3,
        NEXT_TO_RIGHT = 4,
        NEXT_TO_LEFT = 5,
        ENUM = 6,
    }

    public enum SelectOrderMask
    {
        NONE = 0,
        FROM_LEFT = 2,
        MIDDLE = 4,
        FROM_RIGHT = 8,
        NEXT_TO_RIGHT = 16,
        NEXT_TO_LEFT = 32,
        NEXT_TO = 48,
        FROM_LEFT_OR_RIGHT = 10,
    }

    public partial struct OrderParam
    {
        public int cnt;
        public Deck.Card sourceCard;

    }
}
