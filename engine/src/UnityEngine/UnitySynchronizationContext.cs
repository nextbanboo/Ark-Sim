using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class UnitySynchronizationContext : System.Threading.SynchronizationContext
{
    public List<WorkRequest> m_AsyncWorkQueue;
    public List<WorkRequest> m_CurrentFrameWork;
    public int m_MainThreadID;
    public int m_TrackedCount;

    [Rva(0x6eec990)] [Visual] public UnitySynchronizationContext(int mainThreadID) { }
    [Rva(0x6eec8d0)] [Visual] public UnitySynchronizationContext(List<WorkRequest> queue, int mainThreadID) { }
    [Rva(0x6eec6a0)] [Visual] public override void Send(System.Threading.SendOrPostCallback callback, object state) { }
    [Rva(0x6eec570)] [Visual] public override void OperationStarted() { }
    [Rva(0x6eec560)] [Visual] public override void OperationCompleted() { }
    [Rva(0x6eec580)] [Visual] public override void Post(System.Threading.SendOrPostCallback callback, object state) { }
    [Rva(0x6eebf50)] [Visual] public override System.Threading.SynchronizationContext CreateCopy() { return default; }
    [Rva(0x6eec050)] [Visual] public void Exec() { }
    [Rva(0x6eec3c0)] [Visual] public bool HasPendingTasks() { return default; }
    [Rva(0x6eec420)] [Visual] public static void InitializeSynchronizationContext() { }
    [Rva(0x6eec360)] [Visual] public static void ExecuteTasks() { }
    [Rva(0x6eec200)] [Visual] public static bool ExecutePendingTasks(long millisecondsTimeout) { return default; }
    protected UnitySynchronizationContext() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct WorkRequest
    {
        public System.Threading.SendOrPostCallback m_DelagateCallback;
        public object m_DelagateState;
        public System.Threading.ManualResetEvent m_WaitHandle;

        [Rva(0x2109f80)] [Visual] public WorkRequest(System.Threading.SendOrPostCallback callback, object state, System.Threading.ManualResetEvent waitHandle) : this() { }
        [Rva(0x6eed210)] [Visual] public void Invoke() { }
    }
}
