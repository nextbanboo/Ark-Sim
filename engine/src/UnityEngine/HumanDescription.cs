using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct HumanDescription
{
    public HumanBone[] human;
    public SkeletonBone[] skeleton;
    public float m_ArmTwist;
    public float m_ForeArmTwist;
    public float m_UpperLegTwist;
    public float m_LegTwist;
    public float m_ArmStretch;
    public float m_LegStretch;
    public float m_FeetSpacing;
    public float m_GlobalScale;
    public string m_RootMotionBoneName;
    public bool m_HasTranslationDoF;
    public bool m_HasExtraRoot;
    public bool m_SkeletonHasParents;

}
