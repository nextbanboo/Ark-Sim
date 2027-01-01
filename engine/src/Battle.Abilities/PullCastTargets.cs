using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class PullCastTargets : AbilityStandard.Behaviour
{
    public float _pullSourceOffset;
    public float _pullDuration;
    public string _forceKey;
    public List<FP> m_pullRemainingTimeList;
    public int m_pullForceLevel;

    [Rva(0x109fc60)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);if(blackboard!=null)m_pullForceLevel=blackboard.GetIntOrDefault(_forceKey,m_pullForceLevel,false); }
    [Rva(0x109f7f0)] public override void Init(AbilityStandard ability) { base.Init(ability);m_pullRemainingTimeList.Clear(); }
    [Rva(0x109f890)] public override void OnCastOnTarget(Entity target) { throw new NoImpl(0x109f890); }
    [Rva(0x109fa90)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x109fa90); }
    [Rva(0x109fdd0)] public int _RegisterPullRemainingTime() { throw new NoImpl(0x109fdd0); }
    [Rva(0x109fd00)] public IEnumerator _DoLink(Enemy target) { throw new NoImpl(0x109fd00); }
    [Rva(0x109ff40)] public PullCastTargets() { throw new NoImpl(0x109ff40); }
}
