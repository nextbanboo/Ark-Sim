using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PrecisePeriodicTimer : PeriodicTimer
{
    public override bool isReady
    {
        [Rva(0x1e4bb90)] get { return MathUtil.LE(m_remainingTime, (FP)0); }
    }
    [Rva(0x1e4bae0)] public PrecisePeriodicTimer() { return; }
    [Rva(0x1e4ae30)] public PrecisePeriodicTimer(FP periodTime) { m_periodTime=periodTime; m_remainingTime=0; }
    [Rva(0x1e4ba40)] public override bool Update(FP deltaTime) { m_remainingTime-=deltaTime; return isReady; }
    [Rva(0x1e4b870)] public override bool Next() { if (!isReady) return false; m_remainingTime+=m_periodTime; return true; }
    [Rva(0x1e4b920)] public int UpdateMultiple(FP deltaTime) { m_remainingTime-=deltaTime; if (!isReady) return 0; return Math.Max(0,MathUtil.FloorToInt(-m_remainingTime/m_periodTime))+1; }
    [Rva(0x1e4b7a0)] public bool NextMultiple(int count) { if (!isReady) return false; m_remainingTime += m_periodTime*(FP)count;return true; }
}
