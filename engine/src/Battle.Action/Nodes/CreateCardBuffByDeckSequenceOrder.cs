using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffByDeckSequenceOrder : BaseCreateCardBuff
    {
        public CardUtil.SelectOrderMask _selectOrder;
        public DeckSelector _deckSelector;
        public int _count;
        public bool _useTokenAsSourceCard;

        public override SourceType allowedSource
        {
            [Rva(0x110bb60)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110b660)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110b660); }
        [Rva(0x110bab0)] public CreateCardBuffByDeckSequenceOrder() { throw new NoImpl(0x110bab0); }
    }
}
