using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct EffectReplacePair
{
    public string fromEffect;
    public string toEffect;

    [Rva(0x71f160)] public override string ToString() { throw new NoImpl(0x71f160); }
}
