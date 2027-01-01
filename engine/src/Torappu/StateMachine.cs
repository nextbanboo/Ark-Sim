using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class StateMachine
{
    public const int DEFAULT_STATE = 0;
    public const int TERMINAL_STATE = -1;
    public Action<int> onStarted;
    public Action<int, int> onStateChanged;
    public Action<int> onTerminated;
    public bool m_switchLocked;
    public int m_defaultStateId;
    public Dictionary<int, IStateNode> m_states;
    public Queue<KeyValuePair<int, bool>> m_pendingQueue;
    public IBlackboard m_blackboard;

    public int currentStateId { get; set; }
    public IStateNode currentState { get; set; }
    public virtual string stateDebugString
    {
        [Rva(0x26a3080)] get { throw new NoImpl(0x26a3080); }
    }
    public virtual bool manageBlackboard
    {
        [Rva(0x5477a0)] get { return true; }
    }
    public bool isRunning
    {
        [Rva(0x26a3010)] get { return _CheckValidState(currentStateId); }
    }
    public bool isLocked
    {
        [Rva(0x726c30)] get { return m_switchLocked; }
    }
    [Rva(0x26a2710)] public void RegisterState(int stateId, IStateNode state, bool asDefault) { m_states.Add(stateId, state); if (asDefault || !_CheckValidState(m_defaultStateId)) m_defaultStateId = stateId; }
    [Rva(0x26a2830)] public void Start(int stateId) { m_pendingQueue.Clear(); if (manageBlackboard) m_blackboard?.OnReset(); onStarted?.Invoke(currentStateId); _SwitchStateInternal(stateId, true); }
    [Rva(0x26a2980)] public void Stop() { _SwitchStateInternal(TERMINAL_STATE, true); }
    [Rva(0x26a29a0)] public void Tick(FP deltaTime) { currentState?.OnTick(deltaTime); OnTick(deltaTime); }
    [Rva(0x26a2990)] public void SwitchState(int newStateId) { _SwitchStateInternal(newStateId, false); }
    [Rva(0x26a27d0)] public void SetDefaultState(int stateId) { if (_CheckValidState(stateId)) m_defaultStateId = stateId; }
    [Rva(0x53eba0)] public int GetDefaultState() { return m_defaultStateId; }
    [Rva(0x26a22d0)] public IStateNode GetStateNode(int stateId) { return m_states.TryGetValue(stateId, out IStateNode node) ? node : null; }
    [Rva(0x26a2f10)] public StateMachine(IBlackboard blackboard) { m_defaultStateId = -1; m_states = new Dictionary<int, IStateNode>(); m_pendingQueue = new Queue<KeyValuePair<int, bool>>(); m_blackboard = blackboard; }
    [Rva(0x26a2450)] public virtual void OnStateChanged(int newStateId, int oldStateId) { onStateChanged?.Invoke(newStateId, oldStateId); }
    [Rva(0x26a2350)] public virtual void OnStart() { if (manageBlackboard) m_blackboard?.OnReset(); onStarted?.Invoke(currentStateId); }
    [Rva(0x26a2590)] public virtual void OnTick(FP deltaTime) { if (manageBlackboard) m_blackboard?.OnTick(deltaTime); }
    [Rva(0x26a2470)] public virtual void OnTerminate(int lastStateId) { m_pendingQueue.Clear(); if (manageBlackboard) m_blackboard?.OnStop(); onTerminated?.Invoke(lastStateId); }
    [Rva(0x26a2b00)] public void _SwitchStateInternal(int newStateId, bool force) { if(newStateId==DEFAULT_STATE)newStateId=m_defaultStateId;if(m_switchLocked){m_pendingQueue.Enqueue(new KeyValuePair<int,bool>(newStateId,force));return;}m_switchLocked=true;try{if(newStateId==currentStateId||(!force&&!_CheckValidState(currentStateId)))return;if(currentState!=null){if(!force&&!currentState.CheckSwitchOut(newStateId))return;currentState.OnExit(newStateId);}int last=currentStateId;if(!_CheckValidState(newStateId)){currentStateId=TERMINAL_STATE;currentState=null;m_pendingQueue.Clear();if(manageBlackboard)m_blackboard?.OnStop();onTerminated?.Invoke(last);}else{currentStateId=newStateId;currentState=m_states[newStateId];currentState.OnEnter(last);OnStateChanged(newStateId,last);}}finally{_FinishSwitchState();} }
    [Rva(0x26a2a70)] public void _FinishSwitchState() { m_switchLocked = false; if (m_pendingQueue.Count > 0) { var next = m_pendingQueue.Dequeue(); _SwitchStateInternal(next.Key, next.Value); } }
    [Rva(0x26a2a00)] public bool _CheckValidState(int state) { if (state <= 0) return false; if (state == _sure) return true; if (!m_states.ContainsKey(state)) return false; _sure = state; return true; } int _sure; /* the one found last time. States are only ever registered, never removed */
    protected StateMachine() { } // Placeholder: for subclasses and for loading snapshots

    public partial interface IBlackboard
    {
        void OnReset();
        void OnTick(FP deltaTime);
        void OnStop();
    }

    public partial interface IStateNode
    {
        bool isActiveNode { get; }
        void OnEnter(int lastState);
        void OnExit(int nextState);
        void OnTick(FP deltaTime);
        bool CheckSwitchOut(int nextState);
    }
}
