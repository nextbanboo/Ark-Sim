using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class MonoBehaviour : Behaviour
{
    public bool useGUILayout
    {
        [Rva(0x6ed53c0)] get { throw new NoImpl(0x6ed53c0); }
        [Rva(0x6ed5450)] set { throw new NoImpl(0x6ed5450); }
    }
    [Rva(0x6ed49b0)] public bool IsInvoking() { throw new NoImpl(0x6ed49b0); }
    [Rva(0x6ed48e0)] public void CancelInvoke() { throw new NoImpl(0x6ed48e0); }
    [Rva(0x6ed4b30)] public void Invoke(string methodName, float time) { throw new NoImpl(0x6ed4b30); }
    [Rva(0x6ed4a60)] public void InvokeRepeating(string methodName, float time, float repeatRate) { throw new NoImpl(0x6ed4a60); }
    [Rva(0x6ed4920)] public void CancelInvoke(string methodName) { throw new NoImpl(0x6ed4920); }
    [Rva(0x6ed4b90)] public bool IsInvoking(string methodName) { throw new NoImpl(0x6ed4b90); }
    [Rva(0x6ed4df0)] public Coroutine StartCoroutine(string methodName) { throw new NoImpl(0x6ed4df0); }
    [Rva(0x6ed4f20)] public Coroutine StartCoroutine(string methodName, object value) { throw new NoImpl(0x6ed4f20); }
    [Rva(0x6ed4cd0)] public Coroutine StartCoroutine(IEnumerator routine) { if (_Life.Start == null) throw new NoImpl(0x6ed4cd0); return _Life.Start(this, routine); }
    [Rva(0x6ed4cd0)] public Coroutine StartCoroutine_Auto(IEnumerator routine) { throw new NoImpl(0x6ed4cd0); }
    [Rva(0x6ed52a0)] public void StopCoroutine(IEnumerator routine) { if (_Life.StopIt == null) throw new NoImpl(0x6ed52a0); _Life.StopIt(this, routine); }
    [Rva(0x6ed5180)] public void StopCoroutine(Coroutine routine) { if (_Life.Stop == null) throw new NoImpl(0x6ed5180); _Life.Stop(this, routine); }
    [Rva(0x6ed5130)] public void StopCoroutine(string methodName) { throw new NoImpl(0x6ed5130); }
    [Rva(0x6ed5050)] public void StopAllCoroutines() { _Life.StopAll?.Invoke(this); }
    [Rva(0x6ed5400)] public static void print(object message) { throw new NoImpl(0x6ed5400); }
    [Rva(0x6ed48e0)] public static void Internal_CancelInvokeAll(MonoBehaviour self) { throw new NoImpl(0x6ed48e0); }
    [Rva(0x6ed49b0)] public static bool Internal_IsInvokingAll(MonoBehaviour self) { throw new NoImpl(0x6ed49b0); }
    [Rva(0x6ed49f0)] public static void InvokeDelayed(MonoBehaviour self, string methodName, float time, float repeatRate) { throw new NoImpl(0x6ed49f0); }
    [Rva(0x6ed4920)] public static void CancelInvoke(MonoBehaviour self, string methodName) { throw new NoImpl(0x6ed4920); }
    [Rva(0x6ed4b90)] public static bool IsInvoking(MonoBehaviour self, string methodName) { throw new NoImpl(0x6ed4b90); }
    [Rva(0x6ed4be0)] public static bool IsObjectMonoBehaviour(Object obj) { throw new NoImpl(0x6ed4be0); }
    [Rva(0x6ed4c70)] public Coroutine StartCoroutineManaged(string methodName, object value) { throw new NoImpl(0x6ed4c70); }
    [Rva(0x6ed4c20)] public Coroutine StartCoroutineManaged2(IEnumerator enumerator) { throw new NoImpl(0x6ed4c20); }
    [Rva(0x6ed50e0)] public void StopCoroutineManaged(Coroutine routine) { throw new NoImpl(0x6ed50e0); }
    [Rva(0x6ed5090)] public void StopCoroutineFromEnumeratorManaged(IEnumerator routine) { throw new NoImpl(0x6ed5090); }
    [Rva(0x6ed4970)] public string GetScriptClassName() { throw new NoImpl(0x6ed4970); }
    [Rva(0x6ecce70)] public MonoBehaviour() { }
}
