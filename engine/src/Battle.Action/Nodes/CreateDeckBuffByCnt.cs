using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateDeckBuffByCnt : ActionNode, IBuffSource
    {
        public DeckBuff _deckBuff;
        public bool _filterIsInHand;
        public bool _exceptTokenAndTrap;
        public bool _onlyTokenAndTrap;
        public bool _excludeTarget;
        public bool _onlyToTarget;
        public ActionTargetType _target;
        public int _cnt;
        public bool _reverseOrdert;
        public List<Deck.Card> m_cards;

        public override SourceType allowedSource
        {
            [Rva(0x1170e70)] get { return SourceType.ALL; }
        }
        [Rva(0x11706a0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11706a0); }
        [Rva(0x1170ab0)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1170ab0); }
        [Rva(0x1170b50)] public void _CollectCard(Deck.Card[] cards, Character targetCanbeNull) { throw new NoImpl(0x1170b50); }
        [Rva(0x1170db0)] public CreateDeckBuffByCnt() { throw new NoImpl(0x1170db0); }
    }
}
