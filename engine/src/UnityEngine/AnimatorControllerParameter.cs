using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class AnimatorControllerParameter
{
    public string m_Name;
    public AnimatorControllerParameterType m_Type;
    public float m_DefaultFloat;
    public int m_DefaultInt;
    public bool m_DefaultBool;

    public string name
    {
        [Rva(0x4bfdfb0)] [Visual] get { return default; }
    }
    public AnimatorControllerParameterType type
    {
        [Rva(0x5489d70)] [Visual] get { return default; }
    }
    [Rva(0x6e8a3d0)] [Visual] public override bool Equals(object o) { return default; }
    [Rva(0x6e8a4c0)] [Visual] public override int GetHashCode() { return default; }
    [Rva(0x6e8a510)] [Visual] public AnimatorControllerParameter() { }
}
