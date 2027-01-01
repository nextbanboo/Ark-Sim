using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public abstract partial class StateMachineBehaviour : ScriptableObject
{
    [Rva(0x527f60)] [Visual] public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateMachineEnter(Animator animator, int stateMachinePathHash) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateMachineExit(Animator animator, int stateMachinePathHash) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateMachineEnter(Animator animator, int stateMachinePathHash, UnityEngine.Animations.AnimatorControllerPlayable controller) { }
    [Rva(0x527f60)] [Visual] public virtual void OnStateMachineExit(Animator animator, int stateMachinePathHash, UnityEngine.Animations.AnimatorControllerPlayable controller) { }
    [Rva(0x536730)] [Visual] public StateMachineBehaviour() { }
}
