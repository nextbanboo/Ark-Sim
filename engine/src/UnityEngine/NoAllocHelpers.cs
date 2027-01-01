using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class NoAllocHelpers
{
    [Visual] public static void ResizeList<T>(List<T> list, int size) { }
    [Visual] public static void EnsureListElemCount<T>(List<T> list, int count) { }
    [Rva(0x6ed5690)] [Visual] public static int SafeLength(Array values) { return default; }
    [Visual] public static int SafeLength<T>(List<T> values) { return default; }
    [Visual] public static T[] ExtractArrayFromListT<T>(List<T> list) { return default; }
    [Rva(0x6ed5650)] [Visual] public static void Internal_ResizeList(object list, int size) { }
    [Rva(0x6ed5610)] [Visual] public static Array ExtractArrayFromList(object list) { return default; }
    protected NoAllocHelpers() { } // Placeholder: for subclasses and for loading snapshots
}
