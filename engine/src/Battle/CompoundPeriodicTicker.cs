using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CompoundPeriodicTicker : IPeriodicTicker
{
    public PeriodicTicker m_tranditionalFindTargetTicker;
    public PeriodicTickerNoUpdateNeeded m_deterministicFindTargetTicker;
    public IPeriodicTicker m_findTargetTicker;
    public int m_cachedPeriod;

    public bool isReady
    {
        [Rva(0x94d500)] get
        {
            if (m_findTargetTicker is PeriodicTickerNoUpdateNeeded ticker)
                return BattleController.fixedFrameCnt >= ticker.m_nextReadyFrame;
            return m_findTargetTicker.isReady;
        }
    }
    [Rva(0x94d440)] public CompoundPeriodicTicker(int period, bool waitFirstPeriod) { throw new NoImpl(0x94d440); }
    [Rva(0x94d3e0)] public CompoundPeriodicTicker(int period, bool isDeterministic, bool waitFirstPeriod) { throw new NoImpl(0x94d3e0); }
    [Rva(0x94d020)] public void Reset(bool waitFirstPeriod) { throw new NoImpl(0x94d020); }
    [Rva(0x94cd10)] public void Reset(int period, bool waitFirstPeriod) { throw new NoImpl(0x94cd10); }
    [Rva(0x94d060)] public void Reset(bool isDeterministic, int period, bool waitFirstPeriod) { throw new NoImpl(0x94d060); }
    [Rva(0x94cea0)] public void Reset(bool isDeterministic, bool waitFirstPeriod)
    {
        _InitIfNot(isDeterministic, waitFirstPeriod);
        if (m_findTargetTicker is PeriodicTickerNoUpdateNeeded ticker)
            ticker.m_nextReadyFrame = waitFirstPeriod ? BattleController.fixedFrameCnt + ticker.m_tickPeriod : 0;
        else
            m_findTargetTicker.Reset(waitFirstPeriod);
    }
    [Rva(0x94d1e0)] public bool Tick()
    {
        if (m_findTargetTicker is PeriodicTickerNoUpdateNeeded ticker)
            return BattleController.fixedFrameCnt >= ticker.m_nextReadyFrame;
        return m_findTargetTicker.Tick();
    }
    [Rva(0x94cc10)] public bool Next()
    {
        if (m_findTargetTicker is PeriodicTickerNoUpdateNeeded ticker)
        {
            if (BattleController.fixedFrameCnt < ticker.m_nextReadyFrame) return false;
            ticker.m_nextReadyFrame = BattleController.fixedFrameCnt + ticker.m_tickPeriod;
            return true;
        }
        return m_findTargetTicker.Next();
    }
    [Rva(0x94d290)] public void _InitIfNot(bool isDeterministic, bool waitFirstPeriod)
    {
        if (isDeterministic)
        {
            if (m_deterministicFindTargetTicker == null)
                m_deterministicFindTargetTicker = new PeriodicTickerNoUpdateNeeded(m_cachedPeriod, waitFirstPeriod);
            m_findTargetTicker = m_deterministicFindTargetTicker;
        }
        else
        {
            if (m_tranditionalFindTargetTicker == null)
                m_tranditionalFindTargetTicker = new PeriodicTicker(m_cachedPeriod, waitFirstPeriod);
            m_findTargetTicker = m_tranditionalFindTargetTicker;
        }
    }
    protected CompoundPeriodicTicker() { } // Placeholder: for subclasses and for loading snapshots
}
