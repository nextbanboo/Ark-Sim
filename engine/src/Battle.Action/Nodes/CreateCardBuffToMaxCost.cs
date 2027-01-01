using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffToMaxCost : BaseCreateCardBuff
    {
        public string _excludeCardBuffKey;
        public string _cardBuffEffectPlugin;
        public Deck.Card.State _manuallyChangeCardState;
        public string _playAudio;

        public override SourceType allowedSource
        {
            [Rva(0x11b1ef0)] get { return SourceType.ALL; }
        }
        public bool isTimeLimited
        {
            [Rva(0x11b1f50)] get { throw new NoImpl(0x11b1f50); }
        }
        [Rva(0x11b1dd0)] public bool _ExcludeCard(Deck.Card card) { throw new NoImpl(0x11b1dd0); }
        [Rva(0x11b1960)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x11b1960); }
        [Rva(0x11b1e90)] public CreateCardBuffToMaxCost() { throw new NoImpl(0x11b1e90); }
    }
}
