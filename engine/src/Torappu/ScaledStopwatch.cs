using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct ScaledStopwatch
{
    public const double TICKS_PER_SECOND = 1000d;
    public int m_lastTick;
    public double m_accumulateTick;

    [Rva(0x6a89aa0)] public void Reset() { throw new NoImpl(0x6a89aa0); }
    [Rva(0x6a89a60)] public void ResetWithSeconds(double initTotalSeconds) { throw new NoImpl(0x6a89a60); }
    [Rva(0x6a89a20)] public static ScaledStopwatch Create(double initTotalSecs) { throw new NoImpl(0x6a89a20); }
    [Rva(0x6a89ae0)] public double Tick(float timeScale) { throw new NoImpl(0x6a89ae0); }
    [Rva(0x6a89ac0)] public float TickWithSeconds(float timeScale) { throw new NoImpl(0x6a89ac0); }
    [Rva(0x6a89b70)] public float TotalSeconds() { throw new NoImpl(0x6a89b70); }
    [Rva(0x2b473c0)] public double TotalMilliSeconds() { throw new NoImpl(0x2b473c0); }
}
