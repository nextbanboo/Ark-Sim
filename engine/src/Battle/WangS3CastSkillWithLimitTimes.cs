using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class WangS3CastSkillWithLimitTimes : CastSkillWithLimitTimes
{
    public const int DELAY_TO_STOP_SKILL = 1;
    public Torappu.Battle.Abilities.WangVisualStoneCtrlAbility _ctrlAbility;
    public BuffData[] _buffWhenDiscardWithBullet;
    public string _bulletDiscardCntKey;
    public Deck.TokenCard m_tokenCard;
    public int m_delayToCheckStopSkill;

    public Deck.TokenCard tokenCard
    {
        [Rva(0x9f45c0)] get { return m_tokenCard ??= BattleController.instance.GetDeck(owner)?.FindCard(owner.tokenOrHostUid) as Deck.TokenCard; }
    }
    [Rva(0x9f4030)] public override void OnOwnerFinish(Entity.FinishReason reason) { throw new NoImpl(0x9f4030); }
    [Rva(0x9f4300)] public override bool UseSkill(PlayerSide operationSide) { m_delayToCheckStopSkill=1;return base.UseSkill(operationSide); }
    [Rva(0x9f4180)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(!isAffecting)return;if(m_delayToCheckStopSkill>0){m_delayToCheckStopSkill--;return;}if(tokenCard!=null && (!MathUtil.Equals(tokenCard.remainingCnt,0f) || _ctrlAbility.hasRemainingBuildCnt))return;DiscardRemainingCountInternal(); }
    [Rva(0x9f3eb0)] public override void OnDiscard() { if(remainingCount<1)return;blackboard.Assign(_bulletDiscardCntKey,(float)remainingCount);owner.AddBuffs(_buffWhenDiscardWithBullet,owner,ability,blackboard,null,null); }
    [Rva(0x9f40c0)] public override void OnSkillEnd() { base.OnSkillEnd(); if (_ctrlAbility != null) _ctrlAbility.ClearAllPendingRequests(); }
    [Rva(0x9f3e10)] public override void GatherBuffs(List<BuffData> result) { throw new NoImpl(0x9f3e10); }
    [Rva(0x9f4380)] public WangS3CastSkillWithLimitTimes() { throw new NoImpl(0x9f4380); }
}
