using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class TimeManager : Singleton<TimeManager>
{
    public const float DEFAULT_TIME_SCALE = 1f;
    public const int EMPTY_TIMER = 0;
    public const string NAME_ROUGH_LOGIC = "RoughLogicTick";
    public const string NAME_FRAME = "FrameTick";
    public const string NAME_INPUT = "InputTick";
    public const string NAME_SIMULATE = "SimulateTick";
    public const string NAME_STATE = "StateTick";
    public const string NAME_SYNC = "SyncTick";
    public const string NAME_PRESENT = "PresentTick";
    public double m_unscaledTime;
    public Dictionary<int, float> m_timeScaleDic;
    public int m_timeScaleKeyCounter;
    public float m_timeScale;
    public float m_maxTimeDelta;
    public Dictionary<int, int> m_tickGroupPauseKeyDic;
    public Dictionary<int, int> m_tickGroupPauseCountDic;
    public int m_tickGroupPauseKeyCounter;
    public ListDict<int, Torappu.TimeModule.TickGroup.Root> m_tickRoots;
    public Torappu.TimeModule.TimerGroup m_unscaledTimers;
    public Torappu.TimeModule.TimerGroup m_scaledTimers;

    public ulong frameCount { get; set; }
    public bool isInited { get; set; }
    public float timeScale
    {
        [Rva(0x6a50db0)] get { throw new NoImpl(0x6a50db0); }
    }
    public double unscaledTime
    {
        [Rva(0x6a50e10)] get { throw new NoImpl(0x6a50e10); }
    }
    [Rva(0x6a50310)] public Torappu.TimeModule.TickGroup.Root _PickTickRoot(TickGroupType type) { throw new NoImpl(0x6a50310); }
    [Rva(0x6a500d0)] public bool _HasTickRoot(TickGroupType type) { throw new NoImpl(0x6a500d0); }
    [Rva(0x6a4ed50)] public void Init(Options options) { throw new NoImpl(0x6a4ed50); }
    [Rva(0x6a4fb10)] public void UnInit() { throw new NoImpl(0x6a4fb10); }
    [Rva(0x6a4f840)] public void Tick(float unscaledDeltaTime) { throw new NoImpl(0x6a4f840); }
    [Rva(0x6a4f3c0)] public int StartPauseTickGroup(TickGroupType type) { throw new NoImpl(0x6a4f3c0); }
    [Rva(0x6a4f6e0)] public void StopPauseTickGroup(int key) { throw new NoImpl(0x6a4f6e0); }
    [Rva(0x6a4ef20)] public bool IsTickGroupPaused(TickGroupType type) { throw new NoImpl(0x6a4ef20); }
    [Rva(0x6a4f080)] public TickFunction NewRoughLogicTick(Action<float> tickFunc, object context) { throw new NoImpl(0x6a4f080); }
    [Rva(0x6a4efe0)] public TickFunction NewFrameTick(Action<float> tickFunc, object context) { throw new NoImpl(0x6a4efe0); }
    [Rva(0x6a4f120)] public TickFunction NewTick(TickGroupType type, Action<float> tickFunc, object context) { throw new NoImpl(0x6a4f120); }
    [Rva(0x6a50170)] public TickFunction _NewTickFunc(TickGroupType type, Action<float> tickFunc, object context) { throw new NoImpl(0x6a50170); }
    [Rva(0x6a505e0)] public static void _TestOnlyDebugNameByContext(object context, string tickType, ref string debugName) { throw new NoImpl(0x6a505e0); }
    [Rva(0x6a4f2a0)] public TickFunction StartInstruciton(TickYieldInstruction inst) { throw new NoImpl(0x6a4f2a0); }
    [Rva(0x6a4e940)] public int AddDelayTimer(float delay, Action callback, bool unscaled) { throw new NoImpl(0x6a4e940); }
    [Rva(0x6a4e860)] public int AddDelayTimer(float delay, Action callback, Action callbackOnRemoved, bool unscaled) { throw new NoImpl(0x6a4e860); }
    [Rva(0x6a4ea10)] public int AddLoopTimer(float interval, Action callback, int loopCnt, Action callbackOnRemoved, bool unscaled) { throw new NoImpl(0x6a4ea10); }
    [Rva(0x6a4eb00)] public void ClearTimer(int timerId) { throw new NoImpl(0x6a4eb00); }
    [Rva(0x6a4eba0)] public float GetTimerLeftTime(int timerId) { throw new NoImpl(0x6a4eba0); }
    [Rva(0x6a4ec90)] public TimerStatus GetTimerStatus(int timerId) { throw new NoImpl(0x6a4ec90); }
    [Rva(0x6a503d0)] public Torappu.TimeModule.TimerGroup _PickTimerGroup(bool unscaled) { throw new NoImpl(0x6a503d0); }
    [Rva(0x6a4f1d0)] public int StartChangeTimeScale(float inTimeScale) { throw new NoImpl(0x6a4f1d0); }
    [Rva(0x6a4f620)] public void StopChangeTimeScale(int key) { throw new NoImpl(0x6a4f620); }
    [Rva(0x6a4fde0)] public float _GetLowestTimeScale() { throw new NoImpl(0x6a4fde0); }
    [Rva(0x6a50460)] public void _SetTimeScale(float inTimeScale) { throw new NoImpl(0x6a50460); }
    [Rva(0x6a4fd30)] public void _ApplyTickRootTimeScale(TickGroupType type) { throw new NoImpl(0x6a4fd30); }
    [Rva(0x6a4ffb0)] public float _GetTickRootTimeScale(TickGroupType type) { throw new NoImpl(0x6a4ffb0); }
    [Rva(0x6a50880)] public TimeManager() { throw new NoImpl(0x6a50880); }

    public partial struct Options
    {
        public int maxDeltaTimeRate;
        public int roughLogicRate;

    }
}
