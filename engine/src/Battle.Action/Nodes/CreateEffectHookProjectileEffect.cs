using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Action;

public static partial class Nodes
{
    public partial class CreateEffectHookProjectileEffect : CreateEffect
    {
        [Rva(0x115a690)] public override string TryHookEffect(ref Context.Snapshot snapshot, string originalEffect) { throw new NoImpl(0x115a690); }
        [Rva(0x115a7f0)] public CreateEffectHookProjectileEffect() { throw new NoImpl(0x115a7f0); }
    }
}
