using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class AnimationClip : Motion
{
    public float length
    {
        [Rva(0x6e84e80)] get { return _length; }
    }
    public float startTime
    {
        [Rva(0x6e84f70)] [Visual] get { return default; }
    }
    public float stopTime
    {
        [Rva(0x6e84fb0)] [Visual] get { return default; }
    }
    public float frameRate
    {
        [Rva(0x6e84c80)] [Visual] get { return default; }
        [Rva(0x6e85030)] [Visual] set { }
    }
    public WrapMode wrapMode
    {
        [Rva(0x6e84ff0)] [Visual] get { return default; }
        [Rva(0x6e85170)] [Visual] set { }
    }
    public Bounds localBounds
    {
        [Rva(0x6e84f10)] [Visual] get { return default; }
        [Rva(0x6e85120)] [Visual] set { }
    }
    public bool legacy
    {
        [Rva(0x6e84e40)] [Visual] get { return default; }
        [Rva(0x6e85080)] [Visual] set { }
    }
    public bool humanMotion
    {
        [Rva(0x6e84e00)] [Visual] get { return default; }
    }
    public bool empty
    {
        [Rva(0x6e84bb0)] [Visual] get { return default; }
    }
    public bool hasGenericRootTransform
    {
        [Rva(0x6e84cc0)] [Visual] get { return default; }
    }
    public bool hasMotionFloatCurves
    {
        [Rva(0x6e84d40)] [Visual] get { return default; }
    }
    public bool hasMotionCurves
    {
        [Rva(0x6e84d00)] [Visual] get { return default; }
    }
    public bool hasRootCurves
    {
        [Rva(0x6e84d80)] [Visual] get { return default; }
    }
    public bool hasRootMotion
    {
        [Rva(0x6e84dc0)] [Visual] get { return default; }
    }
    public AnimationEvent[] events
    {
        [Rva(0x6e84bf0)] [Visual] get { return default; }
        [Rva(0x6e84af0)] [Visual] set { }
    }
    [Rva(0x6e84b40)] [Visual] public AnimationClip() { }
    [Rva(0x6e84940)] [Visual] public static void Internal_CreateAnimationClip(AnimationClip self) { }
    [Rva(0x6e849f0)] [Visual] public void SampleAnimation(GameObject go, float time) { }
    [Rva(0x6e84980)] [Visual] public static void SampleAnimation(GameObject go, AnimationClip clip, float inTime, WrapMode wrapMode) { }
    [Rva(0x6e84a80)] [Visual] public void SetCurve(string relativePath, Type type, string propertyName, AnimationCurve curve) { }
    [Rva(0x6e848c0)] [Visual] public void EnsureQuaternionContinuity() { }
    [Rva(0x6e84880)] [Visual] public void ClearCurves() { }
    [Rva(0x6e847e0)] [Visual] public void AddEvent(AnimationEvent evt) { }
    [Rva(0x6e84790)] [Visual] public void AddEventInternal(object evt) { }
    [Rva(0x6e84af0)] [Visual] public void SetEventsInternal(Array value) { }
    [Rva(0x6e84900)] [Visual] public Array GetEventsInternal() { return default; }
}
