using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct AnimatorClipInfo
{
    public int m_ClipInstanceID;
    public float m_Weight;

    public AnimationClip clip
    {
        [Rva(0x6e8a370)] [Visual] get { return default; }
    }
    public float weight
    {
        [Rva(0x6e8a3c0)] [Visual] get { return default; }
    }
    [Rva(0x6e8a330)] [Visual] public static AnimationClip InstanceIDToAnimationClipPPtr(int instanceID) { return default; }
}
