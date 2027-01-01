using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Reflection;

public partial class DictReflectionInfo
{
    public Type dictType;
    public Type keyType;
    public Type valueType;
    public System.Reflection.MethodInfo methodAdd;
    public System.Reflection.MethodInfo methodTryGetValue;
    public System.Reflection.PropertyInfo keyProp;
    public System.Reflection.PropertyInfo valueProp;

    [Rva(0x6a8f3d0)] public DictReflectionInfo() { throw new NoImpl(0x6a8f3d0); }
    [Rva(0x6a8eb00)] public static bool TryCreateInfo(Type dictType, out DictReflectionInfo dictInfo) { throw new NoImpl(0x6a8eb00); }
    [Rva(0x6a8e780)] public object CreateInstance() { throw new NoImpl(0x6a8e780); }
    [Rva(0x6a8f110)] public bool TryGetValue(object dict, object key, object[] objects2, out object value) { throw new NoImpl(0x6a8f110); }
    [Rva(0x6a8e8c0)] public bool TryAdd(object dict, object[] objects2, object key, object value) { throw new NoImpl(0x6a8e8c0); }
}
