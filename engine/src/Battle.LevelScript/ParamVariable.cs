using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public abstract partial class ParamVariable
{
    public string m_scriptPtr;
    public static uint s_globalCounter;
    public string m_key;
    public Action<ParamVariable, ParamVariable> raiseOnBBVariableChangedEvent;

    public bool hasOnBBVariableChangedEvent
    {
        [Rva(0xd7d840)] get { return raiseOnBBVariableChangedEvent != null; }
    }
    public uint instanceUid { get; set; }
    public string key { get; set; }
    public ParamRealType realType { get; set; }
    public ParamValueType valueType { get; set; }
    public abstract Type type { get; }
    public abstract object rawValue { get; set; }
    public abstract void RawSetValue(ParamVariable other);
    public abstract ParamVariable Copy();
    [Rva(0xd7d410)] public virtual void OnAllocate() { instanceUid = unchecked(++s_globalCounter); Clear(); }
    [Rva(0xd7d3f0)] public void InvokeOnBBVariableChangedEvent(ParamVariable oldVar, ParamVariable newVar) { throw new NoImpl(0xd7d3f0); }
    [Rva(0xd7d4d0)] public void SetupOnBBVariableChangedEventForLevelScript(string scriptPtr, string key) { throw new NoImpl(0xd7d4d0); }
    [Rva(0xd7d4c0)] public void SetUpOnTempValueChangedEventForUI(Action<ParamVariable, ParamVariable> fuction) { throw new NoImpl(0xd7d4c0); }
    [Rva(0xd7d590)] public void _RaiseOnBBVariableChangedEvent(ParamVariable oldVar, ParamVariable newVar) { throw new NoImpl(0xd7d590); }
    [Rva(0xd7d3b0)] public virtual void Clear() { key = null; realType = default; valueType = default; raiseOnBBVariableChangedEvent = null; }
    [Rva(0xd7d480)] public void OnRecycle() { instanceUid = 0; Clear(); }
    [Rva(0x52acc0)] public ParamVariable() { }
}
