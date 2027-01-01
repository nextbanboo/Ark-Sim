using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HalfIdleBattleData
{
    [Rva(0x246de10)] public HalfIdleBattleData() { throw new NoImpl(0x246de10); }

    public enum HalfIdleBattleEvent
    {
        ON_HALF_IDLE_EQUIP_DIRTY = 0,
        ON_HALF_IDLE_CARD_LIST_DIRTY = 1,
        ON_HALF_IDLE_GAIN_CARD = 2,
    }
}
