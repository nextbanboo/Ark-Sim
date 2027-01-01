using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class SwitchableMultiEffectByBuffStackCnt : Effect.Behaviour, IEffectSource
{
    public const int ORIGINAL_IDX = -1;
    public const int UNINITIALIZED_IDX = -2147483648;
    public string _buffKey;
    public List<EffectData> _effects;
    public string _switchEffect;
    public bool _playSwitchEffectOnInit;
    public float _updateInterval;
    public bool _updateOnPlay;
    public bool _onlyUpdateOnPlay;
    public float m_updateInterval;
    public Dictionary<int, ObjectPtr<Effect>> m_stackEffects;
    public int m_currentIdx;

    [Rva(0x12d1e90)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12d1c70)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12d1e20)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12d1fd0)] [Visual] public void _FinishStackEffect() { }
    [Rva(0x12d1f20)] [Visual] public void Update() { }
    [Rva(0x12d2370)] [Visual] public void _UpdateEffectWithBuffStackCnt() { }
    [Rva(0x12d2220)] [Visual] public void _TryPlaySwitchEffect(Entity owner, int validIdx) { }
    [Rva(0x12d2bf0)] [Visual] public SwitchableMultiEffectByBuffStackCnt() { }

    public partial class EffectData
    {
        public string effect;
        public int stackCnt;
        public CompareType compareType;

        [Rva(0x52acc0)] [Visual] public EffectData() { }
    }
}
