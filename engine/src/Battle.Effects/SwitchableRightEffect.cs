using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class SwitchableRightEffect : Effect.Behaviour, IEffectSource, IHookEffectBehaviour
{
    public string _rightEffect;
    public bool _onlyCheckOnPlay;
    public bool _reverseLeftRight;
    public ReactivationMode _reactivationMode;
    public ObjectPtr<Effect> m_rightEffect;
    public bool m_cachedIsRight;

    [Rva(0x12d2e60)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12d2cd0)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12d2d70)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12d2ed0)] [Visual] public void Update() { }
    [Rva(0x12d30f0)] [Visual] public void _UpdateFace(bool force) { }
    [Rva(0x12d2f50)] [Visual] public void _SetPaused(Effect target, bool paused) { }
    [Rva(0x12d2c70)] [Visual] public void ChangeEffectsExt(string ext) { }
    [Rva(0x12d33c0)] [Visual] public SwitchableRightEffect() { }

    public enum ReactivationMode
    {
        RESUME = 0,
        RESTART = 1,
    }
}
