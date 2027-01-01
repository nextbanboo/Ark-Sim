using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class SailBoatEdgeEffect : Effect.Behaviour
{
    public float _maxDistance;
    public Renderer[] m_renderers;
    public MaterialPropertyBlock m_propertyBlock;
    public int m_colorId;
    public float m_lastAlpha;
    public Color m_baseColor;
    public bool m_inited;
    public float m_distFac;
    public const float DELTA_A_ON_FINISHED = 0.0399999991f;

    [Rva(0x12cae70)] [Visual] public override void Init(Effect effect) { base.Init(effect); }
    [Rva(0x12cafe0)] [Visual] public void UpdateEdgeShow(float dist) { }
    [Rva(0x12caf60)] [Visual] public override void OnRecycle() { base.OnRecycle(); }
    [Rva(0x12cb1f0)] [Visual] public void Update() { }
    [Rva(0x12caef0)] [Visual] public override void OnPlay() { base.OnPlay(); }
    [Rva(0x12cb360)] [Visual] public void _InitIfNot() { }
    [Rva(0x12cb5f0)] [Visual] public SailBoatEdgeEffect() { }
}
