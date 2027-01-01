using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class RandomEmitter : Effect.Behaviour, IEffectSource, IHookEffectBehaviour
{
    public int _count;
    public string _effect;
    public float _preDelay;
    public float _delayPerEffect;
    public Vector3 _randomRangeFrom;
    public Vector3 _randomRangeTo;

    [Rva(0x12c48a0)] [Visual] public override void OnPlay() { }
    [Rva(0x12c4800)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12c49c0)] [Visual] public IEnumerator _DoEmit() { return default; }
    [Rva(0x12c47a0)] [Visual] public void ChangeEffectsExt(string ext) { }
    [Rva(0x12c4a70)] [Visual] public RandomEmitter() { }
}
