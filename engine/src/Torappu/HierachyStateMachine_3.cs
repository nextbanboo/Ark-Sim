using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HierachyStateMachine<StateType, DataType, BlackboardType> : StateMachine where StateType : struct where BlackboardType : class, StateMachine.IBlackboard
{
    public DataType data { get; set; }
    public BlackboardType blackboard
    {
        get { return (BlackboardType)m_blackboard; }
    }
    public override string stateDebugString
    {
        get { throw new NoImpl(0x0); }
    }
    public override bool manageBlackboard
    {
        get { return true; }
    }
    public HierachyStateMachine(DataType data, BlackboardType blackboard) : base(blackboard) { this.data = data; }
    public void SwitchState(StateType toState) { base.SwitchState(UnityEngine._Enum.Int(toState)); }
    public void RegisterState(StateType state, HierachyStateMachine<StateType, DataType, BlackboardType>.StateNode stateNode, bool asDefault) { base.RegisterState(UnityEngine._Enum.Int(state), stateNode, asDefault); stateNode.OnInit(this); }
    protected HierachyStateMachine() { } // Placeholder: for subclasses and for loading snapshots

    public partial class StateNode : IStateNode
    {
        public HierachyStateMachine<StateType, DataType, BlackboardType> m_stateMachine;

        public bool isActiveNode
        {
            get { return m_stateMachine != null && m_stateMachine.currentState == this; }
        }
        public DataType data
        {
            get { return m_stateMachine.data; }
        }
        public BlackboardType blackboard
        {
            get { return m_stateMachine.blackboard; }
        }
        public HierachyStateMachine<StateType, DataType, BlackboardType> stateMachine
        {
            get { return m_stateMachine; }
        }
        public virtual void OnInit(HierachyStateMachine<StateType, DataType, BlackboardType> stateMachine) { m_stateMachine = stateMachine; }
        public virtual void OnEnter(int lastState) {  }
        public virtual void OnExit(int newState) {  }
        public virtual void OnTick(FP deltaTime) {  }
        public virtual bool CheckSwitchOut(int nextState) { return true; }
        public void SwitchState(StateType type) { m_stateMachine.SwitchState(type); }
        public StateNode() {  }
    }
}
