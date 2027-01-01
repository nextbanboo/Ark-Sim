using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IEffectSource
{
    void GatherEffects(List<string> effects);
}
