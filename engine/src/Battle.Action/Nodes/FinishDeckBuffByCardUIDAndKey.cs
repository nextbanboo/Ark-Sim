using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class FinishDeckBuffByCardUIDAndKey : ActionNode
    {
        public string _blackBoardKey;
        public string _deckBuffKey;
        public DeckBuff _deckBuff;
        public bool _readUIDFromInt;

        public override SourceType allowedSource
        {
            [Rva(0x1177c70)] get { return SourceType.ALL; }
        }
        [Rva(0x1177980)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1177980); }
        [Rva(0x1177c10)] public FinishDeckBuffByCardUIDAndKey() { throw new NoImpl(0x1177c10); }
    }
}
