using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// Nested class added in the second skeleton revision

partial class BattleController
{
    public sealed partial class __c__DisplayClass204_0
    {
        public Action<Deck.Card[]> action;

        [Rva(0x52acc0)] public __c__DisplayClass204_0() { }
        [Rva(0x6d3b80)] public void _ForeachCard_b__0(Deck deck) { action(deck.cards); }
    }

    public sealed partial class __c__DisplayClass453_0
    {
        public Action<Entity> callback;

        [Rva(0x52acc0)] public __c__DisplayClass453_0() { }
        [Rva(0x6d3c60)] public void _TrigOrQueueFixedEntityEvent_b__0(IPtrObject obj) { var entity = obj as Entity; if (entity != null) callback(entity); }
    }
}
