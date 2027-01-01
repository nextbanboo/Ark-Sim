using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class GameObject : Object
{
    public Transform transform
    {
        [Rva(0x6ed0aa0)] get { return _transform; }
    }
    public int layer
    {
        [Rva(0x6ed0940)] get { return _layer; }
        [Rva(0x6ed0b80)] set { if (_layer == value) return; _layer = value; if (_World2D.Ready) foreach (var c in _components) if (c is Collider2D k) _World2D.Relayer(k); }
    }
    public bool active
    {
        [Rva(0x6ed0880)] get { return _inHierarchy; }
        [Rva(0x6ed0ae0)] set { throw new NoImpl(0x6ed0ae0); }
    }
    public bool activeSelf
    {
        [Rva(0x6ed0840)] get { return _active; }
    }
    public bool activeInHierarchy
    {
        [Rva(0x6ed0800)] get { return _inHierarchy; }
    }
    public bool isStatic
    {
        [Rva(0x6ed0900)] get { throw new NoImpl(0x6ed0900); }
        [Rva(0x6ed0b30)] set { throw new NoImpl(0x6ed0b30); }
    }
    public bool isStaticBatchable
    {
        [Rva(0x6ed08c0)] get { throw new NoImpl(0x6ed08c0); }
    }
    public string tag
    {
        [Rva(0x6ed0a60)] get { return _tag; }
        [Rva(0x6ed0bc0)] set { _tag = value; }
    }
    public UnityEngine.SceneManagement.Scene scene
    {
        [Rva(0x6ed0a10)] get { throw new NoImpl(0x6ed0a10); }
    }
    public ulong sceneCullingMask
    {
        [Rva(0x6ed0980)] get { throw new NoImpl(0x6ed0980); }
    }
    public GameObject gameObject
    {
        [Rva(0x6276550)] get { return this; }
    }
    [Rva(0x6ecf9b0)] public static GameObject CreatePrimitive(PrimitiveType type) { throw new NoImpl(0x6ecf9b0); }
    public T GetComponent<T>() { return (T)_Find(typeof(T)); }
    [Rva(0x6ecfcc0)] public Component GetComponent(Type type) { return (Component)_Find(type); }
    [Rva(0x6ecfb00)] public void GetComponentFastPath(Type type, nint oneFurtherThanResultValue) { throw new NoImpl(0x6ecfb00); }
    [Rva(0x6ecfab0)] public Component GetComponentByName(string type) { throw new NoImpl(0x6ecfab0); }
    [Rva(0x6ecfab0)] public Component GetComponent(string type) { throw new NoImpl(0x6ecfab0); }
    [Rva(0x6ecfbb0)] public Component GetComponentInChildren(Type type, bool includeInactive) { return _Comp.First<Component>(this, type, _Comp.Way.Down, includeInactive); }
    [Rva(0x6ecfb60)] public Component GetComponentInChildren(Type type) { return _Comp.First<Component>(this, type, _Comp.Way.Down, false); }
    public T GetComponentInChildren<T>() { return _Comp.First<T>(this, typeof(T), _Comp.Way.Down, false); }
    public T GetComponentInChildren<T>(bool includeInactive) { return _Comp.First<T>(this, typeof(T), _Comp.Way.Down, includeInactive); }
    [Rva(0x6ecfc10)] public Component GetComponentInParent(Type type, bool includeInactive) { return _Comp.First<Component>(this, type, _Comp.Way.Up, includeInactive); }
    [Rva(0x6ecfc70)] public Component GetComponentInParent(Type type) { return _Comp.First<Component>(this, type, _Comp.Way.Up, false); }
    public T GetComponentInParent<T>() { return _Comp.First<T>(this, typeof(T), _Comp.Way.Up, false); }
    public T GetComponentInParent<T>(bool includeInactive) { return _Comp.First<T>(this, typeof(T), _Comp.Way.Up, includeInactive); }
    [Rva(0x6ecfeb0)] public Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList) { throw new NoImpl(0x6ecfeb0); }
    [Rva(0x6ecffa0)] public Component[] GetComponents(Type type) { var r = new List<Component>(); _Comp.All(this, type, _Comp.Way.Here, true, r); return _Comp.Arr(r); }
    public T[] GetComponents<T>() { var r = new List<T>(); _Comp.All(this, typeof(T), _Comp.Way.Here, true, r); return _Comp.Arr(r); }
    [Rva(0x6ecff30)] public void GetComponents(Type type, List<Component> results) { _Comp.All(this, type, _Comp.Way.Here, true, results); }
    public void GetComponents<T>(List<T> results) { _Comp.Fill(this, _Comp.Way.Here, true, results); }
    [Rva(0x6ecfdd0)] public Component[] GetComponentsInChildren(Type type) { var r = new List<Component>(); _Comp.All(this, type, _Comp.Way.Down, false, r); return _Comp.Arr(r); }
    [Rva(0x6ecfd10)] public Component[] GetComponentsInChildren(Type type, bool includeInactive) { var r = new List<Component>(); _Comp.All(this, type, _Comp.Way.Down, includeInactive, r); return _Comp.Arr(r); }
    public T[] GetComponentsInChildren<T>(bool includeInactive) { var r = new List<T>(); _Comp.All(this, typeof(T), _Comp.Way.Down, includeInactive, r); return _Comp.Arr(r); }
    public void GetComponentsInChildren<T>(bool includeInactive, List<T> results) { _Comp.Fill(this, _Comp.Way.Down, includeInactive, results); }
    public T[] GetComponentsInChildren<T>() { var r = new List<T>(); _Comp.All(this, typeof(T), _Comp.Way.Down, false, r); return _Comp.Arr(r); }
    public void GetComponentsInChildren<T>(List<T> results) { _Comp.Fill(this, _Comp.Way.Down, false, results); }
    [Rva(0x6ecfde0)] public Component[] GetComponentsInParent(Type type) { var r = new List<Component>(); _Comp.All(this, type, _Comp.Way.Up, false, r); return _Comp.Arr(r); }
    [Rva(0x6ecfdf0)] public Component[] GetComponentsInParent(Type type, bool includeInactive) { var r = new List<Component>(); _Comp.All(this, type, _Comp.Way.Up, includeInactive, r); return _Comp.Arr(r); }
    public void GetComponentsInParent<T>(bool includeInactive, List<T> results) { _Comp.Fill(this, _Comp.Way.Up, includeInactive, results); }
    public T[] GetComponentsInParent<T>(bool includeInactive) { var r = new List<T>(); _Comp.All(this, typeof(T), _Comp.Way.Up, includeInactive, r); return _Comp.Arr(r); }
    public T[] GetComponentsInParent<T>() { var r = new List<T>(); _Comp.All(this, typeof(T), _Comp.Way.Up, false, r); return _Comp.Arr(r); }
    public bool TryGetComponent<T>(out T component) { component = (T)_Find(typeof(T)); return component != null; }
    [Rva(0x6ed04f0)] public bool TryGetComponent(Type type, out Component component) { component = _Comp.First<Component>(this, type, _Comp.Way.Here, true); return component is not null; }
    [Rva(0x6ed04a0)] public Component TryGetComponentInternal(Type type) { throw new NoImpl(0x6ed04a0); }
    [Rva(0x6ed0440)] public void TryGetComponentFastPath(Type type, nint oneFurtherThanResultValue) { throw new NoImpl(0x6ed0440); }
    [Rva(0x6ecf9f0)] public static GameObject FindWithTag(string tag) { throw new NoImpl(0x6ecf9f0); }
    [Rva(0x6ed01c0)] public void SendMessageUpwards(string methodName, SendMessageOptions options) { throw new NoImpl(0x6ed01c0); }
    [Rva(0x6ed0340)] public void SendMessage(string methodName, SendMessageOptions options) { if (_Life.Message == null) throw new NoImpl(0x6ed0340); _Life.Message(this, methodName, null, false, options); }
    [Rva(0x6ecf840)] public void BroadcastMessage(string methodName, SendMessageOptions options) { if (_Life.Message == null) throw new NoImpl(0x6ecf840); _Life.Message(this, methodName, null, true, options); }
    [Rva(0x6ecf740)] public Component AddComponentInternal(string className) { throw new NoImpl(0x6ecf740); }
    [Rva(0x6ecf790)] public Component Internal_AddComponentWithType(Type componentType) { return _Life.AddComponent == null ? throw new NoImpl(0x6ecf790) : _Life.AddComponent(this, componentType); }
    [Rva(0x6ecf790)] public Component AddComponent(Type componentType) { return Internal_AddComponentWithType(componentType); }
    public T AddComponent<T>() where T : Component { return (T)Internal_AddComponentWithType(typeof(T)); }
    [Rva(0x6ed03f0)] public void SetActive(bool value) { if (_active == value) return; _active = value; var p = _transform?._parent; _Refresh(p is null || p._go is null || p._go._inHierarchy); }
    [Rva(0x6ed03a0)] public void SetActiveRecursively(bool state) { throw new NoImpl(0x6ed03a0); }
    [Rva(0x6ecf960)] public bool CompareTag(string tag) { return _tag == tag; }
    [Rva(0x6ecf9f0)] public static GameObject FindGameObjectWithTag(string tag) { throw new NoImpl(0x6ecf9f0); }
    [Rva(0x6ecfa30)] public static GameObject[] FindGameObjectsWithTag(string tag) { throw new NoImpl(0x6ecfa30); }
    [Rva(0x6ed00a0)] public void SendMessageUpwards(string methodName, object value, SendMessageOptions options) { throw new NoImpl(0x6ed00a0); }
    [Rva(0x6ed0160)] public void SendMessageUpwards(string methodName, object value) { throw new NoImpl(0x6ed0160); }
    [Rva(0x6ed0110)] public void SendMessageUpwards(string methodName) { throw new NoImpl(0x6ed0110); }
    [Rva(0x6ed0220)] public void SendMessage(string methodName, object value, SendMessageOptions options) { if (_Life.Message == null) throw new NoImpl(0x6ed0220); _Life.Message(this, methodName, value, false, options); }
    [Rva(0x6ed02e0)] public void SendMessage(string methodName, object value) { if (_Life.Message == null) throw new NoImpl(0x6ed02e0); _Life.Message(this, methodName, value, false, SendMessageOptions.RequireReceiver); }
    [Rva(0x6ed0290)] public void SendMessage(string methodName) { if (_Life.Message == null) throw new NoImpl(0x6ed0290); _Life.Message(this, methodName, null, false, SendMessageOptions.RequireReceiver); }
    [Rva(0x6ecf8a0)] public void BroadcastMessage(string methodName, object parameter, SendMessageOptions options) { if (_Life.Message == null) throw new NoImpl(0x6ecf8a0); _Life.Message(this, methodName, parameter, true, options); }
    [Rva(0x6ecf7e0)] public void BroadcastMessage(string methodName, object parameter) { if (_Life.Message == null) throw new NoImpl(0x6ecf7e0); _Life.Message(this, methodName, parameter, true, SendMessageOptions.RequireReceiver); }
    [Rva(0x6ecf910)] public void BroadcastMessage(string methodName) { if (_Life.Message == null) throw new NoImpl(0x6ecf910); _Life.Message(this, methodName, null, true, SendMessageOptions.RequireReceiver); }
    [Rva(0x6ed0610)] public GameObject(string name) { if (_Life.AddComponent == null) throw new NoImpl(0x6ed0610); _Born(name); }
    [Rva(0x6ed0790)] public GameObject() { if (_Life.AddComponent == null) throw new NoImpl(0x6ed0790); _Born("New Game Object"); }
    [Rva(0x6ed0690)] public GameObject(string name, Type[] components) { if (_Life.AddComponent == null) throw new NoImpl(0x6ed0690); _Born(name); foreach (var t in components) Internal_AddComponentWithType(t); }
    [Rva(0x6ed0050)] public static void Internal_CreateGameObject(GameObject self, string name) { throw new NoImpl(0x6ed0050); }
    [Rva(0x6ecfa70)] public static GameObject Find(string name) { throw new NoImpl(0x6ecfa70); }
}
