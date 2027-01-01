using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.UI;

public abstract partial class UIStateNode : MonoBehaviour, IUIStateNode, StateMachine.IStateNode
{
    public bool isActiveNode
    {
        [Rva(0x139bd10)] [Visual] get { return default; }
    }
    public virtual bool enablePause
    {
        [Rva(0x138cbe0)] [Visual] get { return default; }
    }
    public virtual bool enableSpeedSwitch
    {
        [Rva(0x138cd00)] [Visual] get { return default; }
    }
    public virtual bool enableShowRange
    {
        [Rva(0x138cca0)] [Visual] get { return default; }
    }
    public virtual bool enablePerspectiveCanvas
    {
        [Rva(0x138cc40)] [Visual] get { return default; }
    }
    public virtual bool enableBackpress
    {
        [Rva(0x139bc50)] [Visual] get { return default; }
    }
    public virtual bool enableCameraDrag
    {
        [Rva(0x139bcb0)] [Visual] get { return default; }
    }
    public abstract UIStateEnum uiState { get; }
    public UIStateMachine stateMachine { get; set; }
    [Rva(0x139baf0)] [Visual] public virtual void OnInit(UIStateEnum state, UIStateMachine stateMachine) { }
    [Rva(0x139b9d0)] [Visual] public virtual void OnEnter(int lastState) { }
    public abstract void OnTick(FP deltaTime);
    [Rva(0x139ba60)] [Visual] public virtual void OnExit(int nextState) { }
    [Rva(0x139b960)] [Visual] public virtual bool CheckSwitchOut(int nextState) { return default; }
    [Rva(0x139bbf0)] [Visual] public UIStateNode() { }
}
