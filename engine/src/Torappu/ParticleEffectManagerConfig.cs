using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ParticleEffectManagerConfig
{
    public bool forceUseLowDetailFx;
    public float effectPositionThreshold;
    public int effectPositionMaxCount;
    public const float EFFECT_POSITION_THRESHOLD = 1f;
    public const int EFFECT_POSITION_MAX_COUNT = 3;

    [Rva(0x1ada240)] public ParticleEffectManagerConfig() { throw new NoImpl(0x1ada240); }
}
