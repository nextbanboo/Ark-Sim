using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class ScriptableObject : Object
{
    [Rva(0x6ee05d0)] public ScriptableObject() { }
    [Rva(0x6ee0500)] public static ScriptableObject CreateInstance(Type type) { throw new NoImpl(0x6ee0500); }
    public static T CreateInstance<T>() where T : ScriptableObject { throw new NoImpl(0x0); }
    [Rva(0x6ee0590)] public static void CreateScriptableObject(ScriptableObject self) { throw new NoImpl(0x6ee0590); }
    [Rva(0x6ee0540)] public static ScriptableObject CreateScriptableObjectInstanceFromType(Type type, bool applyDefaultsAndReset) { throw new NoImpl(0x6ee0540); }
}
