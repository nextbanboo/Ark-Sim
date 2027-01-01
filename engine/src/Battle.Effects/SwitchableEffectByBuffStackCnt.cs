using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class SwitchableEffectByBuffStackCnt : Effect.Behaviour, IEffectSource, IHookEffectBehaviour
{
    public string _buffKey;
    public string _effect;
    public int _stackCnt;
    public CompareType _compareType;
    public float _updateInterval;
    public bool _updateOnPlay;
    public bool _onlyUpdateOnPlay;
    public float m_updateInterval;
    public ObjectPtr<Effect> m_stackEffect;

    [Rva(0x12cfc90)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12cfad0)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12cfb70)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12cfd10)] [Visual] public void Update() { }
    [Rva(0x12cfea0)] [Visual] public void _UpdateEffectWithBuffCnt() { }
    [Rva(0x12cfdc0)] [Visual] public void _FinishStackEffect() { }
    [Rva(0x12cfa70)] [Visual] public void ChangeEffectsExt(string ext) { }
    [Rva(0x12d01b0)] [Visual] public SwitchableEffectByBuffStackCnt() { }
}
