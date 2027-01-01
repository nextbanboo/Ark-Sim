using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ParamBlackboard : IReusableObject, Torappu.ObjectPool.IReusable, IPtrObject
{
    public static uint s_globalCounter;
    public Dictionary<string, ParamVariable> variableDict;
    public static ScopeStack<ParamBlackboard> s_scopeStack;
    public static System.Text.StringBuilder s_stringBuilder;

    public uint instanceUid { get; set; }
    public static ScopeStack<ParamBlackboard> scopeStack
    {
        [Rva(0xd69f50)] get { throw new NoImpl(0xd69f50); }
    }
    public static ParamBlackboard current
    {
        [Rva(0xd69f00)] get { throw new NoImpl(0xd69f00); }
    }
    [Rva(0xd69360)] public virtual void OnAllocate() { instanceUid = unchecked(++s_globalCounter); variableDict.Clear(); }
    [Rva(0xd693d0)] public virtual void OnRecycle() { foreach (var pair in variableDict) ParamVariablePool.Recycle(pair.Value); instanceUid = 0; variableDict.Clear(); }
    [Rva(0xd69530)] public static ScopeStack<ParamBlackboard>.Scope<ParamBlackboard> PushContext(ParamBlackboard context) { throw new NoImpl(0xd69530); }
    [Rva(0x527f60)] public virtual void OnPushContext() { }
    [Rva(0x527f60)] public virtual void OnPopContext() { }
    public void SetValue<T>(string key, T value) { GetParamVariableOrNewOne<T>(key).SetValue(value); }
    public void SetValue<T>(PropertyPath path, T value) { throw new NoImpl(0x0); }
    public void SetValue<T>(PropertyPath path, List<T> value) { throw new NoImpl(0x0); }
    public T GetValue<T>(string key, T defaultValue, bool showWarning) { throw new NoImpl(0x0); }
    [Rva(0xd696e0)] public void SetVariable(List<ParamKeyValue> paramList, bool isServerOperate) { throw new NoImpl(0xd696e0); }
    [Rva(0xd695c0)] public void SetVariable(ParamKeyValue paramKeyValue, bool isServerOperate) { throw new NoImpl(0xd695c0); }
    [Rva(0xd698f0)] public void SetVariable(string key, ParamVariable variable, bool isServerOperate) { throw new NoImpl(0xd698f0); }
    [Rva(0xd69190)] public void AssignVariable(string key, ParamVariable variable) { throw new NoImpl(0xd69190); }
    [Rva(0xd69200)] public ParamVariable GetParamVariableOrNewOne(string key, Type type) { throw new NoImpl(0xd69200); }
    public ParamVariable<T> GetParamVariableOrNewOne<T>(string key) { return variableDict.TryGetValue(key, out var v) && v is ParamVariable<T> t ? t : NewParamVariable<T>(key, default); }
    [Rva(0xd692e0)] public ParamVariable NewParamVariable(string key, Type type) { throw new NoImpl(0xd692e0); }
    public ParamVariable<T> NewParamVariable<T>(string key, T value) { var v = ParamVariablePool<T>.Allocate(true); v.key = key; v.value = value; variableDict[key] = v; return v; }
    [Rva(0xd69dc0)] public bool TryGetVariable(string key, out ParamVariable value, bool showWarning) { throw new NoImpl(0xd69dc0); }
    public bool TryGetValue<T>(string key, out T value, bool showWarning, bool allowConvert) { throw new NoImpl(0x0); }
    public bool TryGetValue<T>(PropertyPath path, out T value, bool showWarning, bool allowConvert) { throw new NoImpl(0x0); }
    public bool TryGetValue<T>(PropertyPath path, out List<T> value, bool showWarning) { throw new NoImpl(0x0); }
    [Rva(0xd699f0)] public override string ToString() { throw new NoImpl(0xd699f0); }
    [Rva(0xd69e70)] public ParamBlackboard() { throw new NoImpl(0xd69e70); }
}
