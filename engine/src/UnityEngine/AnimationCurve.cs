using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class AnimationCurve : IEquatable<AnimationCurve>
{
    public nint m_Ptr;

    public Keyframe[] keys
    {
        [Rva(0x6e91e50)] get { throw new NoImpl(0x6e91e50); }
        [Rva(0x6e92250)] set { throw new NoImpl(0x6e92250); }
    }
    public Keyframe this[int index]
    {
        [Rva(0x6e92380)] get { throw new NoImpl(0x6e92380); }
    }
    public int length
    {
        [Rva(0x6e92410)] get { throw new NoImpl(0x6e92410); }
    }
    public WrapMode preWrapMode
    {
        [Rva(0x6e92490)] get { throw new NoImpl(0x6e92490); }
        [Rva(0x6e92510)] set { throw new NoImpl(0x6e92510); }
    }
    public WrapMode postWrapMode
    {
        [Rva(0x6e92450)] get { throw new NoImpl(0x6e92450); }
        [Rva(0x6e924d0)] set { throw new NoImpl(0x6e924d0); }
    }
    [Rva(0x6e91ed0)] public static void Internal_Destroy(nint ptr) { throw new NoImpl(0x6e91ed0); }
    [Rva(0x6e91e90)] public static nint Internal_Create(Keyframe[] keys) { throw new NoImpl(0x6e91e90); }
    [Rva(0x6e91f10)] public bool Internal_Equals(nint other) { throw new NoImpl(0x6e91f10); }
    [Rva(0x6e91cb0)] public float Evaluate(float time) { throw new NoImpl(0x6e91cb0); }
    [Rva(0x6e91640)] public int AddKey(float time, float value) { throw new NoImpl(0x6e91640); }
    [Rva(0x6e915e0)] public int AddKey(Keyframe key) { throw new NoImpl(0x6e915e0); }
    [Rva(0x6e91590)] public int AddKey_Internal(Keyframe key) { throw new NoImpl(0x6e91590); }
    [Rva(0x6e921c0)] public int MoveKey(int index, Keyframe key) { throw new NoImpl(0x6e921c0); }
    [Rva(0x6e92210)] public void RemoveKey(int index) { throw new NoImpl(0x6e92210); }
    [Rva(0x6e92250)] public void SetKeys(Keyframe[] keys) { throw new NoImpl(0x6e92250); }
    [Rva(0x6e91de0)] public Keyframe GetKey(int index) { throw new NoImpl(0x6e91de0); }
    [Rva(0x6e91e50)] public Keyframe[] GetKeys() { throw new NoImpl(0x6e91e50); }
    [Rva(0x6e922a0)] public void SmoothTangents(int index, float weight) { throw new NoImpl(0x6e922a0); }
    [Rva(0x6e916a0)] public static AnimationCurve Constant(float timeStart, float timeEnd, float value) { throw new NoImpl(0x6e916a0); }
    [Rva(0x6e91f60)] public static AnimationCurve Linear(float timeStart, float valueStart, float timeEnd, float valueEnd) { throw new NoImpl(0x6e91f60); }
    [Rva(0x6e918a0)] public static AnimationCurve EaseInOut(float timeStart, float valueStart, float timeEnd, float valueEnd) { throw new NoImpl(0x6e918a0); }
    [Rva(0x6e92330)] public AnimationCurve(Keyframe[] keys) { throw new NoImpl(0x6e92330); }
    [Rva(0x6e922f0)] public AnimationCurve() { throw new NoImpl(0x6e922f0); }
    [Rva(0x6e91b40)] public override bool Equals(object o) { throw new NoImpl(0x6e91b40); }
    [Rva(0x6e91a80)] public bool Equals(AnimationCurve other) { throw new NoImpl(0x6e91a80); }
    [Rva(0x6e91d80)] public override int GetHashCode() { throw new NoImpl(0x6e91d80); }
}
