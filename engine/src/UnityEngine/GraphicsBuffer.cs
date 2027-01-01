using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class GraphicsBuffer
{
    public nint m_Ptr;

    protected GraphicsBuffer() { } // 占位：给子类和读快照用

    public enum Target
    {
        Vertex = 1,
        Index = 2,
        CopySource = 4,
        CopyDestination = 8,
        Structured = 16,
        Raw = 32,
        Append = 64,
        Counter = 128,
        IndirectArguments = 256,
        Constant = 512,
    }
}
