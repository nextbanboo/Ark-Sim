using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class FlyToPredefinedLocation : Effect.Behaviour
{
    public PredefinedLocation _location;
    public float _duration;
    public DG.Tweening.Ease _easeType;
    public bool _isIndependentUpdate;
    public bool _inversStartEnd;
    public bool _ignorePlayerSide;
    public DG.Tweening.Tween m_tween;

    [Rva(0x12b2900)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12b2cb0)] [Visual] public override void OnRecycle() { base.OnRecycle(); }
    [Rva(0x12b2e10)] [Visual] public FlyToPredefinedLocation() { }
    [Rva(0x12b2de0)] [Visual] public void _OnPlay_b__7_0() { }
    [Rva(0x12b2de0)] [Visual] public void _OnPlay_b__7_1() { }
}
