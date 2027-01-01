using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SkillData : ISkillData
{
    public string name;
    public string skillId;
    public string rangeId;
    public string iconId;
    public int level;
    public string description;
    public SkillType skillType;
    public SkillDurationType durationType;
    public SpData spData;
    public string prefabKey;
    public float duration;
    public Blackboard blackboard;
    public bool isPrefabKeyOverridden;
    public bool m_inited;

    public bool isValid
    {
        [Rva(0x257b4f0)] get { return !string.IsNullOrEmpty(prefabKey); }
    }
    public bool needToDisplay
    {
        [Rva(0x257b6e0)] get { throw new NoImpl(0x257b6e0); }
    }
    public int spCost
    {
        [Rva(0x257b740)] get { throw new NoImpl(0x257b740); }
    }
    public int maxSp
    {
        [Rva(0x257b550)] get { throw new NoImpl(0x257b550); }
    }
    [Rva(0x257b310)] public void InitIfNot() { if(m_inited)return; m_inited=true; if(MathUtil.GE(duration,0f))blackboard.Assign("duration",duration); spData.Init(blackboard); }
    [Rva(0x257af70)] public static SkillData CreateInvalid() { throw new NoImpl(0x257af70); }
    [Rva(0x257b2b0)] public string GetSkillId() { throw new NoImpl(0x257b2b0); }
    [Rva(0x257b250)] public string GetIconId() { throw new NoImpl(0x257b250); }
    [Rva(0x257aff0)] public SkillData Duplicate() { throw new NoImpl(0x257aff0); }
    [Rva(0x257b400)] public SkillData() { throw new NoImpl(0x257b400); }
}
