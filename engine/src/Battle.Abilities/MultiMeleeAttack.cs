using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class MultiMeleeAttack : MeleeAttack
{
    public int _additionalTimes;
    public float _triggerDelta;
    public bool _waitAttackEventForAllAttacks;
    public bool _splitDamage;
    public float _minPostDelay;
    public bool _onlyFeedActiveBuffToLastOne;
    public bool _onlyFeedActiveBuffToFirstOne;
    public bool _addSpellCntToAllSignalId;
    public bool _addSpellCntToLastSignalId;
    public bool _onlyTrigAudioSignalForFirstSpell;
    public bool _onlyTrigAudioSignalForFirstHit;
    public bool _addSpellCntToAllHitSignalId;
    public bool _refreshInputTargetOnCheckSpell;
    public TargetTrigger _refreshInputTargetTrigger;
    public bool _refreshTimesOnCastStart;
    public bool _refreshTimesOnCheckAnotherSpell;
    public int m_additionalTimes;
    public float m_triggerDelta;
    public ModifierSplitter m_damageSplitter;
    public MultiEventListener m_multiEventListener;

    public bool waitAttackEventForAllAttacks
    {
        [Rva(0xf83e30)] get { return _waitAttackEventForAllAttacks; }
    }
    public override FP postDelay
    {
        [Rva(0xf83d50)] get { var elapsed=base.postDelay;var min=(FP)_minPostDelay;return elapsed<=min?min:elapsed; }
    }
    public override bool onlyTrigAudioSignalForFirstSpell
    {
        [Rva(0xf83cf0)] get { return _onlyTrigAudioSignalForFirstSpell; }
    }
    public override bool onlyTrigAudioSignalForFirstHit
    {
        [Rva(0xf83c90)] get { return _onlyTrigAudioSignalForFirstHit; }
    }
    [Rva(0xf837a0)] public override IList<BuffData> GetActiveBuffs() { if((_onlyFeedActiveBuffToLastOne&&spellCnt<m_additionalTimes)||(_onlyFeedActiveBuffToFirstOne&&spellCnt!=0))return null;return _activeBuffs; }
    [Rva(0xf83110)] public override void DoAttach(Entity owner) { base.DoAttach(owner);if(_splitDamage){if(m_damageSplitter==null)m_damageSplitter=new MeleeModifierSplitter(new ModifierSplitter.Options{splitTimes=m_additionalTimes+1});m_damageSplitter.Reset(m_actions,m_damageNode);} }
    [Rva(0xf83610)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);m_additionalTimes=_additionalTimes;if(blackboard==null){m_triggerDelta=_triggerDelta;return;}if(blackboard.TryGetInt("times",out var n))m_additionalTimes=Math.Max(0,n-1);m_triggerDelta=blackboard.GetFloatOrDefault("hit_interval",_triggerDelta,false); }
    [Rva(0xf82c60)] public override bool CheckAnotherSpell(int spellCnt) { if(_refreshTimesOnCheckAnotherSpell&&blackboard!=null&&blackboard.TryGetInt("times",out var n))m_additionalTimes=Math.Max(0,n-1);if(_refreshInputTargetOnCheckSpell){var t=_refreshInputTargetTrigger;if(t==null&&owner is Unit)t=((Unit)owner).attackTrigger;if(t!=null){t.Search(false);if(t.target==null)return false;m_inputTarget=new KeyValuePair<Vector2,ObjectPtr<Entity>>(t.target.mapPosition,t.target);}}return spellCnt<=m_additionalTimes; }
    [Rva(0xf83460)] public override void DoEmitAudioSignalForSpellOn() { bool suffix=_addSpellCntToAllSignalId||(_addSpellCntToLastSignalId&&m_additionalTimes<=spellCnt);var key=signalId;if(suffix)key=HGString.Format("{0}.{1}",key,spellCnt);BattleController.PlayAudioAtPos("ON_ABILITY_ON",key,owner.worldPosition,owner); }
    [Rva(0xf83250)] public override void DoEmitAudioSignalForHit(Entity target) { var key=signalId;if(_addSpellCntToAllHitSignalId)key=HGString.Format("{0}.{1}",key,spellCnt);BattleController.PlayAudioAtPos("ON_ABILITY_HIT",key,target!=null?target.worldPosition:Vector3.zero,m_owner.Lock()); }
    [Rva(0xf838e0)] public override void OnCastStart() { if(_refreshTimesOnCastStart&&blackboard!=null&&blackboard.TryGetInt("times",out var n))m_additionalTimes=Math.Max(0,n-1);base.OnCastStart();if(_splitDamage)m_damageSplitter.OnStart();if(_waitAttackEventForAllAttacks)m_multiEventListener.Bind(Entity.Event.ON_ATTACK_EVENT,owner); }
    [Rva(0xf83840)] public override void OnCastEnd(FinishReason reason) { base.OnCastEnd(reason);if(_waitAttackEventForAllAttacks)m_multiEventListener.Unbind(); }
    [Rva(0xf82f90)] public override void DoApplyActionsOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions) { if(!_splitDamage){base.DoApplyActionsOnTarget(target,actions);return;}m_damageSplitter.BeforeApply(owner,target,spellCnt==0,m_inputTarget.Value.Lock());base.DoApplyActionsOnTarget(target,actions);m_damageSplitter.AfterApply(owner,target); }
    [Rva(0xf83a10)] public override IEnumerator OnWaitForPreDelay() { return new _OnWaitForPreDelay_d__37(0){__4__this=this}; }
    [Rva(0xf83ac0)] public override IEnumerator OnWaitForTriggerDelta() { return new _OnWaitForTriggerDelta_d__38(0){__4__this=this}; }
    [Rva(0xf83be0)] public MultiMeleeAttack() { throw new NoImpl(0xf83be0); }
    [Rva(0xf83b70)] public IEnumerator __n__0() { return base.OnWaitForPreDelay(); }

    public sealed partial class _OnWaitForPreDelay_d__37 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public MultiMeleeAttack __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPreDelay_d__37(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xf85f20)] public bool MoveNext() { if(__1__state==0){__1__state=-1;__2__current=__4__this.__n__0();__1__state=1;return true;}if(__1__state==1){__1__state=-1;if(__4__this._waitAttackEventForAllAttacks&&__4__this.waitForAttackEvent)__4__this.m_multiEventListener.ConsumeNext();}return false; }
        [Rva(0xf85fc0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPreDelay_d__37() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _OnWaitForTriggerDelta_d__38 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public MultiMeleeAttack __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForTriggerDelta_d__38(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xf860d0)] public bool MoveNext() { if(__1__state==0){__1__state=-1;if(!__4__this._waitAttackEventForAllAttacks){__2__current=AsyncUtil.WaitForFixedSeconds(__4__this.m_triggerDelta*__4__this.m_animScale);__1__state=2;}else{__2__current=AsyncUtil.WaitWhileForFixedSeconds(__4__this.m_multiEventListener.CheckNotReceivedNext,__4__this.m_cachedDuration);__1__state=1;}return true;}if(__1__state==1){__1__state=-1;__4__this.m_multiEventListener.ConsumeNext();}else if(__1__state==2)__1__state=-1;return false; }
        [Rva(0xf86220)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForTriggerDelta_d__38() { } // Placeholder: for subclasses and for loading snapshots
    }
}
