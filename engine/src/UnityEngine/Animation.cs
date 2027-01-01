using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Animation : Behaviour, IEnumerable
{
    public AnimationClip clip
    {
        [Rva(0x6e89ee0)] [Visual] get { return default; }
        [Rva(0x6e8a170)] [Visual] set { }
    }
    public bool playAutomatically
    {
        [Rva(0x6e8a050)] [Visual] get { return default; }
        [Rva(0x6e8a2a0)] [Visual] set { }
    }
    public WrapMode wrapMode
    {
        [Rva(0x6e8a090)] [Visual] get { return default; }
        [Rva(0x6e8a2f0)] [Visual] set { }
    }
    public bool isPlaying
    {
        [Rva(0x6e89f60)] [Visual] get { return default; }
    }
    public AnimationState this[string name]
    {
        [Rva(0x6e89930)] [Visual] get { return default; }
    }
    public bool animatePhysics
    {
        [Rva(0x6e89ea0)] [Visual] get { return default; }
        [Rva(0x6e8a120)] [Visual] set { }
    }
    public bool animateOnlyIfVisible
    {
        [Rva(0x6e89e60)] [Visual] get { return default; }
        [Rva(0x6e8a0d0)] [Visual] set { }
    }
    public AnimationCullingType cullingType
    {
        [Rva(0x6e89f20)] [Visual] get { return default; }
        [Rva(0x6e8a1c0)] [Visual] set { }
    }
    public Bounds localBounds
    {
        [Rva(0x6e89ff0)] [Visual] get { return default; }
        [Rva(0x6e8a250)] [Visual] set { }
    }
    [Rva(0x6e89de0)] [Visual] public void Stop() { }
    [Rva(0x6e89d90)] [Visual] public void Stop(string name) { }
    [Rva(0x6e89d90)] [Visual] public void StopNamed(string name) { }
    [Rva(0x6e89d10)] [Visual] public void Rewind() { }
    [Rva(0x6e89cc0)] [Visual] public void Rewind(string name) { }
    [Rva(0x6e89cc0)] [Visual] public void RewindNamed(string name) { }
    [Rva(0x6e89d50)] [Visual] public void Sample() { }
    [Rva(0x6e89980)] [Visual] public bool IsPlaying(string name) { return default; }
    [Rva(0x6e89b30)] [Visual] public bool Play() { return default; }
    [Rva(0x6e899d0)] [Visual] public bool Play(PlayMode mode) { return default; }
    [Rva(0x6e899d0)] [Visual] public bool PlayDefaultAnimation(PlayMode mode) { return default; }
    [Rva(0x6e89bd0)] [Visual] public bool Play(string animation) { return default; }
    [Rva(0x6e89b70)] [Visual] public bool Play(string animation, PlayMode mode) { return default; }
    [Rva(0x6e89710)] [Visual] public void CrossFade(string animation) { }
    [Rva(0x6e89640)] [Visual] public void CrossFade(string animation, float fadeLength) { }
    [Rva(0x6e896a0)] [Visual] public void CrossFade(string animation, float fadeLength, PlayMode mode) { }
    [Rva(0x6e89370)] [Visual] public void Blend(string animation) { }
    [Rva(0x6e89440)] [Visual] public void Blend(string animation, float targetWeight) { }
    [Rva(0x6e893d0)] [Visual] public void Blend(string animation, float targetWeight, float fadeLength) { }
    [Rva(0x6e89570)] [Visual] public AnimationState CrossFadeQueued(string animation) { return default; }
    [Rva(0x6e894a0)] [Visual] public AnimationState CrossFadeQueued(string animation, float fadeLength) { return default; }
    [Rva(0x6e89500)] [Visual] public AnimationState CrossFadeQueued(string animation, float fadeLength, QueueMode queue) { return default; }
    [Rva(0x6e895d0)] [Visual] public AnimationState CrossFadeQueued(string animation, float fadeLength, QueueMode queue, PlayMode mode) { return default; }
    [Rva(0x6e89a10)] [Visual] public AnimationState PlayQueued(string animation) { return default; }
    [Rva(0x6e89ad0)] [Visual] public AnimationState PlayQueued(string animation, QueueMode queue) { return default; }
    [Rva(0x6e89a60)] [Visual] public AnimationState PlayQueued(string animation, QueueMode queue, PlayMode mode) { return default; }
    [Rva(0x6e89290)] [Visual] public void AddClip(AnimationClip clip, string newName) { }
    [Rva(0x6e89220)] [Visual] public void AddClip(AnimationClip clip, string newName, int firstFrame, int lastFrame) { }
    [Rva(0x6e89300)] [Visual] public void AddClip(AnimationClip clip, string newName, int firstFrame, int lastFrame, bool addLoopFrame) { }
    [Rva(0x6e89c70)] [Visual] public void RemoveClip(AnimationClip clip) { }
    [Rva(0x6e89c20)] [Visual] public void RemoveClip(string clipName) { }
    [Rva(0x6e89c20)] [Visual] public void RemoveClipNamed(string clipName) { }
    [Rva(0x6e89760)] [Visual] public int GetClipCount() { return default; }
    [Rva(0x6e899d0)] [Visual] public bool Play(AnimationPlayMode mode) { return default; }
    [Rva(0x6e89b70)] [Visual] public bool Play(string animation, AnimationPlayMode mode) { return default; }
    [Rva(0x6e89e20)] [Visual] public void SyncLayer(int layer) { }
    [Rva(0x6e89830)] [Visual] public IEnumerator GetEnumerator() { return default; }
    [Rva(0x6e89930)] [Visual] public AnimationState GetState(string name) { return default; }
    [Rva(0x6e898b0)] [Visual] public AnimationState GetStateAtIndex(int index) { return default; }
    [Rva(0x6e898f0)] [Visual] public int GetStateCount() { return default; }
    [Rva(0x6e897a0)] public AnimationClip GetClip(string name) { if (_clips != null) foreach (var c in _clips) if (c._name == name) return c; return null; }
    [Rva(0x52c1c0)] [Visual] public Animation() { }

    public sealed partial class Enumerator : IEnumerator
    {
        public Animation m_Outer;
        public int m_CurrentIndex;

        public object Current
        {
            [Rva(0x6e8d380)] [Visual] get { return default; }
        }
        [Rva(0x5e5ce50)] [Visual] public Enumerator(Animation outer) { }
        [Rva(0x6e8d320)] [Visual] public bool MoveNext() { return default; }
        [Rva(0x49bdf30)] [Visual] public void Reset() { }
        protected Enumerator() { } // Placeholder: for subclasses and for loading snapshots
    }
}
