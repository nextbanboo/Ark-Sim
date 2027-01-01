using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct AnimatorStateInfo
{
    public int m_Name;
    public int m_Path;
    public int m_FullPath;
    public float m_NormalizedTime;
    public float m_Length;
    public float m_Speed;
    public float m_SpeedMultiplier;
    public int m_Tag;
    public int m_Loop;

    public int fullPathHash
    {
        [Rva(0x53fd5f0)] [Visual] get { return default; }
    }
    public float normalizedTime
    {
        [Rva(0x6e8b800)] [Visual] get { return default; }
    }
    public float length
    {
        [Rva(0x6e852a0)] [Visual] get { return default; }
    }
    public float speed
    {
        [Rva(0x6e8b810)] [Visual] get { return default; }
    }
    public float speedMultiplier
    {
        [Rva(0x6e75910)] [Visual] get { return default; }
    }
    public bool loop
    {
        [Rva(0x6e75920)] [Visual] get { return default; }
    }
    [Rva(0x6e8b7a0)] [Visual] public bool IsName(string name) { return default; }
}
