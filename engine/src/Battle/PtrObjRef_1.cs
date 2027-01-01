using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial struct PtrObjRef<T> : IEquatable<PtrObjRef<T>> where T : class, IPtrObject
{
    static readonly bool _reg = UnityEngine._Statics.Reg(typeof(PtrObjRef<T>));
    public static PtrObjRef<T> NULL_REF;
    public uint instanceUid;

    public PtrObjRef(T obj) : this()
    {
        instanceUid = obj == null ? 0u : obj.instanceUid;
        PtrObjRef.LinkRef(this, obj);
    }
    public T Get() { return PtrObjRef.Get(this); }
    public bool CheckValid(IPtrObject currentObj) { return currentObj != null && instanceUid == currentObj.instanceUid; }
    public bool Equals(PtrObjRef<T> other) { return instanceUid == other.instanceUid; }
    public override bool Equals(object obj) { return obj is PtrObjRef<T> other && Equals(other); }
    public override int GetHashCode() { return unchecked((int)instanceUid); }
    public static bool operator ==(PtrObjRef<T> left, PtrObjRef<T> right) { return left.Equals(right); }
    public static bool operator !=(PtrObjRef<T> left, PtrObjRef<T> right) { return !(left == right); }
    static PtrObjRef() { } // .cctor 0x0: static data is imported from original memory
}
