using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateDeckBuffWithDeckSelector : ActionNode, IBuffSource
    {
        public DeckBuff _deckBuff;
        public ActionTargetType _actionSource;
        public DeckSelector _deckSelector;

        public override SourceType allowedSource
        {
            [Rva(0x1171530)] get { return SourceType.ALL; }
        }
        [Rva(0x1170ed0)] public override bool Execute(Blackboard blackboard, SourceType sourceType, ref Context.Snapshot snapshot) { throw new NoImpl(0x1170ed0); }
        [Rva(0x1171360)] public void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x1171360); }
        [Rva(0x1171400)] public string _FetchSourceSkinId(Character source) { throw new NoImpl(0x1171400); }
        [Rva(0x11714c0)] public CreateDeckBuffWithDeckSelector() { throw new NoImpl(0x11714c0); }
    }
}
