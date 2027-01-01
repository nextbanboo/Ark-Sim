using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class PeriodicTickerNoUpdateNeeded : IPeriodicTicker
{
    public uint m_tickPeriod;
    public uint m_nextReadyFrame;

    public bool isReady
    {
        [Rva(0x95c140)] get { return m_nextReadyFrame <= BattleController.fixedFrameCnt; }
    }
    public int remainingTick
    {
        [Rva(0x95c220)] get { if (m_nextReadyFrame <= BattleController.fixedFrameCnt) return 0; return (int)(m_nextReadyFrame - BattleController.fixedFrameCnt); }
    }
    [Rva(0x95c190)] public PeriodicTickerNoUpdateNeeded(int period, bool waitFirstPeriod) { m_tickPeriod = (uint)period; m_nextReadyFrame = waitFirstPeriod ? BattleController.fixedFrameCnt + m_tickPeriod : 0; }
    [Rva(0x95c050)] public void Reset(bool waitFirstPeriod) { m_nextReadyFrame = waitFirstPeriod ? BattleController.fixedFrameCnt + m_tickPeriod : 0; }
    [Rva(0x95c0c0)] public void Reset(int newPeriod, bool waitFirstPeriod) { m_tickPeriod = (uint)newPeriod; m_nextReadyFrame = waitFirstPeriod ? BattleController.fixedFrameCnt + m_tickPeriod : 0; }
    [Rva(0x95bfb0)] public bool Next() { if (BattleController.fixedFrameCnt < m_nextReadyFrame) return false; m_nextReadyFrame = BattleController.fixedFrameCnt + m_tickPeriod; return true; }
    [Rva(0x95c140)] public bool Tick() { return m_nextReadyFrame <= BattleController.fixedFrameCnt; }
    protected PeriodicTickerNoUpdateNeeded() { } // Placeholder: for subclasses and for loading snapshots
}
