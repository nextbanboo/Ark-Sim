using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public static partial class UISystemProfilerApi
{
    [Rva(0x70eb3a0)] [Visual] public static void BeginSample(SampleType type) { }
    [Rva(0x70eb3e0)] [Visual] public static void EndSample(SampleType type) { }
    [Rva(0x70eb350)] [Visual] public static void AddMarker(string name, Object obj) { }

    public enum SampleType
    {
        Layout = 0,
        Render = 1,
    }
}
