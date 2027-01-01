using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public abstract partial class AbstractEffectEmitter : AbilityStandard.Behaviour, IEffectSource
{
    public abstract void GatherEffects(List<string> effects);
    [Rva(0x1065710)] [Visual] public AbstractEffectEmitter() { }
}
