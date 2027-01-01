using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class CullingGroup
{
    public nint m_Ptr;
    public StateChanged m_OnStateChanged;

    [Rva(0x6e99780)] [Visual] public static void SendEvents(CullingGroup cullingGroup, nint eventsPtr, int count) { }
    protected CullingGroup() { } // 占位：给子类和读快照用

    public delegate void StateChanged(CullingGroupEvent sphere);
}
