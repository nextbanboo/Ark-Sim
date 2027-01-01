using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PeriodicTimer
{
    public FP m_periodTime;
    public FP m_remainingTime;

    public bool isValid
    {
        [Rva(0x1e4afa0)] get { return MathUtil.GT(m_periodTime,(FP)0); }
    }
    public virtual bool isReady
    {
        [Rva(0x1e4af50)] get { return MathUtil.IsZero(m_remainingTime); }
    }
    public FP remainingTime
    {
        [Rva(0x523c50)] get { return m_remainingTime; }
    }
    public FP periodTime
    {
        [Rva(0x52e660)] get { return m_periodTime; }
    }
    public FP progress
    {
        [Rva(0x1e4b030)] get { return m_periodTime==(FP)0 ? (FP)1.0f : MathUtil.Clamp01((FP)1-m_remainingTime/m_periodTime); }
    }
    [Rva(0x1e4aea0)] public PeriodicTimer() { m_periodTime = FP.Zero; m_remainingTime = 0; }
    [Rva(0x1e4ae30)] public PeriodicTimer(FP periodTime) { m_periodTime = periodTime; m_remainingTime = 0; }
    [Rva(0x1e4aaa0)] public void Reset(bool waitFirstPeriod) { m_remainingTime = waitFirstPeriod ? m_periodTime : (FP)0; }
    [Rva(0x1e4a9b0)] public void Reset(FP newPeriod, bool waitFirstPeriod) { m_periodTime=TSMath.Max((FP)0,newPeriod); Reset(waitFirstPeriod); }
    [Rva(0x1e4a740)] public void ResetButKeepPastTime(FP newPeriod) { FP next = TSMath.Max((FP)0, newPeriod-(m_periodTime-m_remainingTime)); m_periodTime=newPeriod; m_remainingTime=next; }
    [Rva(0x1e4a810)] public void ResetButKeepProgress(FP newPeriod) { FP p=progress; m_periodTime=newPeriod; SetProgress(p); }
    [Rva(0x1e4a690)] public void MarkInvalid() { m_remainingTime = m_periodTime = -1; }
    [Rva(0x1e4ab10)] public void SetProgress(FP progress) { m_remainingTime=m_periodTime-MathUtil.Clamp01(progress)*m_periodTime; }
    [Rva(0x1e4abd0)] public void SetRemainingTime(FP remainingTime) { m_remainingTime=TSMath.Min(remainingTime,m_periodTime); }
    [Rva(0x1e4ad70)] public virtual bool Update(FP deltaTime) { m_remainingTime-=deltaTime; if(m_remainingTime>(FP)0) return false; m_remainingTime=0; return true; }
    [Rva(0x1e4ac40)] public virtual bool Update(FP deltaTime, bool ignoreSmallEps) { m_remainingTime-=deltaTime; if(ignoreSmallEps ? MathUtil.LE(m_remainingTime,(FP)0) : m_remainingTime<=(FP)0){m_remainingTime=0;return true;} return false; }
    [Rva(0x1e4a6f0)] public virtual bool Next() { if (!isReady) return false; m_remainingTime=m_periodTime; return true; }
}
