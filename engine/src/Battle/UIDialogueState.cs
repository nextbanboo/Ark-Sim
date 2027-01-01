using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class UIDialogueState : Torappu.Battle.UI.UIStateNode
{
    public GameObject _dialogueGroup;
    public Torappu.Battle.Dialog.DialogPanel _dialogPanel;
    public Torappu.Battle.Dialog.BattleDialogParam m_stateParam;
    public SpeedLevel m_cachedSpeedLevel;
    public int m_cachedMaxCostOffset;
    public Torappu.Battle.Dialog.DialogPanel m_dialogPanel;

    public override bool enablePause
    {
        [Rva(0xb69de0)] get { return false; }
    }
    public override bool enableSpeedSwitch
    {
        [Rva(0xb69e40)] get { return false; }
    }
    public override bool enableBackpress
    {
        [Rva(0xb69d80)] get { return false; }
    }
    public Torappu.Battle.Dialog.DialogPanel panel
    {
        [Rva(0xb69ea0)] get { return _dialogPanel; }
    }
    public override Torappu.Battle.UI.UIStateEnum uiState
    {
        [Rva(0xb69f00)] get { throw new NoImpl(0xb69f00); }
    }
    [Rva(0xb69870)] public override void OnInit(Torappu.Battle.UI.UIStateEnum state, Torappu.Battle.UI.UIStateMachine stateMachine) { throw new NoImpl(0xb69870); }
    [Rva(0xb693c0)] public override void OnEnter(int lastState) { throw new NoImpl(0xb693c0); }
    [Rva(0xb69c60)] public override void OnTick(FP deltaTime) { }
    [Rva(0xb69670)] public override void OnExit(int nextState) { throw new NoImpl(0xb69670); }
    [Rva(0xb69d20)] public UIDialogueState() { throw new NoImpl(0xb69d20); }

    public sealed partial class __c
    {
        public static __c __9;
        public static System.Action __9__16_0;

        static __c() { } // .cctor 0xb83130: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0xb830c0)] public void _OnInit_b__16_0() { throw new NoImpl(0xb830c0); }
    }
}
