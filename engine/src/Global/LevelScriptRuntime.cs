using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class LevelScriptRuntime : Torappu.IReusableObject, Torappu.ObjectPool.IReusable, Torappu.IPtrObject
{
    public static uint s_globalCounter;
    public string key;
    public Dictionary<int, Torappu.Battle.LevelScript.LevelScriptNodeBase> nodeMap;
    public Dictionary<int, Torappu.Battle.LevelScript.ActionHeader> headerMap;
    public Dictionary<int, Torappu.Battle.LevelScript.LevelScriptActionBase> actionMap;
    public Dictionary<int, Torappu.Battle.LevelScript.GetterNodeBase> getterMap;
    public List<Torappu.ObjectPtr<Torappu.Battle.LevelScript.EventActionTrigger>> triggerList;
    public Torappu.Battle.LevelScript.ActionContext actionContext;
    public Torappu.Battle.LevelScriptData levelScriptData;

    public uint instanceUid { get; set; }
    [Rva(0x5478e0)] public static LevelScriptRuntime NewLevelScriptRuntime() { throw new NoImpl(0x5478e0); }
    [Rva(0x547ad0)] public void OnAllocate() { throw new NoImpl(0x547ad0); }
    [Rva(0x547b20)] public void OnRecycle() { throw new NoImpl(0x547b20); }
    [Rva(0x547ea0)] public void SetUp(Torappu.Battle.LevelScriptData data) { throw new NoImpl(0x547ea0); }
    [Rva(0x547e60)] public void ResetActionGraphParamBlackboard() { throw new NoImpl(0x547e60); }
    [Rva(0x5477b0)] public void Append(Torappu.Battle.LevelScript.LevelScriptActionBase action) { throw new NoImpl(0x5477b0); }
    [Rva(0x5484d0)] public bool TryGetActionNode(int id, out Torappu.Battle.LevelScript.LevelScriptActionBase result) { throw new NoImpl(0x5484d0); }
    [Rva(0x548640)] public bool TryGetNode(int id, out Torappu.Battle.LevelScript.LevelScriptNodeBase result) { throw new NoImpl(0x548640); }
    [Rva(0x548570)] public bool TryGetHeaderNode(int id, out Torappu.Battle.LevelScript.ActionHeader result) { throw new NoImpl(0x548570); }
    public bool TryGetGetterNode<T>(int id, out Torappu.Battle.LevelScript.PureGetter<T> result) { throw new NoImpl(0x0); }
    [Rva(0x547870)] public bool ContainsActionNode(int id) { throw new NoImpl(0x547870); }
    [Rva(0x547df0)] public void RegisterTriggerFromLevelScript() { throw new NoImpl(0x547df0); }
    [Rva(0x5486e0)] public LevelScriptRuntime() { throw new NoImpl(0x5486e0); }
}
