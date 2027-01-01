using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ActionContext : ParamBlackboard
{
    public static uint s_globalCounter;
    public static HashSet<ObjectPtr<ActionExecutor>> DOUBLE_BUFFER_SET;
    public LevelScriptRuntime levelScriptRuntime;
    public List<IParamBindable> m_paramList;
    public HashSet<ObjectPtr<ActionExecutor>> executorPtrSet;
    public ObjectPtr<ActionExecutor> currentActionExecutor;

    [Rva(0xd537c0)] public static ActionContext NewContext() { throw new NoImpl(0xd537c0); }
    [Rva(0xd53960)] public override void OnRecycle() { throw new NoImpl(0xd53960); }
    [Rva(0xd53730)] public void AddExecutor(ActionExecutor executor) { throw new NoImpl(0xd53730); }
    [Rva(0xd538d0)] public void OnActionExecutorStart(ActionExecutor executor) { throw new NoImpl(0xd538d0); }
    [Rva(0xd53d20)] public void SetupNodeBinding(LevelScriptRuntime map) { throw new NoImpl(0xd53d20); }
    [Rva(0xd53c80)] public void SetActionMap(LevelScriptRuntime value) { throw new NoImpl(0xd53c80); }
    public bool TryGetGetter<T>(int id, out PureGetter<T> getter) { throw new NoImpl(0x0); }
    [Rva(0xd53d50)] public void _DoParamBind(LevelScriptRuntime data) { throw new NoImpl(0xd53d50); }
    [Rva(0xd54380)] public ActionContext() { throw new NoImpl(0xd54380); }
    static ActionContext() { } // .cctor 0xd542d0: static data is imported from original memory
}
