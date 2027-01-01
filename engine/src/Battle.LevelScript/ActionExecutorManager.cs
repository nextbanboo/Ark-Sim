using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class ActionExecutorManager
{
    public List<ObjectPtr<ActionExecutor>> m_subExecutorList;

    [Rva(0xd54950)] public ActionExecutor Run(LevelScriptActionBase action, EventParams eventParams, System.Action onFinishCallback, bool needRecycle) { throw new NoImpl(0xd54950); }
    [Rva(0xd546b0)] public ActionExecutor Run(ActionContext context, int startNodeID, EventParams eventParams, System.Action onFinishCallback, bool needRecycle, ActionExecutor parent) { throw new NoImpl(0xd546b0); }
    [Rva(0xd54c60)] public void Tick(FP deltaTime) { for (int i=m_subExecutorList.Count - 1; i>=0; --i) { var pointer=m_subExecutorList[i]; var ex=pointer.Lock(); if (ex == null) { m_subExecutorList.RemoveAt(i); continue; } if (!ex.isFinished) { ex.Tick(deltaTime); if (!pointer.isValid) { m_subExecutorList.RemoveAt(i); continue; } if (!ex.isFinished) continue; } ex.Dispose(); m_subExecutorList.RemoveAt(i); } for (int i=m_subExecutorList.Count - 1; i>=0; --i) { var ex=m_subExecutorList[i].Lock(); if (ex != null) ex.ticked = false; } }
    [Rva(0xd54450)] public void OnInit() { }
    [Rva(0xd544b0)] public void OnRelease() { throw new NoImpl(0xd544b0); }
    [Rva(0xd54510)] public void ReleaseAllExecutor() { throw new NoImpl(0xd54510); }
    [Rva(0xd54e60)] public ActionExecutorManager() { throw new NoImpl(0xd54e60); }
}
