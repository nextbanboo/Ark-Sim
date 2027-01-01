using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

/// <summary>读资源包。离线核心没有资源包，留着签名；真要用到时由作者写 Unity 层</summary>
public sealed partial class Resources
{
    [Rva(0x6ec7070)] public static Object Load(string path) { throw new NoImpl(0x6ec7070); }
    public static T Load<T>(string path) where T : Object { return (T)Load(path, typeof(T)); }
    [Rva(0x6ec6fe0)] public static Object Load(string path, Type systemTypeInstance) { throw new NoImpl(0x6ec6fe0); }
}
