using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TickFunction : AutoReleasableGroup.ICustom
{
    public static int s_selfModifierInstanceId;
    public ITickOwner m_owner;
    public Action<float> m_func;
    public float m_timeScale;
    public float m_globalTimeScale;
    public float m_baseSelfTimeScale;
    public bool m_ignoreGlobalTimeScale;
    public Dictionary<int, float> m_selfTimeScaleModifier;
    public double m_lastTickTs;
    public bool tickWhenTimeScaleZero;

    public float timeScale
    {
        [Rva(0x6a4e360)] get { throw new NoImpl(0x6a4e360); }
    }
    public float baseSelfTimeScale
    {
        [Rva(0x6a4dee0)] get { throw new NoImpl(0x6a4dee0); }
        [Rva(0x6a4e3e0)] set { throw new NoImpl(0x6a4e3e0); }
    }
    public float selfTimeScale
    {
        [Rva(0x6a4e160)] get { throw new NoImpl(0x6a4e160); }
    }
    public bool ignoreGlobalTimeScale
    {
        [Rva(0x6a4dfe0)] get { throw new NoImpl(0x6a4dfe0); }
        [Rva(0x6a4e560)] set { throw new NoImpl(0x6a4e560); }
    }
    public bool isReleased { get; set; }
    public bool isTicking { get; set; }
    public int frame { get; set; }
    [Rva(0x6a4d5f0)] public void SetTimeScale(float inScale) { throw new NoImpl(0x6a4d5f0); }
    [Rva(0x6a4ddc0)] public TickFunction(ITickOwner owner, Action<float> func, string debugName) { throw new NoImpl(0x6a4ddc0); }
    [Rva(0x6a4d250)] public void ClearFrameCount() { throw new NoImpl(0x6a4d250); }
    [Rva(0x6a4d890)] public void Tick(float unscaledDeltaTime, double unscaledTime) { throw new NoImpl(0x6a4d890); }
    [Rva(0x6a4d2d0)] public void OnGlobalTimeScaleChange(float globalTimeScale) { throw new NoImpl(0x6a4d2d0); }
    [Rva(0x6a4d790)] public void Start() { throw new NoImpl(0x6a4d790); }
    [Rva(0x6a4d810)] public void Stop() { throw new NoImpl(0x6a4d810); }
    [Rva(0x6a4d570)] public void Resume() { throw new NoImpl(0x6a4d570); }
    [Rva(0x6a4d1d0)] public bool CheckActive() { throw new NoImpl(0x6a4d1d0); }
    [Rva(0x6a4d390)] public void Release() { throw new NoImpl(0x6a4d390); }
    [Rva(0x6a4d060)] public int AddSelfTimeScaleModifier(float value) { throw new NoImpl(0x6a4d060); }
    [Rva(0x6a4d4b0)] public void RemoveSelfTimeScaleModifier(int handle) { throw new NoImpl(0x6a4d4b0); }
    [Rva(0x6a4da60)] public void _OnTick(float deltaTime) { throw new NoImpl(0x6a4da60); }
    [Rva(0x6a4db40)] public void _OnTimeScaleChange(float newTimeScale) { throw new NoImpl(0x6a4db40); }
    [Rva(0x6a4dc80)] public void _ReCalculateTimeScale() { throw new NoImpl(0x6a4dc80); }
    static TickFunction() { } // .cctor 0x6a4dd80: static data is imported from original memory
    protected TickFunction() { } // Placeholder: for subclasses and for loading snapshots
}
