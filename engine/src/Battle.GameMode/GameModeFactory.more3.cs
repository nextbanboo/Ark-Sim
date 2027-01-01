using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle.GameMode;

// 骨架第二版补的嵌套类

partial class GameModeFactory
{
    partial class DefaultGameMode
    {
        public sealed partial class __c
        {
            public static __c __9;
            public static Comparison<Deck.Card> __9__74_0;

            static __c() { } // .cctor 0xd1a8d0：静态数据从原版内存导入
            [Rva(0x52acc0)] public __c() { }
            [Rva(0xd1a5d0)] public int _SortDeck_b__74_0(Deck.Card lhs, Deck.Card rhs) { throw new NoImpl(0xd1a5d0); }
        }
    }
}
