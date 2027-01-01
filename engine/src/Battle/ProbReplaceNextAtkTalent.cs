using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ProbReplaceNextAtkTalent : Talent, Character.IReplacement
{
    public TargetTrigger _trigger;
    public Ability.FamilyGroupMask _familyMask;
    public string _probKey;
    public bool _isModeTalent;
    public string _syncProbWithBuffKey;
    public float m_prob;
    public Buff m_probSyncBuff;

    public TargetTrigger trigger
    {
        [Rva(0xa04f50)] get { return _trigger; }
    }
    public string probKey
    {
        [Rva(0xa04ec0)] get { throw new NoImpl(0xa04ec0); }
    }
    public Blackboard probBlackboard
    {
        [Rva(0xa04d40)] get { throw new NoImpl(0xa04d40); }
    }
    [Rva(0xa04330)] public override void AssignData(TalentData data, Unit owner, UnitDataFlowConfig.Delta modifier) { throw new NoImpl(0xa04330); }
    [Rva(0xa04440)] public override void DoAttach() { }
    [Rva(0xa044a0)] public override void DoDetach() { throw new NoImpl(0xa044a0); }
    [Rva(0xa047d0)] public override bool OnBeforeAttack(Ability oldAbility, bool isCombat) { throw new NoImpl(0xa047d0); }
    [Rva(0xa04610)] public override void OnAfterAttack(Ability oldAbility, bool isCombat, Ability.FinishReason reason) { throw new NoImpl(0xa04610); }
    [Rva(0xa04c30)] public bool TryHookSearchTarget(out bool isFound) { throw new NoImpl(0xa04c30); }
    [Rva(0xa04ca0)] public ProbReplaceNextAtkTalent() { throw new NoImpl(0xa04ca0); }
}
