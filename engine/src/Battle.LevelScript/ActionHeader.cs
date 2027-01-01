using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ActionHeader : LevelScriptNodeBase
{
    public int nextId;
    public Param<bool> _validate;

    public virtual uint keyEnumFilter
    {
        [Rva(0xd6c990)] get { return 0; }
    }
    public virtual string keyFilter { get; }
    [Rva(0xd6c6a0)] public bool DoProcess(EventParams executorParams) { throw new NoImpl(0xd6c6a0); }
    [Rva(0xd6c610)] public virtual void CollectParams(ref List<IParamBindable> paramList) { throw new NoImpl(0xd6c610); }
    [Rva(0xd6c880)] public virtual bool Process(ParamBlackboard eventContext) { return true; }
    [Rva(0xd6c800)] public virtual void OnAfterLevelScriptTriggerRegistered(string scriptPtr, ActionContext scriptContext) { }
    [Rva(0xd6c8f0)] public ActionHeader() { throw new NoImpl(0xd6c8f0); }
}
