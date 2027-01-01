using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class MultiRangedAttack : RangedAttack
{
    public int _additionalTimes;
    public float _triggerDelta;
    public bool _waitAttackEventForAllAttacks;
    public string _additionalProjectile;
    public bool _useMultiAdditionalProjectiles;
    public string[] _additionalProjectiles;
    public bool _enableMountPointGroup;
    public Entity.MountPointType[] _mountPointGroup;
    public bool _onlyFeedActionsToFirstOne;
    public bool _onlyTrigAudioSignalForFirstOne;
    public bool _limitToOneTargetAfterFirstRound;
    public bool _splitDamage;
    public bool _addSpellCntToSignalId;
    public bool _addSpellCntToLastSignalId;
    public bool _onlyFeedActiveBuffToLastOne;
    public bool _onlyFeedActiveBuffToFirstOne;
    public bool _refreshTimesOnCastStart;
    public bool _castToFirstRoundTargetLocationsAtProjectileBirth;
    public string _hookTheLastProjectile;
    public float m_triggerDelta;
    public bool m_alreadyFeedFirstOne;
    public ModifierSplitter m_damageSplitter;
    public MultiEventListener m_multiEventListener;
    public List<Vector2> m_locationsFirstSpellCastTo;

    public bool useMultiAdditionalProjectiles
    {
        [Rva(0xf942b0)] get { return _useMultiAdditionalProjectiles; }
    }
    public bool enableMountPointGroup
    {
        [Rva(0xf94120)] get { return _enableMountPointGroup; }
    }
    public bool waitAttackEventForAllAttacks
    {
        [Rva(0xf94310)] get { return _waitAttackEventForAllAttacks; }
    }
    public bool isLastSpell
    {
        [Rva(0xf94180)] get { throw new NoImpl(0xf94180); }
    }
    public override bool onlyTrigAudioSignalForFirstSpell
    {
        [Rva(0xf94250)] get { return _onlyTrigAudioSignalForFirstOne; }
    }
    public int additionalTimes
    {
        [Rva(0xf940c0)] get { return _additionalTimes; }
    }
    public string additionalProjectile
    {
        [Rva(0xf94060)] get { return _additionalProjectile; }
    }
    [Rva(0xf93330)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);if(blackboard==null){m_triggerDelta=_triggerDelta;return;} if(blackboard.TryGetInt("times",out int n))_additionalTimes=Math.Max(0,n-1);m_triggerDelta=blackboard.GetFloatOrDefault("hit_interval",_triggerDelta,false); }
    [Rva(0xf92d60)] public override void DoAttach(Entity owner) { base.DoAttach(owner);if(_splitDamage){m_damageSplitter??=new RangedModifierSplitter(new ModifierSplitter.Options{splitTimes=_additionalTimes+1});m_damageSplitter.Reset(m_actions,m_damageNode);} }
    [Rva(0xf93690)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { if (_onlyFeedActionsToFirstOne && m_alreadyFeedFirstOne) return null; m_alreadyFeedFirstOne=true; if (ev != Projectile.Event.ON_HIT_OBJECT) return null; PreprocessActionsForProjectile(m_actions); return m_actions; }
    [Rva(0xf92ea0)] public override bool DoCastOnTargets(IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { if (!_castToFirstRoundTargetLocationsAtProjectileBirth || spellCnt <= 0) return base.DoCastOnTargets(actions,buffs,attachments); for(int i=0;i<m_locationsFirstSpellCastTo.Count;i++){m_projectiles.Add(CreateProjectile(new FixedPosition(m_locationsFirstSpellCastTo[i]),out var fake)); if(fake!=null) m_projectiles.Add(fake);} return m_locationsFirstSpellCastTo.Count>0; }
    [Rva(0xf939d0)] public override void OnCastOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { base.OnCastOnTarget(target,actions,buffs,attachments); AfterCastOnTarget(target); }
    [Rva(0xf925a0)] public virtual void AfterCastOnTarget(Entity target) { if (_castToFirstRoundTargetLocationsAtProjectileBirth && spellCnt == 0) m_locationsFirstSpellCastTo.Add(target.mapPosition); }
    [Rva(0xf93190)] public override void DoEmitAudioSignalForSpellOn() { string key=signalId;if(_addSpellCntToLastSignalId&&_additionalTimes<=spellCnt)key=HGString.Format("{0}.{1}",key,spellCnt);BattleController.PlayAudioAtPos("ON_ABILITY_ON",key,owner.worldPosition,owner); }
    [Rva(0xf92710)] public override bool CheckAnotherSpell(int spellCnt) { if (_additionalTimes < spellCnt) return false; if (spellCnt < 1) return true; if (_castToFirstRoundTargetLocationsAtProjectileBirth) return m_locationsFirstSpellCastTo.Count > 0; if (!_limitToOneTargetAfterFirstRound) return true; m_castTargets.Clear(); if (BattleUtil.ValidAndAlive(m_inputTarget.Value)) m_castTargets.Add(m_inputTarget.Value.Lock()); return m_castTargets.Count > 0; }
    [Rva(0xf93e70)] public override bool UpdateTargets(bool updateInputPos) { return base.UpdateTargets(updateInputPos) || (spellCnt>=1 && _castToFirstRoundTargetLocationsAtProjectileBirth); }
    [Rva(0xf93ab0)] public override void OnCastStart() { if(_refreshTimesOnCastStart&&blackboard!=null&&blackboard.TryGetInt("times",out int n))_additionalTimes=Math.Max(0,n-1);base.OnCastStart();m_alreadyFeedFirstOne=false;if(_splitDamage)m_damageSplitter.OnStart();if(_waitAttackEventForAllAttacks)m_multiEventListener.Bind(Entity.Event.ON_ATTACK_EVENT,owner);m_locationsFirstSpellCastTo.Clear(); }
    [Rva(0xf93930)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason); if (_waitAttackEventForAllAttacks) m_multiEventListener.Unbind(); }
    [Rva(0xf92be0)] public override void DoApplyActionsOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions) { if (!_splitDamage) { base.DoApplyActionsOnTarget(target,actions); return; } m_damageSplitter.BeforeApply(owner,target,spellCnt==0,m_inputTarget.Value.Lock()); base.DoApplyActionsOnTarget(target,actions); m_damageSplitter.AfterApply(owner,target); }
    [Rva(0xf92a10)] public override Projectile CreateProjectile(ILocatable target, out Projectile fakeProjectile) { if (!_enableMountPointGroup || _mountPointGroup.Length <= spellCnt) return base.CreateProjectile(target,out fakeProjectile); return BattleController.instance.CreateProjectile(GetProjectileKey(),owner,owner.GetMountPoint(_mountPointGroup[spellCnt]),target,this,out fakeProjectile); }
    [Rva(0xf93d70)] public override void Reset() { base.Reset(); m_locationsFirstSpellCastTo.Clear(); }
    [Rva(0xf93c10)] public override IEnumerator OnWaitForPreDelay() { return new _OnWaitForPreDelay_d__52(0){__4__this=this}; }
    [Rva(0xf93cc0)] public override IEnumerator OnWaitForTriggerDelta() { return new _OnWaitForTriggerDelta_d__53(0){__4__this=this}; }
    [Rva(0xf93750)] public override string GetProjectileKey() { if(spellCnt==_additionalTimes && !string.IsNullOrEmpty(_hookTheLastProjectile)) return _hookTheLastProjectile; if(_useMultiAdditionalProjectiles && _additionalProjectiles != null && _additionalProjectiles.Length!=0 && spellCnt!=0) return _additionalProjectiles[Math.Clamp(spellCnt-1,0,_additionalProjectiles.Length-1)]; if(spellCnt!=0 && !string.IsNullOrEmpty(_additionalProjectile)) return _additionalProjectile; return _projectileKey; }
    [Rva(0xf934b0)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0xf934b0); }
    [Rva(0xf935f0)] public override IList<BuffData> GetActiveBuffs() { if ((_onlyFeedActiveBuffToLastOne && spellCnt < _additionalTimes) || (_onlyFeedActiveBuffToFirstOne && spellCnt != 0)) return null; return _activeBuffs; }
    [Rva(0xf92900)] public override void CheckProjectileNameOnApplied(string projectileKey) { throw new NoImpl(0xf92900); }
    [Rva(0xf93f20)] public MultiRangedAttack() { throw new NoImpl(0xf93f20); }
    [Rva(0xf83b70)] public IEnumerator __n__0() { throw new NoImpl(0xf83b70); }

    public sealed partial class _OnWaitForPreDelay_d__52 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public MultiRangedAttack __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPreDelay_d__52(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xf9cfe0)] public bool MoveNext() { if(__1__state==0){__1__state=-1;__2__current=new EasyToStartAbility._OnWaitForPreDelay_d__20(0){__4__this=__4__this};__1__state=1;return true;}if(__1__state==1){__1__state=-1;if(__4__this._waitAttackEventForAllAttacks && __4__this.waitForAttackEvent)__4__this.m_multiEventListener.ConsumeNext();}return false; }
        [Rva(0xf9d080)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPreDelay_d__52() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _OnWaitForTriggerDelta_d__53 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public MultiRangedAttack __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForTriggerDelta_d__53(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xf9d190)] public bool MoveNext() { if (__1__state == 0) {__1__state=-1; if (!__4__this._waitAttackEventForAllAttacks) {__2__current=AsyncUtil.WaitForFixedSeconds(__4__this.m_triggerDelta*__4__this.m_animScale);__1__state=2;} else {__2__current=AsyncUtil.WaitWhileForFixedSeconds(__4__this.m_multiEventListener.CheckNotReceivedNext,__4__this.m_cachedDuration);__1__state=1;} return true;} if (__1__state==1) {__1__state=-1;__4__this.m_multiEventListener.ConsumeNext();} else if (__1__state==2) __1__state=-1; return false; }
        [Rva(0xf9d2e0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForTriggerDelta_d__53() { } // Placeholder: for subclasses and for loading snapshots
    }
}
