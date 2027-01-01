using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.LevelScript;

public partial class LevelScriptActionBase : LevelScriptNodeBase
{
    public int nextId;
    public bool m_finishNodeId;
    public int m_nextID;
    public int m_reservedID;
    public float m_delayToNext;
    public List<int> m_extraSubNodeIdList;

    public virtual ExecutePolicy executePolicy
    {
        [Rva(0xd71b70)] get { throw new NoImpl(0xd71b70); }
    }
    [Rva(0xd71970)] public void SetResultReservedID(int value) { m_reservedID = value; }
    [Rva(0xd71800)] public void SetResultDelayToNext(float value) { m_delayToNext = value; }
    [Rva(0xd71870)] public void SetResultLaunchSubNodeId(int value) { throw new NoImpl(0xd71870); }
    [Rva(0xd71900)] public void SetResultNextId(int value) { m_nextID = value; }
    [Rva(0xd713f0)] public int GetResultReservedID() { return m_reservedID; }
    [Rva(0xd71390)] public int GetResultNextID() { return m_nextID; }
    [Rva(0xd71450)] public List<int> GetResultSubENodeIdListAdd() { return m_extraSubNodeIdList; }
    [Rva(0xd71330)] public bool GetResultFinishNodeId() { return m_finishNodeId; }
    [Rva(0xd712d0)] public float GetResulDelayToNext() { return m_delayToNext; }
    [Rva(0xd6e560)] public virtual bool Execute() { return true; }
    [Rva(0xd71570)] public void Pause() { throw new NoImpl(0xd71570); }
    [Rva(0xd716d0)] public void Resume() { throw new NoImpl(0xd716d0); }
    [Rva(0xd714b0)] public virtual void OnEnter() { }
    [Rva(0xd71510)] public virtual void OnExit() { }
    [Rva(0xd70c20)] public bool CheckCanExecute(bool previousResult) { throw new NoImpl(0xd70c20); }
    [Rva(0xd6e500)] public virtual void CollectParams(ref List<IParamBindable> paramList) { }
    [Rva(0xd70ef0)] public bool Enter() { throw new NoImpl(0xd70ef0); }
    [Rva(0xd70cf0)] public bool DoExecute() { throw new NoImpl(0xd70cf0); }
    [Rva(0xd719e0)] public void _ResetExecuteResult() { throw new NoImpl(0xd719e0); }
    [Rva(0xd710a0)] public void Exit() { throw new NoImpl(0xd710a0); }
    [Rva(0xd70b60)] public bool BeforeExit() { throw new NoImpl(0xd70b60); }
    [Rva(0xd71a70)] public LevelScriptActionBase() { throw new NoImpl(0xd71a70); }

    public enum ExecutePolicy
    {
        PREVIOUS_SUCCESS = 0,
        ALWAYS_EXECUTE = 1,
        PREVIOUS_FAILED = 2,
    }
}
