using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class LegionModeOnlyCreateCardBuffToOneCardByCost : BaseCreateCardBuff, IBuffSource
    {
        public LegionCardLibraryType _cardLibraryType;
        public bool _filterMinCost;
        public bool _createDeckBuff;
        public DeckBuff _deckBuff;

        public Torappu.Battle.GameMode.GameModeFactory.LegionGameMode legionMode
        {
            [Rva(0x11a5b10)] get { throw new NoImpl(0x11a5b10); }
        }
        public override SourceType allowedSource
        {
            [Rva(0x11a5ab0)] get { return SourceType.ALL; }
        }
        [Rva(0x11a59b0)] public bool _CheckInCardLibrary(Deck.Card card) { throw new NoImpl(0x11a59b0); }
        [Rva(0x11a55e0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11a55e0); }
        [Rva(0x11a5910)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x11a5910); }
        [Rva(0x11a5a50)] public LegionModeOnlyCreateCardBuffToOneCardByCost() { throw new NoImpl(0x11a5a50); }
    }
}
