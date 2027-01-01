using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

// 骨架第二版补的嵌套类

partial class Deck
{
    partial class DeckManagedCardBuffController
    {
        public enum ManageType
        {
            ALL_THE_TIME = 0,
            COMBO_DRAW = 1,
        }
    }
}
