using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct BuffConfig
{
    public BuffTemplate template;
    public BuffData data;

    [Rva(0xb5a870)] public string GetEffectKey() { return string.IsNullOrEmpty(data.overrideEffectKey) ? template.effectKey : data.overrideEffectKey; }
    [Rva(0xb5a8c0)] public BuffData.OnEventPriority GetOnEventPriority() { return data.overrideOnEventPriority ? data.onEventPriority : template.onEventPriority; }
}
