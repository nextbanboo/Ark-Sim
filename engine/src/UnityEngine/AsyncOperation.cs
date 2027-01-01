using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class AsyncOperation : YieldInstruction
{
    public nint m_Ptr;
    public Action<AsyncOperation> m_completeCallback;
    public Action<AsyncOperation> completed;

    public bool isDone
    {
        [Rva(0x6ebb9c0)] [Visual] get { return default; }
    }
    public float progress
    {
        [Rva(0x6ebba00)] [Visual] get { return default; }
    }
    public bool allowSceneActivation
    {
        [Rva(0x6ebbaf0)] [Visual] set { }
    }
    [Rva(0x6ebb830)] [Visual] public static void InternalDestroy(nint ptr) { }
    [Rva(0x6ebb870)] [Visual] public void InvokeCompletionEvent() { }
    [Rva(0x52c1d0)] [Visual] public AsyncOperation() { }
}
