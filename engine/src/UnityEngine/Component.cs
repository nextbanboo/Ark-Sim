using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Component : Object
{
    public Transform transform
    {
        [Rva(0x6ecdcf0)] get { return this as Transform ?? _go._transform; }
    }
    public GameObject gameObject
    {
        [Rva(0x6ecdc40)] get { return _go; }
    }
    public string tag
    {
        [Rva(0x6ecdc80)] get { return _go._tag; }
        [Rva(0x6ecdd30)] set { throw new NoImpl(0x6ecdd30); }
    }
    [Rva(0x6ecd480)] public Component GetComponent(Type type) { return (Component)_go._Find(type); }
    [Rva(0x6ecd1b0)] public void GetComponentFastPath(Type type, nint oneFurtherThanResultValue) { throw new NoImpl(0x6ecd1b0); }
    public T GetComponent<T>() { return (T)_go._Find(typeof(T)); }
    [Rva(0x6ecdaf0)] public bool TryGetComponent(Type type, out Component component) { component = _Comp.First<Component>(_go, type, _Comp.Way.Here, true); return component is not null; }
    public bool TryGetComponent<T>(out T component) { component = (T)_go._Find(typeof(T)); return component != null; }
    [Rva(0x6ecd430)] public Component GetComponent(string type) { throw new NoImpl(0x6ecd430); }
    [Rva(0x6ecd290)] public Component GetComponentInChildren(Type t, bool includeInactive) { return _Comp.First<Component>(_go, t, _Comp.Way.Down, includeInactive); }
    [Rva(0x6ecd210)] public Component GetComponentInChildren(Type t) { return _Comp.First<Component>(_go, t, _Comp.Way.Down, false); }
    public T GetComponentInChildren<T>(bool includeInactive) { return _Comp.First<T>(_go, typeof(T), _Comp.Way.Down, includeInactive); }
    public T GetComponentInChildren<T>() { return _Comp.First<T>(_go, typeof(T), _Comp.Way.Down, false); }
    [Rva(0x6ecd560)] public Component[] GetComponentsInChildren(Type t, bool includeInactive) { var r = new List<Component>(); _Comp.All(_go, t, _Comp.Way.Down, includeInactive, r); return _Comp.Arr(r); }
    [Rva(0x6ecd5d0)] public Component[] GetComponentsInChildren(Type t) { var r = new List<Component>(); _Comp.All(_go, t, _Comp.Way.Down, false, r); return _Comp.Arr(r); }
    public T[] GetComponentsInChildren<T>(bool includeInactive) { var r = new List<T>(); _Comp.All(_go, typeof(T), _Comp.Way.Down, includeInactive, r); return _Comp.Arr(r); }
    public void GetComponentsInChildren<T>(bool includeInactive, List<T> result) { _Comp.Fill(_go, _Comp.Way.Down, includeInactive, result); }
    public T[] GetComponentsInChildren<T>() { var r = new List<T>(); _Comp.All(_go, typeof(T), _Comp.Way.Down, false, r); return _Comp.Arr(r); }
    public void GetComponentsInChildren<T>(List<T> results) { _Comp.Fill(_go, _Comp.Way.Down, false, results); }
    [Rva(0x6ecd3a0)] public Component GetComponentInParent(Type t, bool includeInactive) { return _Comp.First<Component>(_go, t, _Comp.Way.Up, includeInactive); }
    [Rva(0x6ecd320)] public Component GetComponentInParent(Type t) { return _Comp.First<Component>(_go, t, _Comp.Way.Up, false); }
    public T GetComponentInParent<T>(bool includeInactive) { return _Comp.First<T>(_go, typeof(T), _Comp.Way.Up, includeInactive); }
    public T GetComponentInParent<T>() { return _Comp.First<T>(_go, typeof(T), _Comp.Way.Up, false); }
    [Rva(0x6ecd630)] public Component[] GetComponentsInParent(Type t, bool includeInactive) { var r = new List<Component>(); _Comp.All(_go, t, _Comp.Way.Up, includeInactive, r); return _Comp.Arr(r); }
    [Rva(0x6ecd6a0)] public Component[] GetComponentsInParent(Type t) { var r = new List<Component>(); _Comp.All(_go, t, _Comp.Way.Up, false, r); return _Comp.Arr(r); }
    public T[] GetComponentsInParent<T>(bool includeInactive) { var r = new List<T>(); _Comp.All(_go, typeof(T), _Comp.Way.Up, includeInactive, r); return _Comp.Arr(r); }
    public void GetComponentsInParent<T>(bool includeInactive, List<T> results) { _Comp.Fill(_go, _Comp.Way.Up, includeInactive, results); }
    public T[] GetComponentsInParent<T>() { var r = new List<T>(); _Comp.All(_go, typeof(T), _Comp.Way.Up, false, r); return _Comp.Arr(r); }
    [Rva(0x6ecd700)] public Component[] GetComponents(Type type) { var r = new List<Component>(); _Comp.All(_go, type, _Comp.Way.Here, true, r); return _Comp.Arr(r); }
    [Rva(0x6ecd500)] public void GetComponentsForListInternal(Type searchType, object resultList) { throw new NoImpl(0x6ecd500); }
    [Rva(0x6ecd500)] public void GetComponents(Type type, List<Component> results) { _Comp.All(_go, type, _Comp.Way.Here, true, results); }
    public void GetComponents<T>(List<T> results) { _Comp.Fill(_go, _Comp.Way.Here, true, results); }
    public T[] GetComponents<T>() { var r = new List<T>(); _Comp.All(_go, typeof(T), _Comp.Way.Here, true, r); return _Comp.Arr(r); }
    [Rva(0x6ecd130)] public bool CompareTag(string tag) { return _go._tag == tag; }
    [Rva(0x6ecd7f0)] public void SendMessageUpwards(string methodName, object value, SendMessageOptions options) { throw new NoImpl(0x6ecd7f0); }
    [Rva(0x6ecd910)] public void SendMessageUpwards(string methodName, object value) { throw new NoImpl(0x6ecd910); }
    [Rva(0x6ecd860)] public void SendMessageUpwards(string methodName) { throw new NoImpl(0x6ecd860); }
    [Rva(0x6ecd8b0)] public void SendMessageUpwards(string methodName, SendMessageOptions options) { throw new NoImpl(0x6ecd8b0); }
    [Rva(0x6ecd9e0)] public void SendMessage(string methodName, object value) { if (_Life.Message == null) throw new NoImpl(0x6ecd9e0); _Life.Message(_go, methodName, value, false, SendMessageOptions.RequireReceiver); }
    [Rva(0x6ecda40)] public void SendMessage(string methodName) { if (_Life.Message == null) throw new NoImpl(0x6ecda40); _Life.Message(_go, methodName, null, false, SendMessageOptions.RequireReceiver); }
    [Rva(0x6ecd970)] public void SendMessage(string methodName, object value, SendMessageOptions options) { if (_Life.Message == null) throw new NoImpl(0x6ecd970); _Life.Message(_go, methodName, value, false, options); }
    [Rva(0x6ecda90)] public void SendMessage(string methodName, SendMessageOptions options) { if (_Life.Message == null) throw new NoImpl(0x6ecda90); _Life.Message(_go, methodName, null, false, options); }
    [Rva(0x6ecd070)] public void BroadcastMessage(string methodName, object parameter, SendMessageOptions options) { if (_Life.Message == null) throw new NoImpl(0x6ecd070); _Life.Message(_go, methodName, parameter, true, options); }
    [Rva(0x6eccfb0)] public void BroadcastMessage(string methodName, object parameter) { if (_Life.Message == null) throw new NoImpl(0x6eccfb0); _Life.Message(_go, methodName, parameter, true, SendMessageOptions.RequireReceiver); }
    [Rva(0x6ecd0e0)] public void BroadcastMessage(string methodName) { if (_Life.Message == null) throw new NoImpl(0x6ecd0e0); _Life.Message(_go, methodName, null, true, SendMessageOptions.RequireReceiver); }
    [Rva(0x6ecd010)] public void BroadcastMessage(string methodName, SendMessageOptions options) { if (_Life.Message == null) throw new NoImpl(0x6ecd010); _Life.Message(_go, methodName, null, true, options); }
    [Rva(0x6ecce70)] public Component() { }
}
