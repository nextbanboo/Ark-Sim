using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class YuS3EffectBehaviour : Effect.Behaviour, IEffectSource, IHookEffectBehaviour
{
    public string _effectEachGrid;
    public bool m_inited;
    public List<ObjectPtr<Effect>> m_effects;

    [Rva(0x12d9110)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12d8f30)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12d8ea0)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12d8dd0)] [Visual] public void ChangeEffectsExt(string ext) { }
    [Rva(0x12d96e0)] [Visual] public string _ReplaceEffectName(string effectName, string ext) { return default; }
    [Rva(0x12d9780)] [Visual] public YuS3EffectBehaviour() { }
}
