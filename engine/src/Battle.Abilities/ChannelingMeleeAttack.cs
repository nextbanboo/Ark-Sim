using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ChannelingMeleeAttack : MeleeAttack
{
    public float _triggerDelta;
    public float _postDelayChecker;
    public bool _onlyTrigAudioSignalForFirstSpell;
    public bool _enableUpdateCooldown;
    public bool _specifiedPredelay;
    public FP m_duration;
    public FP m_triggerDelta;
    public FP m_castTime;

    public override FP cooldown
    {
        [Rva(0xf72a10)] get { return m_duration; }
    }
    public override bool onlyTrigAudioSignalForFirstSpell
    {
        [Rva(0xf72a70)] get { return _onlyTrigAudioSignalForFirstSpell; }
    }
    public override FP preDelay
    {
        [Rva(0xf72ad0)] get { if (_specifiedPredelay && blackboard != null) return (FP)blackboard.GetFloatOrDefault("first_trigger_interval", 0f, true); return base.preDelay; }
    }
    [Rva(0xf724c0)] public override void DoSetData(Entity owner, Options options)
    {
        base.DoSetData(owner, options);
        if (blackboard == null) { m_triggerDelta = (FP)_triggerDelta; return; }
        if (blackboard.TryGetFP("duration", out var d)) m_duration = d;
        m_triggerDelta = (FP)blackboard.GetFloatOrDefault("interval", _triggerDelta, true);
    }
    [Rva(0xf72390)] public override bool CheckAnotherSpell(int spellCnt) { if (isAttackFinished) return false; return (FP)_postDelayChecker < m_duration - (BattleController.fixedPlayTime - m_castTime); }
    [Rva(0xf72770)] public override IEnumerator OnWaitForTriggerDelta() { return new _OnWaitForTriggerDelta_d__14(0) { __4__this = this }; }
    [Rva(0xf72680)] public override FP GetDuration() { return m_duration; }
    [Rva(0xf726e0)] public override void OnCastStart() { m_castTime = BattleController.fixedPlayTime; base.OnCastStart(); }
    [Rva(0xf728d0)] public override void UpdateCooldown(FP newPeriod, bool waitFirstPeriod, bool keepPassedTime)
    {
        base.UpdateCooldown(newPeriod, waitFirstPeriod, keepPassedTime);
        if (!_enableUpdateCooldown) return;
        m_duration = newPeriod;
        if (keepPassedTime) m_cooldownTimer.ResetButKeepPastTime(newPeriod); else m_cooldownTimer.Reset(waitFirstPeriod);
    }
    [Rva(0xf729b0)] public ChannelingMeleeAttack() { throw new NoImpl(0xf729b0); }

    public sealed partial class _OnWaitForTriggerDelta_d__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public ChannelingMeleeAttack __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForTriggerDelta_d__14(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xf86010)] public bool MoveNext() { if (__1__state == 0) { __1__state = -1; __2__current = AsyncUtil.WaitForFixedSeconds(__4__this.m_triggerDelta); __1__state = 1; return true; } if (__1__state == 1) __1__state = -1; return false; }
        [Rva(0xf86080)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForTriggerDelta_d__14() { } // Placeholder: for subclasses and for loading snapshots
    }
}
