using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Keyframe
{
    public float m_Time;
    public float m_Value;
    public float m_InTangent;
    public float m_OutTangent;
    public int m_WeightedMode;
    public float m_InWeight;
    public float m_OutWeight;

    public float time
    {
        [Rva(0x6ea0520)] get { throw new NoImpl(0x6ea0520); }
        [Rva(0xcd0e80)] set { throw new NoImpl(0xcd0e80); }
    }
    public float value
    {
        [Rva(0x6e8a3c0)] get { throw new NoImpl(0x6e8a3c0); }
        [Rva(0xcd0e70)] set { throw new NoImpl(0xcd0e70); }
    }
    public float inTangent
    {
        [Rva(0x6ea0500)] get { throw new NoImpl(0x6ea0500); }
        [Rva(0x915670)] set { throw new NoImpl(0x915670); }
    }
    public float outTangent
    {
        [Rva(0x6e8b800)] get { throw new NoImpl(0x6e8b800); }
        [Rva(0xcd0e60)] set { throw new NoImpl(0xcd0e60); }
    }
    public float inWeight
    {
        [Rva(0x6e8b810)] get { throw new NoImpl(0x6e8b810); }
        [Rva(0x533e40)] set { throw new NoImpl(0x533e40); }
    }
    public float outWeight
    {
        [Rva(0x6e75910)] get { throw new NoImpl(0x6e75910); }
        [Rva(0x76b7a0)] set { throw new NoImpl(0x76b7a0); }
    }
    public WeightedMode weightedMode
    {
        [Rva(0x6ea0530)] get { throw new NoImpl(0x6ea0530); }
        [Rva(0x52d0a0)] set { throw new NoImpl(0x52d0a0); }
    }
    public int tangentMode
    {
        [Rva(0x6ea0510)] get { throw new NoImpl(0x6ea0510); }
        [Rva(0x527f60)] set { }
    }
    public int tangentModeInternal
    {
        [Rva(0x6ea0510)] get { throw new NoImpl(0x6ea0510); }
        [Rva(0x527f60)] set { }
    }
    [Rva(0x6ea04e0)] public Keyframe(float time, float value) : this() { throw new NoImpl(0x6ea04e0); }
    [Rva(0x6ea0470)] public Keyframe(float time, float value, float inTangent, float outTangent) : this() { throw new NoImpl(0x6ea0470); }
    [Rva(0x6ea04a0)] public Keyframe(float time, float value, float inTangent, float outTangent, float inWeight, float outWeight) : this() { throw new NoImpl(0x6ea04a0); }
}
