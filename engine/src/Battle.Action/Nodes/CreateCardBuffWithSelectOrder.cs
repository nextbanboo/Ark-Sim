using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateCardBuffWithSelectOrder : BaseCreateCardBuff
    {
        public CardUtil.SelectOrderMask _selectOrder;
        public bool _useTokenAsSouurceCard;
        public DeckSelector _deckSelector;
        public ActionTargetType _sourceType;
        public int _count;
        public bool _emitPredefinedLocationReached;

        public override SourceType allowedSource
        {
            [Rva(0x110f430)] get { return SourceType.FROM_BUFF; }
        }
        [Rva(0x110ed40)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x110ed40); }
        [Rva(0x110f380)] public CreateCardBuffWithSelectOrder() { throw new NoImpl(0x110f380); }
    }
}
