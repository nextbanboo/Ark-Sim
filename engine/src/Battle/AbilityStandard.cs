using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class AbilityStandard : Ability
{
    public bool _ignoreIfOwnerDead;
    public bool _forceAsDmgOrHealAbility;
    public List<ObjectPtr<Entity>> m_castTargets;
    public KeyValuePair<Vector2, ObjectPtr<Entity>> m_inputTarget;
    public float m_playbackSpeed;
    public Behaviour[] m_behaviours;
    public bool m_isDmgOrHealAbility;
    public ActionPurposeMask m_purposeMask;
    public EventPool.EventCallbackDelegate m_onAttackFinishedCb;
    public EventPool.EventCallbackDelegate m_onStunnedChangedCb;
    public EventPool.EventCallbackDelegate m_onFrozenChangedCb;
    public EventPool.EventCallbackDelegate m_onLevitateChangedCb;
    public bool m_isPredelay;

    public List<ObjectPtr<Entity>> castTargets
    {
        [Rva(0x609c40)] get { return m_castTargets; }
    }
    public KeyValuePair<Vector2, ObjectPtr<Entity>> inputTarget
    {
        [Rva(0x609d00)] get { return m_inputTarget; }
    }
    public abstract SelectTargetSource selectTargetSource { get; }
    public virtual SelectTargetTiming selectTargetTiming
    {
        [Rva(0x609fd0)] get { return SelectTargetTiming.AT_BEGINING; }
    }
    public float playbackSpeed
    {
        [Rva(0x609f10)] get { return m_playbackSpeed; }
        [Rva(0x60a170)] set { m_playbackSpeed = value; }
    }
    public abstract bool alwaysIncludeTarget { get; }
    public override bool allowNoTarget
    {
        [Rva(0x609bc0)] get { return selectTargetSource == SelectTargetSource.NONE; }
    }
    public virtual bool onlyTrigAudioSignalForFirstSpell
    {
        [Rva(0x609eb0)] get { return false; }
    }
    public virtual bool onlyTrigAudioSignalForFirstHit
    {
        [Rva(0x609e50)] get { return false; }
    }
    public int spellCnt { get; set; }
    public bool firstAttack { get; set; }
    public override ActionPurposeMask purposeMask
    {
        [Rva(0x609f70)] get { return m_purposeMask; }
    }
    public bool isAttackFinished { get; set; }
    public override bool isPredelay
    {
        [Rva(0x609df0)] get { return m_isPredelay; }
    }
    [Rva(0x605850)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options); for(int i=0;i<m_behaviours.Length;++i) m_behaviours[i].SetData(blackboard); m_purposeMask=GeneratePurposeMask(); }
    [Rva(0x609700)] public bool _CheckGameObjectActiveBeforeCast() { _=gameObject.activeInHierarchy;return gameObject.activeInHierarchy; }
    [Rva(0x6046b0)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) { if(target==null && allowNoTarget)return CastDirectly(finishCb,firstAttack);this.firstAttack=firstAttack;if(target==null && selectTargetSource==SelectTargetSource.FROM_OWNER)target=m_owner.Lock();if(target==null || !isReady || !_CheckGameObjectActiveBeforeCast())return false;CleanupForNextCast();m_inputTarget=Misc.MakePair(target.mapPosition,new ObjectPtr<Entity>(target));if((selectTargetTiming==SelectTargetTiming.AT_BEGINING || selectTargetTiming==SelectTargetTiming.RESELECT_IF_TARGET_DEAD) && !UpdateTargets(false))return false;
RegisterFinishCallbackOnce(finishCb);m_cooldownTimer.Reset(true);StartCastingInternal();BattleController.StartBattleCoroutine(this,_DoCast());return true; }
    [Rva(0x604110)] public override bool CastDirectly(FinishCallbackDelegate finishCb, bool firstAttack) { if(m_owner.Lock()==null)return false;if(!allowNoTarget&&!BattleUtil.ValidAndAlive(m_owner))return false;if(!_CheckGameObjectActiveBeforeCast())return false;CleanupForNextCast();this.firstAttack=firstAttack;m_inputTarget=Misc.MakePair(GetCastDirectlyMapPosition(),new ObjectPtr<Entity>(null));if((selectTargetTiming==SelectTargetTiming.AT_BEGINING || selectTargetTiming==SelectTargetTiming.RESELECT_IF_TARGET_DEAD) && !UpdateTargets(false))return false;
RegisterFinishCallbackOnce(finishCb);m_cooldownTimer.Reset(true);StartCastingInternal();BattleController.StartBattleCoroutine(this,_DoCast());return true; }
    [Rva(0x604400)] public override bool CastToInputPosition(Vector2 inputPos, FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0x604400); }
    [Rva(0x606860)] public virtual Vector2 GetCastDirectlyMapPosition() { var local=m_owner.Lock().transform.localPosition; return new Vector2(local.x,local.y); }
    [Rva(0x6088a0)] public override void StopAffect() { base.StopAffect(); for(int i=0;i<m_behaviours.Length;++i)m_behaviours[i].OnStopAffect(); }
    [Rva(0x604b20)] public override bool CheckAtPreCastPhase() { return spellCnt==0; }
    public T GetFirstBehaviourOrNull<T>() where T : Behaviour { foreach(var b in m_behaviours)if(b is T value && value!=null)return value;return null; }
    [Rva(0x604d70)] public override void CleanupForNextCast() { base.CleanupForNextCast(); m_castTargets.Clear(); m_isPredelay=false; }
    [Rva(0x607ab0)] public virtual void OnEvent(Event ev, bool runAction) { if(runAction){var guard=context.BeginChangeGard(); try { guard.ability=this; guard.source=m_owner.Lock(); var actions=GetEventActions(ev); if(actions!=null){var snapshot=context.TakeSnapshot(); Torappu.Battle.Action.ActionUtil.RunActions(actions,Torappu.Battle.Action.ActionNode.SourceType.FROM_ABILITY,blackboard,ref snapshot);} } finally {guard.Dispose();}} for(int i=0;i<m_behaviours.Length;++i) m_behaviours[i].OnEvent(ev); }
    public abstract IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev);
    [Rva(0x6063f0)] public override void GatherBuffs(List<BuffData> buffs) { throw new NoImpl(0x6063f0); }
    [Rva(0x606510)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0x606510); }
    [Rva(0x606630)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x606630); }
    [Rva(0x6062d0)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0x6062d0); }
    [Rva(0x608550)] public void PlayCheckPointSignal(object arg) { BattleController.PlayAudioAtPos("ON_ABILITY_CHECK_POINT",signalId,owner!=null?owner.worldPosition:Vector3.zero,owner); }
    [Rva(0x607020)] public virtual void OnCastOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { if(!onlyTrigAudioSignalForFirstHit||spellCnt==0)DoEmitAudioSignalForHit(target);context.m_target.Push(target);context.m_mainTarget.Push(m_inputTarget.Value.Lock());AbilityAttachment.Apply(attachments,target,m_owner.Lock(),this,blackboard);if(buffs!=null&&CheckActiveBuffs(target,buffs)){for(int i=0;i<buffs.Count;i++){if(!BuffDBUtil.TryGetBuff(buffs[i],out var b))throw new GameDataException(string.Concat("[Entity] Buff key ",buffs[i].buffKey," is invalid or template key ",buffs[i].templateKey," is invalid!"));if(!damageMissFlag||!b.data.isDamageMissable)target.AddBuff(b,m_owner.Lock(),this,blackboard,null,null,null);}}DoApplyActionsOnTarget(target,actions);context.m_mainTarget.Pop();context.m_target.Pop();for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnCastOnTarget(target);var o=m_owner.Lock();if(o!=null)o.OnAbilityCastOnTarget(this,target); }
    [Rva(0x604e20)] public virtual void DoApplyActionsOnTarget(Entity target, IList<Torappu.Battle.Action.ActionNode> actions) { Torappu.Battle.Action.ActionUtil.RunActions(actions,Torappu.Battle.Action.ActionNode.SourceType.FROM_ABILITY,blackboard); }
    public abstract IEnumerator OnWaitForPreDelay();
    public abstract IEnumerator OnWaitForPostDelay();
    [Rva(0x6084c0)] public virtual IEnumerator OnWaitForTriggerDelta() { return new _OnWaitForTriggerDelta_d__74(0); }
    [Rva(0x608160)] public virtual bool OnSpellStart() { if(!BattleUtil.ValidAndAlive(m_owner,_ignoreIfOwnerDead)){FinishIfNot(FinishReason.OWNER_DEAD,false); return false;} var own=m_owner.Lock(); if(!own.CanDoAbilitySpellOn(this,out var reason)){FinishIfNot(reason,false);return false;} return ExecuteSpell(own); }
    [Rva(0x605c40)] public virtual bool ExecuteSpell(Entity owner) { context.m_ability.Push(this);context.m_source.Push(owner);var buffs=GetActiveBuffs();var attachments=this.owner!=null?this.owner.GetAbilityAttachments(options.familyGroup):null;var actions=GetEventActions(Event.ON_SPELL_ON);OnEvent(Event.ON_SPELL_ON,false);if(owner!=null){var stack=context.m_mainTarget;stack.Push(m_inputTarget.Value.Lock());owner.OnAbilitySpellOn(this);context.m_mainTarget.Pop();}if(!onlyTrigAudioSignalForFirstSpell||spellCnt==0)DoEmitAudioSignalForSpellOn();bool hit=DoCastOnTargets(actions,buffs,attachments);if(m_isDmgOrHealAbility){if((hit||allowNoTarget)&&spellCnt==0)OnOutputAttackOrHeal();if(m_isDmgOrHealAbility&&(hit||allowNoTarget)&&this.owner!=null)this.owner.OnOutputAttackOrHealEachSpell(this);}bool done=hit||DoOnHasNoTarget(actions,buffs,attachments);context.m_source.Pop();context.m_ability.Pop();return done; }
    [Rva(0x605610)] public virtual bool DoOnHasNoTarget(IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { if(allowNoTarget){context.m_target.Push(null);context.m_mainTarget.Push(null);Torappu.Battle.Action.ActionUtil.RunActions(actions,Torappu.Battle.Action.ActionNode.SourceType.FROM_ABILITY,blackboard);context.m_mainTarget.Pop();context.m_target.Pop();return true;}FinishIfNot(FinishReason.TARGET_DEAD,false);return false; }
    [Rva(0x607700)] public override void OnCastStart() { isAttackFinished=false; DoUpdatePlaybackSpeed(UpdatePlaybackSpeedTiming.ON_CAST_START); var own=owner; DoEmitAudioSignalForCastStart(); if(own!=null){_EnsureOwnerEventCallbacks();own.eventPool.On(Entity.Event.ON_ATTACK_FINISHED_EVENT,m_onAttackFinishedCb); own.eventPool.On(Entity.Event.ON_STUNNED,m_onStunnedChangedCb); own.eventPool.On(Entity.Event.ON_FROZEN,m_onFrozenChangedCb); own.eventPool.On(Entity.Event.ON_LEVITATE,m_onLevitateChangedCb);own.OnAbilityStart(this);}onCastStart?.Invoke(); }
    [Rva(0x606c30)] public override void OnCastEnd(FinishReason reason) { abilityFinishReason=reason;for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnCastFinish(reason);var own=m_owner.Lock();var key=signalId;var pos=own!=null?own.worldPosition:Vector3.zero;BattleController.PlayAudioAtPos("ON_ABILITY_END",key,pos,own);if(own!=null){_EnsureOwnerEventCallbacks();own.eventPool.Remove(Entity.Event.ON_ATTACK_FINISHED_EVENT,m_onAttackFinishedCb);own.eventPool.Remove(Entity.Event.ON_STUNNED,m_onStunnedChangedCb);own.eventPool.Remove(Entity.Event.ON_FROZEN,m_onFrozenChangedCb);own.eventPool.Remove(Entity.Event.ON_LEVITATE,m_onLevitateChangedCb);own.OnAbilityFinish(this,reason);}var guard=context.BeginChangeGard();try{guard.ability=this;guard.source=m_owner.Lock();var actions=GetEventActions(Event.ON_CAST_END);if(actions!=null){var snapshot=context.TakeSnapshot();Torappu.Battle.Action.ActionUtil.RunActions(actions,Torappu.Battle.Action.ActionNode.SourceType.FROM_ABILITY,blackboard,ref snapshot);}}finally{guard.Dispose();}for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnEvent(Event.ON_CAST_END); }
    [Rva(0x6068f0)] public override void OnAttached() { DoUpdatePlaybackSpeed(UpdatePlaybackSpeedTiming.FORCE_UPDATE); m_isDmgOrHealAbility=CheckIsDamageOrHealSource(); var guard=context.BeginChangeGard(); try { guard.ability=this; guard.source=m_owner.Lock(); var actions=GetEventActions(Event.ON_ATTACHED); if(actions!=null){var snapshot=context.TakeSnapshot(); Torappu.Battle.Action.ActionUtil.RunActions(actions,Torappu.Battle.Action.ActionNode.SourceType.FROM_ABILITY,blackboard,ref snapshot);} } finally {guard.Dispose();} for(int i=0;i<m_behaviours.Length;++i) m_behaviours[i].OnEvent(Event.ON_ATTACHED); }
    [Rva(0x6080b0)] public override void OnOverload() { throw new NoImpl(0x6080b0); }
    [Rva(0x607920)] public override void OnDetached() { var own=owner; if(own!=null){_EnsureOwnerEventCallbacks();own.eventPool.Remove(Entity.Event.ON_ATTACK_FINISHED_EVENT,m_onAttackFinishedCb); own.eventPool.Remove(Entity.Event.ON_STUNNED,m_onStunnedChangedCb); own.eventPool.Remove(Entity.Event.ON_FROZEN,m_onFrozenChangedCb); own.eventPool.Remove(Entity.Event.ON_LEVITATE,m_onLevitateChangedCb);} var guard=context.BeginChangeGard(); try { guard.ability=this; guard.source=m_owner.Lock(); var actions=GetEventActions(Event.ON_DETACHED); if(actions!=null){var snapshot=context.TakeSnapshot(); Torappu.Battle.Action.ActionUtil.RunActions(actions,Torappu.Battle.Action.ActionNode.SourceType.FROM_ABILITY,blackboard,ref snapshot);} } finally {guard.Dispose();} for(int i=0;i<m_behaviours.Length;++i) m_behaviours[i].OnEvent(Event.ON_DETACHED); }
    [Rva(0x609840)] public void _EnsureOwnerEventCallbacks() { if(m_onAttackFinishedCb!=null) return; m_onAttackFinishedCb=OnAttackFinished; m_onStunnedChangedCb=OnStunnedChanged; m_onFrozenChangedCb=OnFrozenChanged; m_onLevitateChangedCb=OnLevitateChanged; }
    [Rva(0x606990)] public virtual void OnAttackFinished(object arg) { if(arg!=null&&(arg is not AbilityStandard a||a!=this))return;if(!isAttackFinished){OnEvent(Event.ON_ATTACK_FINISH,false);var e=owner;BattleController.PlayAudioAtPos("ON_ABILITY_ATTACK_FINISH",signalId,e!=null?e.worldPosition:Vector3.zero,e);}isAttackFinished=true; }
    [Rva(0x6082d0)] public virtual void OnStunnedChanged(object arg) { if(!(bool)arg)DoUpdatePlaybackSpeed(UpdatePlaybackSpeedTiming.RECOVER_FROM_INTERRUPT); }
    [Rva(0x607d90)] public virtual void OnFrozenChanged(object arg) { if(!(bool)arg)DoUpdatePlaybackSpeed(UpdatePlaybackSpeedTiming.RECOVER_FROM_INTERRUPT); }
    [Rva(0x607e50)] public virtual void OnLevitateChanged(object arg) { if(!(bool)arg)DoUpdatePlaybackSpeed(UpdatePlaybackSpeedTiming.RECOVER_FROM_INTERRUPT); }
    [Rva(0x608390)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); for(int i=0;i<m_behaviours.Length;++i) m_behaviours[i].OnTick(deltaTime); }
    [Rva(0x604a20)] public virtual bool CheckActiveBuffs(Entity target, IList<BuffData> buffs) { return true; }
    [Rva(0x604f10)] public virtual bool DoCastOnTargets(IList<Torappu.Battle.Action.ActionNode> actions, IList<BuffData> buffs, IList<IAbilityAttachment> attachments) { bool hit=false;for(int i=0;i<m_castTargets.Count;i++){if(!BattleUtil.ValidAndAlive(m_castTargets[i]))continue;var t=m_castTargets[i].Lock();hit=true;OnCastOnTarget(t,actions,buffs,attachments);if(selector!=null)selector.OnCastedOnTarget(t);if(CheckFinished())return true;}return hit; }
    [Rva(0x609790)] public IEnumerator _DoCast() { return new __DoCast_d__91(0){__4__this=this}; }
    [Rva(0x608c60)] public virtual bool UpdateTargets(bool updateInputPos) { var current=m_inputTarget.Value.Lock();if(updateInputPos&&current!=null)m_inputTarget=new KeyValuePair<Vector2,ObjectPtr<Entity>>(current.mapPosition,m_inputTarget.Value);var pos=m_inputTarget.Key;m_castTargets.Clear();ReusableList<Entity> list;switch(selectTargetSource){case SelectTargetSource.NONE:return true;case SelectTargetSource.FROM_OWNER:if(selector==null||!m_owner.isValid)goto Include;list=selector.FindTargets_DISPOSE(m_owner.Lock());break;case SelectTargetSource.INPUT_TARGET:if(selector==null||current==null)goto Include;list=selector.FindTargets_DISPOSE(current);break;case SelectTargetSource.INPUT_POINT:if(selector==null)goto Include;list=selector.FindTargets_DISPOSE(pos);break;case SelectTargetSource.INPUT_GRID_POS:if(selector==null)goto Include;list=selector.FindTargets_DISPOSE(GridPosition.FromVectorPosition(pos).asLocalPosition);break;default:goto Include;}using(list){for(int i=0;i<list.Count;i++)m_castTargets.Add(new ObjectPtr<Entity>(list[i]));}
Include:if(alwaysIncludeTarget&&current!=null&&current.alive&&!m_castTargets.Contains(new ObjectPtr<Entity>(current))){if(m_castTargets.Count>0)m_castTargets.RemoveAt(m_castTargets.Count-1);m_castTargets.Add(new ObjectPtr<Entity>(current));}return allowNoTarget||m_castTargets.Count>0; }
    [Rva(0x604ab0)] public virtual bool CheckAnotherSpell(int spellCnt) { return false; }
    [Rva(0x604bd0)] public bool CheckFinished() { if(m_isCasting){ if(BattleUtil.ValidAndAlive(m_owner,_ignoreIfOwnerDead)) return false; FinishIfNot(FinishReason.OWNER_DEAD,false); }return true; }
    [Rva(0x605a20)] public bool DoUpdatePlaybackSpeed(UpdatePlaybackSpeedTiming timing) { bool ok=UpdatePlaybackSpeed(timing,out float speed); float selected=ok?speed:0f; for(int i=m_behaviours.Length-1;i>=0;--i) if(m_behaviours[i].UpdatePlaybackSpeed(timing,out speed)){ok=true;selected=speed;} if(ok) m_playbackSpeed=selected<0.01f?0.01f:(selected>100f?100f:selected); return ok; }
    [Rva(0x608bd0)] public virtual bool UpdatePlaybackSpeed(UpdatePlaybackSpeedTiming timing, out float animSpeed) { animSpeed=1f;return false; }
    [Rva(0x604cd0)] public virtual bool CheckIsDamageOrHealSource() { m_purposeMask=GeneratePurposeMask(); return _forceAsDmgOrHealAbility || (m_purposeMask & (ActionPurposeMask.DAMAGE|ActionPurposeMask.HEAL))!=0; }
    [Rva(0x606780)] public virtual ActionPurposeMask GeneratePurposeMask() { return Torappu.Battle.Action.ActionUtil.GeneratePurposeMask(GetProjectileActions(Projectile.Event.ON_HIT_OBJECT,null)) | Torappu.Battle.Action.ActionUtil.GeneratePurposeMask(GetEventActions(Event.ON_SPELL_ON)); }
    [Rva(0x6054f0)] public virtual void DoEmitAudioSignalForSpellOn() { var key=signalId;var pos=owner.worldPosition;BattleController.PlayAudioAtPos("ON_ABILITY_ON",key,pos,owner); }
    [Rva(0x605160)] public virtual void DoEmitAudioSignalForCastStart() { var key=signalId;var pos=owner!=null?m_owner.Lock().worldPosition:Vector3.zero;BattleController.PlayAudioAtPos("ON_ABILITY_START",key,pos,owner); }
    [Rva(0x605350)] public virtual void DoEmitAudioSignalForHit(Entity target) { var key=signalId;var pos=target!=null?target.worldPosition:Vector3.zero;BattleController.PlayAudioAtPos("ON_ABILITY_HIT",key,pos,m_owner.Lock()); }
    [Rva(0x608750)] public override void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0x608750); }
    [Rva(0x607fe0)] public virtual void OnOutputAttackOrHeal() { if(owner==null)return;owner.OnOutputAttackOrHeal(this); }
    [Rva(0x607f10)] public virtual void OnOutputAttackOrHealEachSpell() { throw new NoImpl(0x607f10); }
    [Rva(0x603fe0)] public virtual void Awake() { m_behaviours=GetComponents<Behaviour>();for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].Init(this); }
    [Rva(0x609a20)] public AbilityStandard() { throw new NoImpl(0x609a20); }

    public enum Event
    {
        ON_ATTACHED = 0,
        ON_DETACHED = 1,
        ON_CAST_START = 2,
        ON_CAST_END = 3,
        ON_SPELL_ON = 4,
        ON_SPELL_END = 5,
        ON_ATTACK_FINISH = 6,
        ON_ATTACK_CHECK_POINT = 7,
        ON_OVERLOAD = 8,
    }

    public enum SelectTargetSource
    {
        NONE = 0,
        FROM_OWNER = 1,
        INPUT_TARGET = 2,
        INPUT_POINT = 3,
        INPUT_GRID_POS = 4,
    }

    public enum SelectTargetTiming
    {
        AT_BEGINING = 0,
        BEFORE_SPELL_START = 1,
        RESELECT_IF_TARGET_DEAD = 2,
        BEFORE_FIRST_SPELL_START = 3,
    }

    public enum UpdatePlaybackSpeedTiming
    {
        FORCE_UPDATE = 0,
        ON_CAST_START = 1,
        RECOVER_FROM_INTERRUPT = 2,
    }

    public abstract partial class Behaviour : MonoBehaviour
    {
        public AbilityStandard ability { get; set; }
        public Entity owner
        {
            [Rva(0x611b40)] get { return ability.m_owner.Lock(); }
        }
        public bool firstAttack
        {
            [Rva(0x611880)] get { return ability.firstAttack; }
        }
        public KeyValuePair<Vector2, ObjectPtr<Entity>> inputTarget
        {
            [Rva(0x611960)] get { return ability.m_inputTarget; }
        }
        public virtual float playbackSpeed
        {
            [Rva(0x611bf0)] get { return ability.m_playbackSpeed; }
        }
        public List<ObjectPtr<Entity>> castTargets
        {
            [Rva(0x6117d0)] get { return ability.m_castTargets; }
        }
        public Options options
        {
            [Rva(0x611a30)] get { return ability.options; }
        }
        public int spellCnt
        {
            [Rva(0x611ce0)] get { return ability.spellCnt; }
        }
        [Rva(0x611240)] public virtual void Init(AbilityStandard ability) { this.ability = ability; }
        [Rva(0x611620)] public virtual void SetData(Blackboard blackboard) { }
        [Rva(0x611410)] public virtual void OnCastStart() { }
        [Rva(0x6112f0)] public virtual void OnAttackTimeChanged(FP newValue) { }
        [Rva(0x611350)] public virtual void OnCastFinish(FinishReason reason) { }
        [Rva(0x611470)] public virtual void OnEvent(Event ev) { }
        [Rva(0x6113b0)] public virtual void OnCastOnTarget(Entity target) { }
        [Rva(0x6114d0)] public virtual void OnStopAffect() { }
        [Rva(0x611530)] public virtual void OnTick(FP deltaTime) { }
        [Rva(0x611680)] public virtual bool UpdatePlaybackSpeed(UpdatePlaybackSpeedTiming timing, out float playbackSpeed) { playbackSpeed=1f;return false; }
        [Rva(0x611590)] public virtual void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { }
        [Rva(0x611710)] public Behaviour() { throw new NoImpl(0x611710); }
    }

    public sealed partial class __DoCast_d__91 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public AbilityStandard __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoCast_d__91(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x6331d0)] public bool MoveNext() { var a=__4__this;switch(__1__state){case 0:__1__state=-1;for(int i=0;i<a.m_behaviours.Length;i++)a.m_behaviours[i].OnCastStart();a.OnEvent(Event.ON_CAST_START,true);a.m_isPredelay=true;__2__current=a.OnWaitForPreDelay();__1__state=1;return true;case 1:__1__state=-1;a.m_isPredelay=false;a.spellCnt=0;a.owner.OnBeforeAbilitySpellOn(a);break;case 2:__1__state=-1;break;case 3:__1__state=-1;a.FinishIfNot(FinishReason.NORMAL_EXIT,false);BattleController.instance.eventPool.Emit(BattleEvent.ON_ABILITY_CASTED,a);return false;default:return false;}
if(a.selectTargetTiming==SelectTargetTiming.BEFORE_SPELL_START && !a.UpdateTargets(true))goto NoTarget;
if(a.selectTargetTiming==SelectTargetTiming.BEFORE_FIRST_SPELL_START && a.spellCnt==0 && !a.UpdateTargets(true))goto NoTarget;
if(a.selectTargetTiming==SelectTargetTiming.RESELECT_IF_TARGET_DEAD){var t=a.m_inputTarget.Value.Lock();if(t==null||!t.alive){if(!a.UpdateTargets(true))goto NoTarget;if(a.m_castTargets!=null&&a.m_castTargets.Count!=0){var n=a.m_castTargets[0].Lock();if(n!=null)a.m_inputTarget=new KeyValuePair<Vector2,ObjectPtr<Entity>>(n.mapPosition,n);}}}
if(!a.OnSpellStart()||!a.isCasting)return false;int next=a.spellCnt+1;a.spellCnt=next;if(a.CheckAnotherSpell(next)){__2__current=a.OnWaitForTriggerDelta();__1__state=2;return true;}a.OnEvent(Event.ON_SPELL_END,true);if(a.owner!=null&&(a.owner.alive||a._ignoreIfOwnerDead)){__2__current=a.OnWaitForPostDelay();__1__state=3;return true;}a.FinishIfNot(FinishReason.OWNER_DEAD,false);return false;
NoTarget:a.FinishIfNot(FinishReason.TARGET_DEAD,false);return false; }
        [Rva(0x633890)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoCast_d__91() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _OnWaitForTriggerDelta_d__74 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForTriggerDelta_d__74(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x632700)] public bool MoveNext() { switch (__1__state) { case 0: __1__state = -1; __2__current = Yields.sharedWaitForFixedUpdate; __1__state = 1; return true; case 1: __1__state = -1; break; } return false; }
        [Rva(0x632790)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForTriggerDelta_d__74() { } // Placeholder: for subclasses and for loading snapshots
    }
}
