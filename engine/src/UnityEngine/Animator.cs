using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Animator : Behaviour
{
    public bool isHuman
    {
        [Rva(0x6e8c520)] [Visual] get { return default; }
    }
    public bool hasRootMotion
    {
        [Rva(0x6e8c4e0)] [Visual] get { return default; }
    }
    public AnimatorUpdateMode updateMode
    {
        [Rva(0x6e8c730)] [Visual] set { }
    }
    public int layerCount
    {
        [Rva(0x6e8c5a0)] [Visual] get { return default; }
    }
    public AnimatorControllerParameter[] parameters
    {
        [Rva(0x6e8c620)] [Visual] get { return default; }
    }
    public int parameterCount
    {
        [Rva(0x6e8c5e0)] [Visual] get { return default; }
    }
    public float speed
    {
        [Rva(0x6e8c6a0)] [Visual] get { return default; }
        [Rva(0x6e8c6e0)] [Visual] set { }
    }
    public RuntimeAnimatorController runtimeAnimatorController
    {
        [Rva(0x6e8c660)] [Visual] get { return default; }
    }
    public bool hasBoundPlayables
    {
        [Rva(0x6e8c4a0)] [Visual] get { return default; }
    }
    public Avatar avatar
    {
        [Rva(0x6e8c460)] [Visual] get { return default; }
    }
    public bool keepAnimatorStateOnDisable
    {
        [Rva(0x6e8c560)] [Visual] get { return default; }
    }
    public bool writeDefaultValuesOnDisable
    {
        [Rva(0x6e8c770)] [Visual] set { }
    }
    [Rva(0x6e8c230)] [Visual] public void SetFloat(string name, float value) { }
    [Rva(0x6e8b950)] [Visual] public bool GetBool(string name) { return default; }
    [Rva(0x6e8c1d0)] [Visual] public void SetBool(string name, bool value) { }
    [Rva(0x6e8c170)] [Visual] public void SetBool(int id, bool value) { }
    [Rva(0x6e8bb80)] [Visual] public int GetInteger(string name) { return default; }
    [Rva(0x6e8c2e0)] [Visual] public void SetInteger(string name, int value) { }
    [Rva(0x6e8c290)] [Visual] public void SetInteger(int id, int value) { }
    [Rva(0x6e8c380)] [Visual] public void SetTrigger(string name) { }
    [Rva(0x6e8c340)] [Visual] public void SetTrigger(int id) { }
    [Rva(0x6e8c120)] [Visual] public void ResetTrigger(string name) { }
    [Visual] public static T[] ConvertStateMachineBehaviour<T>(ScriptableObject[] rawObjects) where T : StateMachineBehaviour { return default; }
    [Visual] public T[] GetBehaviours<T>() where T : StateMachineBehaviour { return default; }
    [Rva(0x6e8be40)] [Visual] public ScriptableObject[] InternalGetBehaviours(Type type) { return default; }
    [Rva(0x6e8bbd0)] [Visual] public string GetLayerName(int layerIndex) { return default; }
    [Rva(0x6e8bc10)] [Visual] public float GetLayerWeight(int layerIndex) { return default; }
    [Rva(0x6e8b8f0)] [Visual] public void GetAnimatorStateInfo(int layerIndex, StateInfoIndex stateInfoIndex, out AnimatorStateInfo info) { info = default; }
    [Rva(0x6e8bae0)] [Visual] public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex) { return default; }
    [Rva(0x6e8bd50)] [Visual] public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex) { return default; }
    [Rva(0x6e8b820)] [Visual] public int GetAnimatorClipInfoCount(int layerIndex, bool current) { return default; }
    [Rva(0x6e8b9a0)] [Visual] public int GetCurrentAnimatorClipInfoCount(int layerIndex) { return default; }
    [Rva(0x6e8bc50)] [Visual] public int GetNextAnimatorClipInfoCount(int layerIndex) { return default; }
    [Rva(0x6e8baa0)] [Visual] public AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex) { return default; }
    [Rva(0x6e8b9f0)] [Visual] public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }
    [Rva(0x6e8b880)] [Visual] public void GetAnimatorClipInfoInternal(int layerIndex, bool isCurrent, object clips) { }
    [Rva(0x6e8bca0)] [Visual] public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }
    [Rva(0x6e8be90)] [Visual] public bool IsInTransition(int layerIndex) { return default; }
    [Rva(0x6e8bed0)] [Visual] public void Play(string stateName) { }
    [Rva(0x6e8bfb0)] [Visual] public void Play(string stateName, int layer, float normalizedTime) { }
    [Rva(0x6e8bf50)] [Visual] public void Play(int stateNameHash, int layer, float normalizedTime) { }
    [Rva(0x6e8c040)] [Visual] public void Play(int stateNameHash) { }
    [Rva(0x6e8bdf0)] [Visual] public bool HasState(int layerIndex, int stateID) { return default; }
    [Rva(0x6e8c3d0)] [Visual] public static int StringToHash(string name) { return default; }
    [Rva(0x6e8c230)] [Visual] public void SetFloatString(string name, float value) { }
    [Rva(0x6e8c1d0)] [Visual] public void SetBoolString(string name, bool value) { }
    [Rva(0x6e8c170)] [Visual] public void SetBoolID(int id, bool value) { }
    [Rva(0x6e8b950)] [Visual] public bool GetBoolString(string name) { return default; }
    [Rva(0x6e8c2e0)] [Visual] public void SetIntegerString(string name, int value) { }
    [Rva(0x6e8c290)] [Visual] public void SetIntegerID(int id, int value) { }
    [Rva(0x6e8bb80)] [Visual] public int GetIntegerString(string name) { return default; }
    [Rva(0x6e8c380)] [Visual] public void SetTriggerString(string name) { }
    [Rva(0x6e8c340)] [Visual] public void SetTriggerID(int id) { }
    [Rva(0x6e8c120)] [Visual] public void ResetTriggerString(string name) { }
    [Rva(0x6e8c410)] [Visual] public void Update(float deltaTime) { }
    [Rva(0x6e8c090)] [Visual] public void Rebind() { }
    [Rva(0x6e8c0d0)] [Visual] public void Rebind(bool writeDefaultValues) { }
    [Rva(0x52c1c0)] [Visual] public Animator() { }
}
