using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class LevelScriptNodeBase
{
    public bool _releaseWhenExecutionFinished;
    public int _ID;

    public ActionContext context { get; set; }
    public ObjectPtr<ActionExecutor> executor { get; set; }
    public State state { get; set; }
    public int runTime { get; set; }
    [Rva(0xd759f0)] public void SetupExecutor(ActionExecutor executor) { throw new NoImpl(0xd759f0); }
    [Rva(0xd75430)] public EnterResult BeforeEnter() { throw new NoImpl(0xd75430); }
    [Rva(0xd75940)] public void SetupContext(ActionContext context) { this.context = context; }
    [Rva(0xd75720)] public virtual void DoClean() { }
    [Rva(0xd758e0)] public virtual void OnRelease() { }
    [Rva(0xd75780)] public void ExecutorFinished() { throw new NoImpl(0xd75780); }
    [Rva(0xd75540)] public void Clean() { throw new NoImpl(0xd75540); }
    [Rva(0xd75af0)] public override string ToString() { throw new NoImpl(0xd75af0); }
    [Rva(0xd75be0)] public LevelScriptNodeBase() { }

    public enum State
    {
        Default = 0,
        Running = 1,
        Error = 2,
    }

    public enum EnterResult
    {
        FirstTime = 0,
        Running = 1,
        BreakPoint = 2,
    }
}
