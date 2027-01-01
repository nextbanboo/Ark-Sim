using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class Svash2FlyToPredefinedTokenCard : Effect.Behaviour
{
    public PredefinedLocation _location;
    public float _duration;
    public DG.Tweening.Ease _easeType;
    public float _endScale;
    public Vector3 _upwards;
    public DG.Tweening.Tween m_tween;
    public bool m_inited;

    [Rva(0x12cbfa0)] [Visual] public void Update() { }
    [Rva(0x12cbe60)] [Visual] public override void OnRecycle() { base.OnRecycle(); }
    [Rva(0x12cc000)] [Visual] public void _InitIfNot() { }
    [Rva(0x12cc480)] [Visual] public Svash2FlyToPredefinedTokenCard() { }
}
