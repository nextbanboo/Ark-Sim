using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class PtrObjRef : SingletonWithMonoHost<PtrObjRef, BattleController>, IDisposable
{
    public Dictionary<Type, object> m_typeDict;

    [Rva(0x9737f0)] public PtrObjRef() { throw new NoImpl(0x9737f0); }
    public static PtrObjRef<T> Ref<T>(T obj) where T : class, IPtrObject { throw new NoImpl(0x0); }
    public static void LinkRef<T>(PtrObjRef<T> ptrRef, T obj) where T : class, IPtrObject
    {
        if (instanceOrNull == null || ptrRef == PtrObjRef<T>.NULL_REF || obj == null || !ptrRef.CheckValid(obj)) return;
        if (instanceOrNull.m_typeDict.TryGetValue(typeof(T), out var existing))
        {
            ((Dictionary<PtrObjRef<T>, IPtrObject>)existing)[ptrRef] = obj;
            return;
        }
        var refs = new Dictionary<PtrObjRef<T>, IPtrObject>();
        refs[ptrRef] = obj;
        instanceOrNull.m_typeDict[typeof(T)] = refs;
    }
    public static T Get<T>(PtrObjRef<T> ptrRef) where T : class, IPtrObject
    {
        if (instanceOrNull == null || ptrRef == PtrObjRef<T>.NULL_REF) return null;
        if (!instanceOrNull.m_typeDict.TryGetValue(typeof(T), out var existing)) return null;
        var refs = (Dictionary<PtrObjRef<T>, IPtrObject>)existing;
        if (!refs.TryGetValue(ptrRef, out var obj)) return null;
        if (!ptrRef.CheckValid(obj))
        {
            refs.Remove(ptrRef);
            return null;
        }
        return (T)obj;
    }
    [Rva(0x973770)] public void Dispose() { throw new NoImpl(0x973770); }
}
