using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ConstructPageMsg
{
    public List<EventFromPage> eventsFromPage;
    public EventPool<EventFromScene> eventsFromScene;

    [Rva(0x708db0)] public void Trigger(EventFromPage @event) { throw new NoImpl(0x708db0); }
    [Rva(0x708d50)] public void Trigger(EventFromScene @event) { throw new NoImpl(0x708d50); }
    [Rva(0x708eb0)] public ConstructPageMsg() { throw new NoImpl(0x708eb0); }

    public enum EventFromPage
    {
        NONE = 0,
        REPAIR_ALL_CONFIRMED = 1,
        RESET_MAP_CONFIRMED = 2,
        SAVE_MAP_CONFIRMED = 3,
        LEAVE_PAGE_CANCELED = 4,
        BEFORE_SAVE_MAP = 5,
        PAGE_RESUME = 6,
        PAGE_STOP = 7,
    }

    public enum EventFromScene
    {
        SAVE_CLICKED = 0,
        RESET_CLICKED = 1,
        TO_CRAFT_CLICKED = 2,
        LEAVE_PAGE_CLICKED = 3,
    }
}
