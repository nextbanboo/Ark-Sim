using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class OnFinishEmitter : Effect.Behaviour, IEffectSource, IHookEffectBehaviour
{
    public string[] _effects;
    public bool _useFaceVector;
    public bool _useEffectPosition;

    [Rva(0x12bda90)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12bd9f0)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12bd990)] [Visual] public void ChangeEffectsExt(string ext) { }
    [Rva(0x12bde50)] [Visual] public OnFinishEmitter() { }
}
