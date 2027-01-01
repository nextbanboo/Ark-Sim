using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuffTemplateDBData
{
    public string templateKey;
    public string effectKey;
    public BuffData.OnEventPriority onEventPriority;
    public Dictionary<Torappu.Battle.Buff.Event, ActionNodeArray> eventToActions;

    [Rva(0x2464870)] public override string ToString() { throw new NoImpl(0x2464870); }
    [Rva(0x24648d0)] public BuffTemplateDBData() { throw new NoImpl(0x24648d0); }
}
