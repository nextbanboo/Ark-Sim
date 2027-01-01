using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Object
{
    public nint m_CachedPtr;
    public static int OffsetOfInstanceIDInCPlusPlusObject;
    public const string objectIsNullMessage = "The Object you want to instantiate is null.";
    public const string cloneDestroyedMessage = "Instantiate failed because the clone was destroyed during creation. This can happen if DestroyImmediate is called in MonoBehaviour.Awake.";

    public string name
    {
        [Rva(0x6ed7720)] get { return this is Component c ? c._go._name : _name; }
        [Rva(0x6ed7a80)] set { _name = value; }
    }
    public HideFlags hideFlags
    {
        [Rva(0x6ed76e0)] get { throw new NoImpl(0x6ed76e0); }
        [Rva(0x6ed7a40)] set { throw new NoImpl(0x6ed7a40); }
    }
    [Rva(0x6ed6510)] public int GetInstanceID() { return _id; }
    [Rva(0x6ed6500)] public override int GetHashCode() { return System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this); }
    [Rva(0x6ed5bd0)] public override bool Equals(object other) { return other is null ? !_Alive(this) : other is Object o && CompareBaseObjects(this, o); }
    [Rva(0x6ed78a0)] public static implicit operator bool(Object exists) { return _Alive(exists); }
    [Rva(0x6ed5710)] public static bool CompareBaseObjects(Object lhs, Object rhs) { bool a = lhs is null, b = rhs is null; if (a && b) return true; if (b) return !_Alive(lhs); if (a) return !_Alive(rhs); return ReferenceEquals(lhs, rhs); }
    [Rva(0x6ed5b10)] public void EnsureRunningOnMainThread() { throw new NoImpl(0x6ed5b10); }
    [Rva(0x6ed7530)] public static bool IsNativeObjectAlive(Object o) { return o.m_CachedPtr != 0; }
    [Rva(0x4bfdfb0)] public nint GetCachedPtr() { return m_CachedPtr; }
    [Rva(0x6ed6ba0)] public static Object Instantiate(Object original, Vector3 position, Quaternion rotation) { return _Life.Clone == null ? throw new NoImpl(0x6ed6ba0) : _Life.Clone(original, null, false, position, rotation); }
    [Rva(0x6ed66f0)] public static Object Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent) { return _Life.Clone == null ? throw new NoImpl(0x6ed66f0) : _Life.Clone(original, parent, false, position, rotation); }
    [Rva(0x6ed6a00)] public static Object Instantiate(Object original) { return _Life.Clone == null ? throw new NoImpl(0x6ed6a00) : _Life.Clone(original, null, false, null, null); }
    [Rva(0x6ed6690)] public static Object Instantiate(Object original, Transform parent) { return Instantiate(original, parent, false); }
    [Rva(0x6ed6e80)] public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace) { return _Life.Clone == null ? throw new NoImpl(0x6ed6e80) : _Life.Clone(original, parent, instantiateInWorldSpace, null, null); }
    public static T Instantiate<T>(T original) where T : Object { return (T)Instantiate((Object)original); }
    public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) where T : Object { return (T)Instantiate((Object)original, position, rotation); }
    public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, Transform parent) where T : Object { return (T)Instantiate((Object)original, position, rotation, parent); }
    public static T Instantiate<T>(T original, Transform parent) where T : Object { return Instantiate(original, parent, false); }
    public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) where T : Object { return (T)Instantiate((Object)original, parent, worldPositionStays); }
    [Rva(0x6ed59d0)] public static void Destroy(Object obj, float t) { if (_Life.Destroy == null) throw new NoImpl(0x6ed59d0); _Life.Destroy(obj, t, false); }
    [Rva(0x6ed5a20)] public static void Destroy(Object obj) { Destroy(obj, 0f); }
    [Rva(0x6ed5890)] public static void DestroyImmediate(Object obj, bool allowDestroyingAssets) { if (_Life.Destroy == null) throw new NoImpl(0x6ed5890); _Life.Destroy(obj, 0f, true); }
    [Rva(0x6ed5820)] public static void DestroyImmediate(Object obj) { DestroyImmediate(obj, false); }
    [Rva(0x6ed6360)] public static Object[] FindObjectsOfType(Type type) { throw new NoImpl(0x6ed6360); }
    [Rva(0x6ed63d0)] public static Object[] FindObjectsOfType(Type type, bool includeInactive) { throw new NoImpl(0x6ed63d0); }
    [Rva(0x6ed6290)] public static Object[] FindObjectsByType(Type type, FindObjectsSortMode sortMode) { throw new NoImpl(0x6ed6290); }
    [Rva(0x6ed6240)] public static Object[] FindObjectsByType(Type type, FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) { throw new NoImpl(0x6ed6240); }
    [Rva(0x6ed5ad0)] public static void DontDestroyOnLoad(Object target) { }
    [Rva(0x6ed58e0)] public static void DestroyObject(Object obj, float t) { throw new NoImpl(0x6ed58e0); }
    [Rva(0x6ed5960)] public static void DestroyObject(Object obj) { throw new NoImpl(0x6ed5960); }
    [Rva(0x6ed6420)] public static Object[] FindSceneObjectsOfType(Type type) { throw new NoImpl(0x6ed6420); }
    [Rva(0x6ed6320)] public static Object[] FindObjectsOfTypeIncludingAssets(Type type) { throw new NoImpl(0x6ed6320); }
    public static T[] FindObjectsOfType<T>() where T : Object { throw new NoImpl(0x0); }
    public static T[] FindObjectsByType<T>(FindObjectsSortMode sortMode) where T : Object { throw new NoImpl(0x0); }
    public static T[] FindObjectsOfType<T>(bool includeInactive) where T : Object { throw new NoImpl(0x0); }
    public static T[] FindObjectsByType<T>(FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) where T : Object { throw new NoImpl(0x0); }
    public static T FindObjectOfType<T>() where T : Object { throw new NoImpl(0x0); }
    public static T FindObjectOfType<T>(bool includeInactive) where T : Object { throw new NoImpl(0x0); }
    public static T FindFirstObjectByType<T>() where T : Object { throw new NoImpl(0x0); }
    public static T FindAnyObjectByType<T>() where T : Object { throw new NoImpl(0x0); }
    public static T FindFirstObjectByType<T>(FindObjectsInactive findObjectsInactive) where T : Object { throw new NoImpl(0x0); }
    public static T FindAnyObjectByType<T>(FindObjectsInactive findObjectsInactive) where T : Object { throw new NoImpl(0x0); }
    [Rva(0x6ed6310)] public static Object[] FindObjectsOfTypeAll(Type type) { throw new NoImpl(0x6ed6310); }
    [Rva(0x6ed56b0)] public static void CheckNullArgument(object arg, string message) { throw new NoImpl(0x6ed56b0); }
    [Rva(0x6ed61b0)] public static Object FindObjectOfType(Type type) { throw new NoImpl(0x6ed61b0); }
    [Rva(0x6ed5f80)] public static Object FindFirstObjectByType(Type type) { throw new NoImpl(0x6ed5f80); }
    [Rva(0x6ed5e30)] public static Object FindAnyObjectByType(Type type) { throw new NoImpl(0x6ed5e30); }
    [Rva(0x6ed6110)] public static Object FindObjectOfType(Type type, bool includeInactive) { throw new NoImpl(0x6ed6110); }
    [Rva(0x6ed6020)] public static Object FindFirstObjectByType(Type type, FindObjectsInactive findObjectsInactive) { throw new NoImpl(0x6ed6020); }
    [Rva(0x6ed5ed0)] public static Object FindAnyObjectByType(Type type, FindObjectsInactive findObjectsInactive) { throw new NoImpl(0x6ed5ed0); }
    [Rva(0x6ed75f0)] public override string ToString() { return name; }
    [Rva(0x6ed7790)] public static bool operator ==(Object x, Object y) { return CompareBaseObjects(x, y); }
    [Rva(0x6ed7930)] public static bool operator !=(Object x, Object y) { return !CompareBaseObjects(x, y); }
    [Rva(0x6ed6660)] public static int GetOffsetOfInstanceIDInCPlusPlusObject() { throw new NoImpl(0x6ed6660); }
    [Rva(0x6ed57f0)] public static bool CurrentThreadIsMainThread() { throw new NoImpl(0x6ed57f0); }
    [Rva(0x6ed72f0)] public static Object Internal_CloneSingle(Object data) { throw new NoImpl(0x6ed72f0); }
    [Rva(0x6ed7290)] public static Object Internal_CloneSingleWithParent(Object data, Transform parent, bool worldPositionStays) { throw new NoImpl(0x6ed7290); }
    [Rva(0x6ed74a0)] public static Object Internal_InstantiateSingle(Object data, Vector3 pos, Quaternion rot) { throw new NoImpl(0x6ed74a0); }
    [Rva(0x6ed73a0)] public static Object Internal_InstantiateSingleWithParent(Object data, Transform parent, Vector3 pos, Quaternion rot) { throw new NoImpl(0x6ed73a0); }
    [Rva(0x6ed7660)] public static string ToString(Object obj) { throw new NoImpl(0x6ed7660); }
    [Rva(0x6ed6620)] public static string GetName(Object obj) { return obj.name; }
    [Rva(0x6ed7560)] public static bool IsPersistent(Object obj) { throw new NoImpl(0x6ed7560); }
    [Rva(0x6ed75a0)] public static void SetName(Object obj, string name) { obj._name = name; }
    [Rva(0x6ed5a90)] public static bool DoesObjectWithInstanceIDExist(int instanceID) { throw new NoImpl(0x6ed5a90); }
    [Rva(0x6ed60d0)] public static Object FindObjectFromInstanceID(int instanceID) { throw new NoImpl(0x6ed60d0); }
    [Rva(0x6ed64c0)] public static Object ForceLoadFromInstanceID(int instanceID) { throw new NoImpl(0x6ed64c0); }
    [Rva(0x52acc0)] public Object() { }
    static Object() { } // .cctor 0x6ed76a0: static data is imported from original memory
}
