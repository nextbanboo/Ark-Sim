using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AttributeMetaAttribute : Attribute
{
    public AttributeType Attribute;
    public bool KeepLowerValue;
    public float m_min;
    public float m_max;
    public bool m_hasMin;
    public bool m_hasMax;

    [Rva(0x23740d0)] public AttributeMetaAttribute() { m_min = float.MinValue; m_max = float.MaxValue; }
    [Rva(0x2374040)] public AttributeMetaAttribute(AttributeType attribute) { Attribute = attribute; m_min = float.MinValue; m_max = float.MaxValue; }
    [Rva(0x2374080)] public AttributeMetaAttribute(AttributeType attribute, float min) { Attribute = attribute; m_min = min; m_max = float.MaxValue; m_hasMin = true; }
    [Rva(0x2373fe0)] public AttributeMetaAttribute(AttributeType attribute, float min, float max) { Attribute = attribute; m_min = min; m_max = max; m_hasMin = true; m_hasMax = true; }
    [Rva(0x76b780)] public float GetMinAsFloat() { return m_min; }
    [Rva(0x76b790)] public float GetMaxAsFloat() { return m_max; }
    [Rva(0x2373ed0)] public TSVector2 GetRangeAsTVector2() { return new TSVector2(m_hasMin ? (FP)m_min : FP.MinValue, m_hasMax ? (FP)m_max : FP.MaxValue); }
}
