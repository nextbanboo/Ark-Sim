using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class AnimationEvent
{
    public float m_Time;
    public string m_FunctionName;
    public string m_StringParameter;
    public Object m_ObjectReferenceParameter;
    public float m_FloatParameter;
    public int m_IntParameter;
    public int m_MessageOptions;
    public AnimationEventSource m_Source;
    public AnimationState m_StateSender;
    public AnimatorStateInfo m_AnimatorStateInfo;
    public AnimatorClipInfo m_AnimatorClipInfo;

    public string stringParameter
    {
        [Rva(0x6e85290)] [Visual] get { return default; }
        [Rva(0x525050)] [Visual] set { }
    }
    public float floatParameter
    {
        [Rva(0x6e85250)] [Visual] get { return default; }
    }
    public int intParameter
    {
        [Rva(0x6e85260)] [Visual] get { return default; }
    }
    public Object objectReferenceParameter
    {
        [Rva(0x6e85280)] [Visual] get { return default; }
    }
    public string functionName
    {
        [Rva(0x5dc8070)] [Visual] get { return default; }
        [Rva(0x52e730)] [Visual] set { }
    }
    public float time
    {
        [Rva(0x6e852a0)] [Visual] get { return default; }
        [Rva(0x524780)] [Visual] set { }
    }
    public SendMessageOptions messageOptions
    {
        [Rva(0x6e85270)] [Visual] get { return default; }
    }
    [Rva(0x6e851b0)] [Visual] public AnimationEvent() { }
}
