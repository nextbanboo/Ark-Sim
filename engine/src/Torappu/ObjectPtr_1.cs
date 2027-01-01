using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial struct ObjectPtr<T> : IComparable<ObjectPtr<T>> where T : class, IPtrObject
{
    public T obj;
    public uint cachedUid;

    public bool isValid
    {
        get { return !ObjectExtensions.IsDestroyedOrNull(obj) && obj.instanceUid == cachedUid; }
    }
    public uint instanceUid
    {
        get { return isValid ? obj.instanceUid : 0u; }
    }
    public ObjectPtr(T obj) : this() { if (obj != null && obj.instanceUid != 0) { this.obj = obj; cachedUid = ObjectExtensions.IsDestroyedOrNull(obj) ? 0u : obj.instanceUid; } else { this.obj = null; cachedUid = 0u; } }
    public T Lock() { return isValid ? obj : null; }
    public static implicit operator ObjectPtr<T>(T obj) { return new ObjectPtr<T>(obj); }
    public static explicit operator T(ObjectPtr<T> ptr) { return ptr.Lock(); }
    public static explicit operator bool(ObjectPtr<T> ptr) { return ptr.isValid; }
    public static bool operator ==(ObjectPtr<T> lhs, ObjectPtr<T> rhs) { return lhs.isValid == rhs.isValid && lhs.cachedUid == rhs.cachedUid; }
    public static bool operator !=(ObjectPtr<T> lhs, ObjectPtr<T> rhs) { return !(lhs == rhs); }
    public override bool Equals(object obj) { return obj is ObjectPtr<T> o && o == this; }
    public override int GetHashCode() { return unchecked((int)cachedUid); }
    public int CompareTo(ObjectPtr<T> other) { return (isValid ? obj.instanceUid : 0u).CompareTo(other.isValid ? other.obj.instanceUid : 0u); }
    public override string ToString() { throw new NoImpl(0x0); }
}
