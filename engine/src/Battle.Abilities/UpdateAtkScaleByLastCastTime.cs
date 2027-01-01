using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class UpdateAtkScaleByLastCastTime : AbilityStandard.Behaviour
{
    public bool _createNewNodeEachTime;
    public FP m_minDeltaTime;
    public FP m_maxDeltaTime;
    public FP m_minAtkScale;
    public FP m_maxAtkScale;
    public FP m_accumCastTime;

    [Rva(0x10a9280)] public override void SetData(Blackboard blackboard)
    {
        base.SetData(blackboard);
        m_accumCastTime = (FP)0;
        if (blackboard == null) { m_minDeltaTime = m_maxDeltaTime = (FP)0; m_minAtkScale = m_maxAtkScale = (FP)1f; return; }
        m_minDeltaTime = blackboard.GetFpOrDefault("min_delta", (FP)0f, true);
        m_maxDeltaTime = blackboard.GetFpOrDefault("max_delta", (FP)0f, true);
        m_minAtkScale = blackboard.GetFpOrDefault("min_atk_scale", (FP)1f, true);
        m_maxAtkScale = blackboard.GetFpOrDefault("max_atk_scale", (FP)1f, true);
    }
    [Rva(0x10a8ec0)] public override void OnCastStart()
    {
        base.OnCastStart();
        if (ability is AbstractBasicAttack attack) attack.ApplyAtkScale(_GetAtkScale(m_accumCastTime), false, _createNewNodeEachTime);
        m_accumCastTime = (FP)0;
    }
    [Rva(0x10a91c0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); m_accumCastTime = m_accumCastTime + deltaTime; }
    [Rva(0x10a9470)] public FP _GetAtkScale(FP deltaTime) { return TSMath.Lerp(m_minAtkScale, m_maxAtkScale, MathUtil.Clamp01(MathUtil.InverseLerp(m_minDeltaTime, m_maxDeltaTime, deltaTime))); }
    [Rva(0x10a9570)] public UpdateAtkScaleByLastCastTime() { throw new NoImpl(0x10a9570); }
}
