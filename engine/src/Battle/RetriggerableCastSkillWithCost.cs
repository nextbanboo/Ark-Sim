using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class RetriggerableCastSkillWithCost : CastSkillWithCost
{
    public const string RETRIGGER_SIGNAL_ID_FORMAT = "{0}.retrigger.{1}";
    public string _retriggerCostKey;
    public Ability _retriggerAbility;
    public int _maxRetriggerCount;
    public int _retriggerInterval;
    public bool _emitRetriggerSignal;
    public bool _showRetriggerAbilityRange;
    public bool _allowRetriggerOutsideSkill;
    public bool _canRetriggerInSpecificMode;
    public List<int> _modes;
    public bool _logSimpleEventWhenRetrigger;
    public int m_retriggerCost;
    public int m_triggeredCnt;
    public int m_maxTriggerCnt;
    public FP m_retiggerCooldown;
    public PeriodicTimer m_retriggerCooldownTimer;
    public bool m_needCastRetrigger;
    public const string SIMPLE_EVENT_KEY = "retrigger_skill";

    public int retriggerCost
    {
        [Rva(0x9f0950)] get { throw new NoImpl(0x9f0950); }
    }
    public bool isTriggerCntUsedUp
    {
        [Rva(0x9f06d0)] get { throw new NoImpl(0x9f06d0); }
    }
    public FP retriggerCooldownProgress
    {
        [Rva(0x9f0890)] get { throw new NoImpl(0x9f0890); }
    }
    public bool isCooldown
    {
        [Rva(0x9f0620)] get { throw new NoImpl(0x9f0620); }
    }
    public Ability currentRetriggerAbility
    {
        [Rva(0x9f05c0)] get { return _retriggerAbility; }
    }
    public override IDrawableRange rangeToShow
    {
        [Rva(0x9f0740)] get { throw new NoImpl(0x9f0740); }
    }
    [Rva(0x9f0a50)] public override bool isRetriggerable() { throw new NoImpl(0x9f0a50); }
    [Rva(0x9ef4b0)] public override bool IsRetriggerAvailable(PlayerSide operationSide) { throw new NoImpl(0x9ef4b0); }
    [Rva(0x9ef7b0)] public override void OnBorn() { throw new NoImpl(0x9ef7b0); }
    [Rva(0x9ef840)] public override void OnInit() { throw new NoImpl(0x9ef840); }
    [Rva(0x9eef10)] public override void AssignData(SkillData data, Character owner, Blackboard externalBlackboard, UnitDataFlowConfig.Delta modifier) { throw new NoImpl(0x9eef10); }
    [Rva(0x9efae0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x9efae0); }
    [Rva(0x9ef3f0)] public override bool DoCast(Ability.FinishCallbackDelegate finishCb, PlayerSide operationSide) { throw new NoImpl(0x9ef3f0); }
    [Rva(0x9efcc0)] public override bool RetriggerSkill(PlayerSide operationSide) { throw new NoImpl(0x9efcc0); }
    [Rva(0x9efa20)] public override void OnSkillEnd() { throw new NoImpl(0x9efa20); }
    [Rva(0x9ef940)] public override void OnOwnerFinish(Entity.FinishReason reason) { throw new NoImpl(0x9ef940); }
    [Rva(0x9efbb0)] public override bool ReduceCost(int cost, PlayerSide operationSide) { throw new NoImpl(0x9efbb0); }
    [Rva(0x9eff40)] public bool _DoRetrigger(PlayerSide operationSide) { throw new NoImpl(0x9eff40); }
    [Rva(0x9f0330)] public string _GenerateRetriggerSignalId() { throw new NoImpl(0x9f0330); }
    [Rva(0x9f0420)] public RetriggerableCastSkillWithCost() { throw new NoImpl(0x9f0420); }
}
