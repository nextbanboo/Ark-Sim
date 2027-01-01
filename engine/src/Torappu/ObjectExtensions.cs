using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class ObjectExtensions
{
    public static System.Reflection.MethodInfo ShallowCloneMethod;

    public static T DeepClone<T>(T obj) { throw new NoImpl(0x0); }
    public static T Copy<T>(T original) { throw new NoImpl(0x0); }
    [Rva(0x6a465e0)] public static bool IsPrimitiveOrValueType(Type type) { throw new NoImpl(0x6a465e0); }
    [Rva(0x6a46690)] public static bool IsSubclassOfRawGeneric(Type toCheck, Type generic) { throw new NoImpl(0x6a46690); }
    [Rva(0x6a464b0)] public static bool IsDestroyedOrNull(object maybeUEObject) { return UnityEngine.Object._Gone(maybeUEObject); }
    [Rva(0x6a46bb0)] public static void ThrowAgain(Exception e) { throw new NoImpl(0x6a46bb0); }
    [Rva(0x6a45970)] public static bool CheckAttribute(System.Reflection.FieldInfo info, Type attributeType) { throw new NoImpl(0x6a45970); }
    [Rva(0x6a459d0)] public static object InternalCopy(object originalObject, IDictionary<object, object> visited, int depth) { throw new NoImpl(0x6a459d0); }
    [Rva(0x6a467f0)] public static void RecursiveCopyBaseTypePrivateFields(object originalObject, IDictionary<object, object> visited, object cloneObject, Type typeToReflect, int depth) { throw new NoImpl(0x6a467f0); }
    [Rva(0x6a46be0)] public static void _CopyFields(object originalObject, IDictionary<object, object> visited, object cloneObject, Type typeToReflect, int depth, System.Reflection.BindingFlags bindingFlags, Func<System.Reflection.FieldInfo, bool> filter) { throw new NoImpl(0x6a46be0); }
    static ObjectExtensions() { } // .cctor 0x6a46d90: static data is imported from original memory
}
