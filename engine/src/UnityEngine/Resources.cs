using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

/// <summary>Reads asset bundles. The offline core has none; signatures are kept, and the Unity layer will be written if it is really needed</summary>
public sealed partial class Resources
{
    [Rva(0x6ec7070)] public static Object Load(string path) { throw new NoImpl(0x6ec7070); }
    public static T Load<T>(string path) where T : Object { return (T)Load(path, typeof(T)); }
    [Rva(0x6ec6fe0)] public static Object Load(string path, Type systemTypeInstance) { throw new NoImpl(0x6ec6fe0); }
}
