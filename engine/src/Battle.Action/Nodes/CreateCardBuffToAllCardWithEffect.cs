using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffToAllCardWithEffect : BaseCreateCardBuff
    {
        public string _cardBuffEffectPlugin;
        public Deck.Card.State _manuallyChangeCardState;
        public bool _onlyToTarget;
        public ActionTargetType _targetType;

        public override SourceType allowedSource
        {
            [Rva(0x110dd80)] get { return SourceType.ALL; }
        }
        public bool isTimeLimited
        {
            [Rva(0x110dde0)] get { return _lifeType == Deck.Card.CardBuff.LifeType.LIMITED; }
        }
        [Rva(0x110d910)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110d910); }
        [Rva(0x110dce0)] public CreateCardBuffToAllCardWithEffect() { throw new NoImpl(0x110dce0); }
    }
}
