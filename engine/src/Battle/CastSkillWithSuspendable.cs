using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class CastSkillWithSuspendable : CastSkill
{
    public bool _isOverloadSkill;
    public bool _checkFinishedBuffWhenStopAffect;
    public int _suspendableLimitedTimes;
    public BuffData[] _buffsWhenDiscard;
    public bool _discardableInDoze;
    public bool _keepSkillStateWhenStunned;

    public override bool isOverloadSkill
    {
        [Rva(0x9e3fd0)] get { return _isOverloadSkill; }
    }
    public override bool stateUninterruptible
    {
        [Rva(0x9e4030)] get { return base.stateUninterruptible || (owner != null && owner.isStunned) & isAffecting & _keepSkillStateWhenStunned; }
    }
    [Rva(0x9e3e80)] public static bool _ShouldKeepSkillStateWhenStunned(bool keepSkillStateWhenStunned, bool isAffecting, bool isStunned) { throw new NoImpl(0x9e3e80); }
    [Rva(0x9e39d0)] public override bool IsDiscardable() { bool allowed=isAffecting && (_suspendableLimitedTimes<0 || triggerCnt<=_suspendableLimitedTimes);return _discardableInDoze?owner!=null&&(!owner.inAbnormalStateButNotDoze & allowed):(ownerNotInAbnormalState & allowed); }
    [Rva(0x9e3c10)] public override bool UseSkill(PlayerSide operationSide) { if(!isAffecting)return base.UseSkill(operationSide);if(_buffsWhenDiscard!=null)foreach(var b in _buffsWhenDiscard)owner.AddBuff(b,owner,ability,blackboard,null,null,null);ability.StopAffect();ability.ResetCooldown(false);TriggerSpecialAudioSignal();if(_checkFinishedBuffWhenStopAffect)owner.ForceRefreshFinishedBuffs();return true; }
    [Rva(0x9e3ad0)] public void TriggerSpecialAudioSignal() { BattleController.PlayAudioAtPos("ON_SKILL_SPECIAL_POINT",data.skillId,owner.worldPosition,owner); }
    [Rva(0x9e3930)] public override void GatherBuffs(List<BuffData> buffs) { throw new NoImpl(0x9e3930); }
    [Rva(0x9e3f10)] public CastSkillWithSuspendable() { throw new NoImpl(0x9e3f10); }
}
