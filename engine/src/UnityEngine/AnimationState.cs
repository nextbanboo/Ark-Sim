using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class AnimationState : TrackedReference
{
    public bool enabled
    {
        [Rva(0x6e88e50)] [Visual] get { return default; }
        [Rva(0x6e89050)] [Visual] set { }
    }
    public float weight
    {
        [Rva(0x6e88fd0)] [Visual] get { return default; }
        [Rva(0x6e891d0)] [Visual] set { }
    }
    public WrapMode wrapMode
    {
        [Rva(0x6e89010)] [Visual] get { return default; }
    }
    public float time
    {
        [Rva(0x6e88f90)] [Visual] get { return default; }
        [Rva(0x6e89180)] [Visual] set { }
    }
    public float normalizedTime
    {
        [Rva(0x6e88f10)] [Visual] get { return default; }
        [Rva(0x6e890e0)] [Visual] set { }
    }
    public float speed
    {
        [Rva(0x6e88f50)] [Visual] get { return default; }
        [Rva(0x6e89130)] [Visual] set { }
    }
    public float length
    {
        [Rva(0x6e88e90)] [Visual] get { return default; }
    }
    public int layer
    {
        [Rva(0x6e890a0)] [Visual] set { }
    }
    public AnimationClip clip
    {
        [Rva(0x6e88e10)] [Visual] get { return default; }
    }
    public string name
    {
        [Rva(0x6e88ed0)] [Visual] get { return default; }
    }
    [Rva(0x52c1d0)] [Visual] public AnimationState() { }
}
