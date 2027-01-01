using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Gradient : IEquatable<Gradient>
{
    public nint m_Ptr;

    public GradientColorKey[] colorKeys
    {
        [Rva(0x6ebe760)] [Visual] get { return default; }
        [Rva(0x6ebe830)] [Visual] set { }
    }
    public GradientAlphaKey[] alphaKeys
    {
        [Rva(0x6ebe720)] [Visual] get { return default; }
        [Rva(0x6ebe7e0)] [Visual] set { }
    }
    public GradientMode mode
    {
        [Rva(0x6ebe7a0)] [Visual] get { return default; }
        [Rva(0x6ebe880)] [Visual] set { }
    }
    [Rva(0x6ebe660)] [Visual] public static nint Init() { return default; }
    [Rva(0x6ebe2b0)] [Visual] public void Cleanup() { }
    [Rva(0x6ebe690)] [Visual] public bool Internal_Equals(nint other) { return default; }
    [Rva(0x6ebe6e0)] [Visual] public Gradient() { }
    [Rva(0x6ebe580)] [Visual] public Color Evaluate(float time) { return default; }
    [Rva(0x6ebe2f0)] [Visual] public override bool Equals(object o) { return default; }
    [Rva(0x6ebe460)] [Visual] public bool Equals(Gradient other) { return default; }
    [Rva(0x6e91d80)] [Visual] public override int GetHashCode() { return default; }
}
