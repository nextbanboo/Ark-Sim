using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PeriodicTicker : IPeriodicTicker
{
    public int m_tickPeriod;
    public int m_tickCount;

    public bool isReady
    {
        [Rva(0x1bb0b20)] get { return m_tickCount == 0; }
    }
    [Rva(0x1e4a650)] public PeriodicTicker(int period, bool waitFirstPeriod) { m_tickPeriod = period; m_tickCount = waitFirstPeriod ? period : 0; }
    [Rva(0x1e4a5f0)] public void Reset(bool waitFirstPeriod) { m_tickCount = waitFirstPeriod ? m_tickPeriod : 0; }
    [Rva(0x1e4a620)] public void Reset(int newPeriod, bool waitFirstPeriod) { m_tickPeriod=newPeriod; m_tickCount=waitFirstPeriod ? newPeriod : 0; }
    [Rva(0x1e4a630)] public bool Tick() { if (m_tickCount > 0) --m_tickCount; return m_tickCount == 0; }
    [Rva(0x1e4a5d0)] public bool Next() { if (m_tickCount != 0) return false; m_tickCount = m_tickPeriod; return true; }
    protected PeriodicTicker() { } // Placeholder: for subclasses and for loading snapshots
}
