using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class ComputeBuffer : IDisposable
{
    public nint m_Ptr;

    public int count
    {
        [Rva(0x6ece7b0)] [Visual] get { return default; }
    }
    [Rva(0x6ecde50)] [Visual] public void Dispose() { }
    [Rva(0x6ecdef0)] [Visual] public void Dispose(bool disposing) { }
    [Rva(0x6ece240)] [Visual] public static nint InitBuffer(int count, int stride, ComputeBufferType type, ComputeBufferMode usage) { return default; }
    [Rva(0x6ecde10)] [Visual] public static void DestroyBuffer(ComputeBuffer buf) { }
    [Rva(0x6ece780)] [Visual] public ComputeBuffer(int count, int stride) { }
    [Rva(0x6ece520)] [Visual] public ComputeBuffer(int count, int stride, ComputeBufferType type) { }
    [Rva(0x6ece550)] [Visual] public ComputeBuffer(int count, int stride, ComputeBufferType type, ComputeBufferMode usage, int stackDepth) { }
    [Rva(0x6ecde50)] [Visual] public void Release() { }
    [Rva(0x6ece380)] [Visual] public void SetData(Array data) { }
    [Rva(0x6ece310)] [Visual] public void InternalSetData(Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }
    [Rva(0x6ece070)] [Visual] public void GetData(Array data) { }
    [Rva(0x6ece2a0)] [Visual] public void InternalGetData(Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }
    [Rva(0x6ecddb0)] [Visual] public static void CopyCount(ComputeBuffer src, ComputeBuffer dst, int dstOffsetBytes) { }
    protected ComputeBuffer() { } // Placeholder: for subclasses and for loading snapshots
}
