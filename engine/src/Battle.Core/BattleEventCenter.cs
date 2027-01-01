using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Core;

public partial class BattleEventCenter : SingletonWithMonoHost<BattleEventCenter, BattleController>, IDisposable
{
    public EventPool<BattleEvent> m_oriBattleEventPool;
    public EventPool<int> m_eventPool;

    public static EventPool<BattleEvent> oriEventPool
    {
        [Rva(0xf32440)] get { var center = instanceOrNull; if (center == null) return null; return center.m_oriBattleEventPool; }
    }
    [Rva(0xf32300)] public BattleEventCenter() { throw new NoImpl(0xf32300); }
    [Rva(0xf31650)] public static bool OnCommonEvent(int eventNum, EventPool.EventCallbackDelegate battleDelegate) { throw new NoImpl(0xf31650); }
    [Rva(0xf317b0)] public static bool OnPluginEvent(int eventNum, EventPool.EventCallbackDelegate battleDelegate) { throw new NoImpl(0xf317b0); }
    [Rva(0xf30df0)] public static bool EmitCommonEvent(int eventNum) { throw new NoImpl(0xf30df0); }
    [Rva(0xf30c40)] public static bool EmitCommonEvent(int eventNum, ValueBundle bundle) { throw new NoImpl(0xf30c40); }
    [Rva(0xf31220)] public static bool EmitPluginEvent(int eventNum) { throw new NoImpl(0xf31220); }
    [Rva(0xf314b0)] public static bool EmitPluginEvent(int eventNum, object arg) { throw new NoImpl(0xf314b0); }
    [Rva(0xf31020)] public static bool EmitPluginEvent(int eventNum, ValueBundle bundle) { throw new NoImpl(0xf31020); }
    [Rva(0xf31950)] public static void RemoveCommonEvent(int eventNum, EventPool.EventCallbackDelegate battleDelegate) { throw new NoImpl(0xf31950); }
    [Rva(0xf31a90)] public static void RemovePluginEvent(int eventNum, EventPool.EventCallbackDelegate battleDelegate) { throw new NoImpl(0xf31a90); }
    [Rva(0xf31f50)] public static int _GetRealPluginEventNum(int eventNum) { throw new NoImpl(0xf31f50); }
    [Rva(0xf31fb0)] public void _OnCommonEvent(int eventNum, EventPool.EventCallbackDelegate battleDelegate) { throw new NoImpl(0xf31fb0); }
    [Rva(0xf32060)] public void _OnPluginEvent(int eventNum, EventPool.EventCallbackDelegate battleDelegate) { throw new NoImpl(0xf32060); }
    [Rva(0xf31c20)] public void _EmitCommonEvent(int eventNum, ValueBundle bundle) { throw new NoImpl(0xf31c20); }
    [Rva(0xf31d10)] public void _EmitPluginEvent(int eventNum, ValueBundle bundle) { throw new NoImpl(0xf31d10); }
    [Rva(0xf31e50)] public void _EmitPluginEvent(int eventNum, object obj) { throw new NoImpl(0xf31e50); }
    [Rva(0xf32150)] public void _RemoveCommonEvent(int eventNum, EventPool.EventCallbackDelegate battleDelegate) { throw new NoImpl(0xf32150); }
    [Rva(0xf32200)] public void _RemovePluginEvent(int eventNum, EventPool.EventCallbackDelegate battleDelegate) { throw new NoImpl(0xf32200); }
    [Rva(0xf30bc0)] public void Dispose() { throw new NoImpl(0xf30bc0); }
}
