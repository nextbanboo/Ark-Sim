using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class Projectile : BObject, IEffectSource, IProjectileSource, IBuffSource, IGraphicFollowSource
{
    public float _randomDelayToBorn;
    public string _randomDelayToBornKey;
    public Transform _bodyTransform;
    public float _keepAlreadyHitTime;
    public string _mainEffect;
    public bool _clearMainEffectWhenReached;
    public ActionController _actionController;
    public bool _fixDealHitTargetLeft;
    public bool _stopGraphicProjectileWhenClearMainEffect;
    public string _overrideAudioSignal;
    public bool _fireProjectileReachedEvent;
    public OuterAdjustable _eliminatableStatus;
    public OuterAdjustable _movementAdjustableStatus;
    public bool _managedBySource;
    public ProjectileType _projectileType;
    public bool _containsChildrenBehaviours;
    public bool _canHitSameTargetMultipleTimes;
    public Action<Projectile>[] m_eventCallbacks;
    public FP m_lifeTime;
    public int m_maxHitNum;
    public bool m_isStopped;
    public bool m_isEliminated;
    public bool m_hasReached;
    public bool m_hasHitTraceTarget;
    public int m_currentHitNum;
    public FP m_keepAlreadyHitTime;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_mainEffect;
    public ExtraFollowEffectManager m_extraFollowEffectManager;
    public Type m_type;
    public EffectReplacePair[] m_effectReplacePairs;
    public Projectile m_graphicProjectile;
    public List<int> m_ExtraLogIds;
    public BasicMovement m_movement;
    public ObjectPtr<Entity> m_source;
    public Vector2 m_sourceMapPos;
    public Vector2 m_startMapPos;
    public ObjectPtr<Entity> m_traceTarget;
    public Vector2? m_traceTargetMapPos;
    public ObjectPtr<Ability> m_ability;
    public Behaviour[] m_behaviours;
    public bool m_behavioursInited;
    public Dictionary<ObjectPtr<Entity>, FP> m_targetsAlreadyHit;
    public Blackboard m_sharedActionBlackboard;

    public bool isAlive
    {
        [Rva(0x9728e0)] get { throw new NoImpl(0x9728e0); }
    }
    public Torappu.Battle.Effects.Effect mainEffect
    {
        [Rva(0x972ac0)] get { return m_mainEffect.Lock(); }
    }
    public EffectReplacePair[] effectReplacePairs
    {
        [Rva(0x972760)] get { return m_effectReplacePairs; }
    }
    public FP currentTime { get; set; }
    public FP lifeTime
    {
        [Rva(0x972a60)] get { return m_lifeTime; }
    }
    public FP remainingTime
    {
        [Rva(0x972d60)] get { throw new NoImpl(0x972d60); }
    }
    public Transform bodyTransform
    {
        [Rva(0x9725b0)] get { return _bodyTransform; }
    }
    public Entity source
    {
        [Rva(0x972fc0)] get { return m_source.Lock(); }
    }
    public Vector2 sourceMapPos
    {
        [Rva(0x972f50)] get { return m_sourceMapPos; }
    }
    public MapLayer sourceMapLayer { get; set; }
    public Vector2 startMapPos
    {
        [Rva(0x973030)] get { return m_startMapPos; }
    }
    public Entity traceTarget
    {
        [Rva(0x9732f0)] get { return m_traceTarget.Lock(); }
    }
    public Vector2? traceTargetMapPos
    {
        [Rva(0x973270)] get { return m_traceTargetMapPos; }
    }
    public Ability ability
    {
        [Rva(0x972310)] get { return m_ability.Lock(); }
    }
    public Type type
    {
        [Rva(0x973360)] get { return m_type; }
    }
    public ProjectileType projectileType
    {
        [Rva(0x972d00)] get { return _projectileType; }
    }
    public Vector3 projectileDirection
    {
        [Rva(0x972bf0)] get { throw new NoImpl(0x972bf0); }
    }
    public float timeRatio
    {
        [Rva(0x973100)] get { return MathUtil.IsZero(m_lifeTime) ? 1f : (float)MathUtil.Clamp01(currentTime / m_lifeTime); }
    }
    public bool movementAdjustable { get; set; }
    public virtual bool eliminatable { get; set; }
    public bool isEliminated
    {
        [Rva(0x972940)] get { return m_isEliminated; }
    }
    public bool hasHitTraceTarget
    {
        [Rva(0x972820)] get { return m_hasHitTraceTarget; }
    }
    public Transform targetTransform { get; set; }
    public Context context
    {
        [Rva(0x972610)] get { throw new NoImpl(0x972610); }
    }
    public Blackboard blackboard
    {
        [Rva(0x972540)] get { return _actionController.blackboard; }
    }
    public Blackboard sharedActionBlackboard
    {
        [Rva(0x972e90)] get { return m_sharedActionBlackboard; }
    }
    public abstract bool stopAfterMaxHit { get; }
    public abstract bool stopAfterFirstHit { get; }
    public abstract bool stopWhenSourceInvalid { get; }
    public abstract bool alwaysHitTraceTargetInTheEnd { get; }
    public abstract bool alwaysHitTraceTargetWhenReached { get; }
    public abstract bool alwaysReachInTheEnd { get; }
    public bool alwaysHitTraceTarget
    {
        [Rva(0x972380)] get { throw new NoImpl(0x972380); }
    }
    public string key { get; set; }
    public string originalKey { get; set; }
    public string audioSignalKey
    {
        [Rva(0x972430)] get { return !string.IsNullOrEmpty(_overrideAudioSignal) ? _overrideAudioSignal : originalKey; }
    }
    public bool isStopped
    {
        [Rva(0x9729a0)] get { return m_isStopped; }
    }
    public bool hasReached
    {
        [Rva(0x972880)] get { return m_hasReached; }
    }
    public bool damageMissFlag { get; set; }
    public Behaviour[] behaviours
    {
        [Rva(0x9724e0)] get { return m_behaviours; }
    }
    [Rva(0x96e030)] public override void OnAllocate() { base.OnAllocate(); m_behavioursInited=false; }
    [Rva(0x96f0f0)] public override void OnRecycle() { m_sharedActionBlackboard=null; BattleController.instance.UnregisterBObject(this); instanceUid=0; }
    [Rva(0x96d7f0)] public void Init(string key, ILocatable start, ILocatable target, Ability ability, Type type, string originalKey, EffectReplacePair[] effectReplacePairs, Blackboard sharedActionBlackboard) { this.key=key;this.originalKey=originalKey;m_source=ability.owner;sourceMapLayer=ability.owner.mapLayer;m_sourceMapPos=m_source.isValid?m_source.Lock().mapPosition:Vector2.zero;m_ability=ability;
        damageMissFlag=m_ability.isValid && m_ability.Lock().damageMissFlag;m_effectReplacePairs=effectReplacePairs;m_type=type;_actionController.Init(ability,this);
        m_startMapPos=start.mapPosition;base.Init(source.side,source.playerSide,start.mapPosition,start.height);_InitInline(target,start,sharedActionBlackboard);
        var db=ExtraBattleLogDB.instance;var sourceId=source!=null?source.id:string.Empty;var mode=(source as Character)!=null?HGString.Int2Str(((Character)m_source.Lock()).currentModeIndex):string.Empty;
        db.FetchLoggerIds(m_ExtraLogIds,ExtraLogType.PROJECTILEBORN,sourceId,mode,originalKey,ability!=null?ability.extraDataId:string.Empty);if(_managedBySource && m_source.isValid)source.managedProjectiles.Add(this); }
    [Rva(0x96c9f0)] public void Init(string key, Entity source, ILocatable start, ILocatable target, Ability ability, Type type, string originalKey, EffectReplacePair[] effectReplacePairs) { throw new NoImpl(0x96c9f0); }
    [Rva(0x96cfd0)] public void Init(string key, Projectile sourceProjectile, ILocatable target, Type type, string originalKey, EffectReplacePair[] effectReplacePairs) { throw new NoImpl(0x96cfd0); }
    [Rva(0x971420)] public void _InitInline(ILocatable target, ILocatable start, Blackboard sharedActionBlackboard) { ResetAll();m_sharedActionBlackboard=sharedActionBlackboard;m_lifeTime=(FP)GetLifeTime();m_maxHitNum=GetMaxHitNum();m_keepAlreadyHitTime=GetKeepAlreadyHitTime();
        if(_bodyTransform==null)_bodyTransform=transform;SetTraceTarget(target);
        for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].Init(start,target,this);m_behavioursInited=true;_InitOuterAdjustableSettings();
        var rand=BattleController.isDeterministic?BattleController.randomImp:BattleController.randomTrivial;float delay=_randomDelayToBorn;
        if(!string.IsNullOrEmpty(_randomDelayToBornKey) && _actionController.blackboard!=null)delay=_actionController.blackboard.GetFloatOrDefault(_randomDelayToBornKey,delay,false);
        if(delay<0f)delay=0f;delay=MathUtil.IsZero(delay)?0f:rand.Range(0f,delay);
        if(!MathUtil.GT(delay,0f)){OnProjectileBorn();return;}gameObject.SetActive(false);AsyncUtil.InvokeFixedDelayGlobal(_DelayToBorn,delay); }
    [Rva(0x971c50)] public static float _ResolveRandomDelayToBornMax(Blackboard blackboard, string key, float fallback) { throw new NoImpl(0x971c50); }
    [Rva(0x96fd80)] public void RegisterMovement(BasicMovement movement) { m_movement = movement; }
    [Rva(0x9701f0)] public void SetTraceTarget(ILocatable target) { if(target is Entity entity){m_traceTarget=entity;m_traceTargetMapPos=entity.mapPosition;}else if(target is MountPoint mount){m_traceTarget=mount.entity;m_traceTargetMapPos=m_traceTarget.Lock().mapPosition;}else{m_traceTarget=(Entity)null;m_traceTargetMapPos=target is Tile?target.mapPosition:(Vector2?)null;} }
    [Rva(0x96b650)] public void AttachGraphicProjectile(Projectile projectile) { throw new NoImpl(0x96b650); }
    [Rva(0x96dfd0)] public void Interrupt() { StopMe(); }
    [Rva(0x970670)] public void Trigger() { _actionController._RunActions(Event.ON_PROJECTILE_TRIGGER, null); foreach (var b in m_behaviours) b.OnProjectileTrigger(); }
    [Rva(0x970790)] public bool TryEliminate() { if(!eliminatable)return false;m_isEliminated=true;StopMe();return true; }
    [Rva(0x96f740)] public void RegisterActions(Event ev, IList<Torappu.Battle.Action.ActionNode> actions, bool additive, bool cacheAtk) { if(cacheAtk && actions!=null){var n=actions.Count;for(int i=0;i<n;i++)if(actions[i] is Torappu.Battle.Action.IDamageOrHealSourceNode node)node.PreprocessForProjectile(source);}_actionController.RegisterActions(ev,actions,additive); }
    [Rva(0x96f950)] public void RegisterBuffs(IList<BuffData> buffDataList, bool additive) { _actionController.RegisterBuffs(buffDataList,additive); }
    [Rva(0x96fb50)] public void RegisterExtraBlackboard(Blackboard extraBlackboard, bool additive) { if(!additive || _actionController.blackboard==null)_actionController.blackboard=Blackboard.Of(extraBlackboard);else{_actionController.blackboard=new Blackboard(_actionController.blackboard);_actionController.blackboard.Assign(extraBlackboard);} }
    [Rva(0x96f170)] public override void OnTick(FP deltaTime) { if (m_isStopped) return; FP scale=m_movement!=null?m_movement.GetTimeScale():FP.One; currentTime += scale * deltaTime; if (((currentTime>=m_lifeTime && (m_movement==null || !m_movement.followsLogicProjectile)) || (stopWhenSourceInvalid && !BattleUtil.ValidAndAlive(m_source))) && ExtraCheckToFinish()) { StopMe(); return; } var bs=m_behaviours;for(int i=0;i<bs.Length;i++){ var b=bs[i];FP dt=b.GetTimeScale()*deltaTime; b.OnTick(dt); } }
    [Rva(0x970b80)] public void UpdateTargetGroundPosZ(ILocatable target, ref float targetGroundPosZ) { if(target!=null)targetGroundPosZ=target is MountPoint mp && mp.entity!=null ? mp.entity.mapPositionV3.z : target.mapPositionV3.z; }
    [Rva(0x96c4b0)] public virtual bool ExtraCheckToFinish() { return true; }
    [Rva(0x96bf80)] public bool DealHitTarget(Entity target, bool force) { if (CheckTargetAlreadyHitAndUpdate(target) || (!force && m_currentHitNum >= m_maxHitNum)) return false; OnHitTarget(target); ++m_currentHitNum; if ((stopAfterMaxHit && m_currentHitNum >= m_maxHitNum) || stopAfterFirstHit) StopMe(); return true; }
    [Rva(0x96bee0)] public virtual void DealHitTargetLeft(Entity target) { if(CheckTargetAlreadyHit(target)==_fixDealHitTargetLeft)OnHitTargetLeft(target); }
    [Rva(0x96c390)] public void EnsureLifeTime(FP duration, bool clearTraceTarget) { currentTime=m_lifeTime-duration;if(clearTraceTarget)m_traceTarget=(Entity)null; }
    [Rva(0x96c650)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x96c650); }
    [Rva(0x96c7d0)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x96c7d0); }
    [Rva(0x96c510)] public virtual void GatherBuffs(List<BuffData> results) { throw new NoImpl(0x96c510); }
    [Rva(0x96fa00)] public void RegisterEventCallback(Event ev, Action<Projectile> cb) { throw new NoImpl(0x96fa00); }
    [Rva(0x96b0a0)] public void ApplyAtkScaleToDamageNode(FP atkScale, bool alsoApplyToElementDamage, bool overwrite, bool oneShot) { var atk=ability as Torappu.Battle.Abilities.AbstractBasicAttack;if(atk!=null){var old=atk.atkScale;atk.ApplyAtkScale(atkScale,overwrite,true);if(alsoApplyToElementDamage)atk.ApplyElementDamageScale(atkScale,true);_actionController.RegisterActions(Event.ON_HIT_OBJECT,atk.GetProjectileActions(Event.ON_HIT_OBJECT,this),false);if(oneShot){atk.ApplyAtkScale(old,overwrite,true);if(alsoApplyToElementDamage)atk.ApplyElementDamageScale(old,true);}}
        var tile=ability as Torappu.Battle.Abilities.ProjectileToTileAbility;if(tile!=null){var old=tile.atkScale;tile.ApplyAtkScale(atkScale,overwrite,true,false);if(alsoApplyToElementDamage)tile.ApplyElementDamageScale(atkScale,true);_actionController.RegisterActions(Event.ON_HIT_OBJECT,tile.GetProjectileActions(Event.ON_HIT_OBJECT,this),false);if(oneShot){tile.ApplyAtkScale(old,overwrite,true,false);if(alsoApplyToElementDamage)tile.ApplyElementDamageScale(old,true);}}
        var heal=ability as Torappu.Battle.Abilities.Heal;if(heal!=null){var old=heal.healScale;heal.ApplyHealScale(atkScale,overwrite,true);_actionController.RegisterActions(Event.ON_HIT_OBJECT,heal.GetProjectileActions(Event.ON_HIT_OBJECT,this),false);if(oneShot)heal.ApplyHealScale(old,overwrite,true);}
        int n=m_behaviours?.Length??0; for(int i=0;i<n;i++)m_behaviours[i].TryRegisterExtraActionNode(); }
    [Rva(0x96f5d0)] public void PlayBehaviourAudio(Vector3 pos) { if(m_type!=Type.ONLY_GRAPHIC) BattleController.PlayAudioAtPos("ON_PROJECTILE_BEHAVIOUR_TRIGGER",audioSignalKey,pos,source); }
    [Rva(0x96e0a0)] public void OnAttackTimeChanged(FP newValue) { for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnAttackTimeChanged(newValue); }
    [Rva(0x96ff30)] public void ResetAll() { m_sharedActionBlackboard=null; currentTime=(FP)0; m_currentHitNum=0; m_isEliminated=false; m_hasReached=false; m_isStopped=false; m_hasHitTraceTarget=false; if (m_extraFollowEffectManager?.m_effects!=null) for(int i=m_extraFollowEffectManager.m_effects.Count-1;i>=0;--i) m_extraFollowEffectManager.FinishAt(i); m_targetsAlreadyHit.Clear(); for(int i=0;i<m_eventCallbacks.Length;++i) m_eventCallbacks[i]=null; }
    [Rva(0x970ae0)] public void UpdateStartMapPosition(ILocatable locatable) { throw new NoImpl(0x970ae0); }
    public abstract float GetLifeTime();
    public abstract int GetMaxHitNum();
    [Rva(0x96c960)] public virtual FP GetKeepAlreadyHitTime() { return (FP)_keepAlreadyHitTime; }
    [Rva(0x96e9a0)] public virtual void OnProjectileBorn() { _CreateMainEffect(_mainEffect);_actionController._RunActions(Event.ON_PROJECTILE_BORN,null);if(m_type!=Type.ONLY_GRAPHIC && source!=null)source.OnProjectileBorn(this);for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnProjectileBorn();Born();if(m_type!=Type.ONLY_GRAPHIC){BattleController.instance.logger.LogExtraBattleInfoAddCount(ExtraLogType.PROJECTILEBORN,m_ExtraLogIds);BattleController.PlayAudioAtPos("ON_PROJECTILE_BORN",audioSignalKey,worldPosition,m_source.Lock());} }
    [Rva(0x96edd0)] public virtual void OnProjectileStop() { if(!m_isEliminated){if(alwaysHitTraceTargetInTheEnd)_DealHitTraceTarget();if(alwaysReachInTheEnd)OnProjectileReached();}_actionController.OnProjectileStop();for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnProjectileStop();if(m_extraFollowEffectManager?.m_effects!=null)for(int i=m_extraFollowEffectManager.m_effects.Count-1;i>=0;--i)if(m_extraFollowEffectManager.m_effects[i].clearOnProjectileStop)m_extraFollowEffectManager.FinishAt(i);ClearMainEffectIfNot();if(m_type!=Type.ONLY_GRAPHIC)BattleController.PlayAudioAtPos("ON_PROJECTILE_STOP",audioSignalKey,worldPosition,m_source.Lock()); }
    [Rva(0x96e5b0)] public virtual void OnHitTarget(Entity target) { UpdateAlreadyHit(target);
        OnBehavioursHitTarget(target);
        if(m_type!=Type.ONLY_GRAPHIC && source!=null)source.OnProjectileHitTarget(this,target);
        _actionController.OnHitTarget(target);
        if(m_type!=Type.ONLY_GRAPHIC)BattleController.PlayAudioAtPos("ON_PROJECTILE_HIT",audioSignalKey,worldPosition,source);
        if(m_mainEffect.isValid && m_mainEffect.Lock() is Torappu.Battle.Effects.ProjectileEffect fx)fx.OnProjectileHit();
        if(m_extraFollowEffectManager?.m_effects!=null)for(int i=m_extraFollowEffectManager.m_effects.Count-1;i>=0;i--)if(m_extraFollowEffectManager.m_effects[i].clearOnProjectileHit)m_extraFollowEffectManager.FinishAt(i); }
    [Rva(0x96e1c0)] public void OnBehavioursHitTarget(Entity target) { for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnHitTarget(target); }
    [Rva(0x96e2e0)] public void OnHitTargetLeft(Entity target) { if(_fixDealHitTargetLeft && m_targetsAlreadyHit.ContainsKey(target))m_targetsAlreadyHit.Remove(target);
        if(_actionController._detachBuffsWhenTargetLeave && _actionController.m_attachedBuffsForTargetMap.TryGetValue(target,out var list)){target.RemoveBuffs(list);_actionController.m_attachedBuffsForTargetMap.Remove(target);}
        for(int i=0;i<m_behaviours.Length;i++)m_behaviours[i].OnHitTargetLeft(target); }
    [Rva(0x96ecb0)] public void OnProjectileReached() { if(_fireProjectileReachedEvent && source!=null)source.eventPool.Emit((Entity.Event)0x29,this);if(m_hasReached)return;m_hasReached=true;DealProjectileReached();_TryClearMainEffectWhenReachedIfNot(); }
    [Rva(0x96c0f0)] public void DealProjectileReached() { _actionController._RunActions(Event.ON_REACHED_TARGET,null);_actionController._AttachExtraBuffWhenReached(_actionController.projectile.traceTarget);for(int i=0;i<m_behaviours.Length;++i)m_behaviours[i].OnProjectileReached();if(alwaysHitTraceTargetInTheEnd || alwaysHitTraceTargetWhenReached)_DealHitTraceTarget();if(m_type!=Type.ONLY_GRAPHIC)BattleController.PlayAudioAtPos("ON_PROJECTILE_REACH",audioSignalKey,worldPosition,m_source.Lock()); }
    [Rva(0x970190)] public void SetHasReached() { m_hasReached=true; }
    [Rva(0x970570)] public void SetUnReached() { { m_hasReached = false; } }
    [Rva(0x96b7f0)] public virtual bool CheckTargetAlreadyHitAndUpdate(Entity target) { if (!_canHitSameTargetMultipleTimes) { if (CheckTargetAlreadyHit(target)) return true; UpdateAlreadyHit(target); } return false; }
    [Rva(0x970940)] public void UpdateAlreadyHit(Entity target) { m_targetsAlreadyHit[target] = m_keepAlreadyHitTime < (FP)0 ? (FP)(-1) : BattleController.fixedPlayTime + m_keepAlreadyHitTime; }
    [Rva(0x96b890)] public bool CheckTargetAlreadyHit(Entity target) { if (!m_targetsAlreadyHit.TryGetValue(target,out FP until)) return false; return until < (FP)0 || until > BattleController.fixedPlayTime; }
    [Rva(0x96bc20)] public void ClearTargetsAlreadyHitList() { throw new NoImpl(0x96bc20); }
    [Rva(0x9705d0)] public void StopMe() { if(m_isStopped)return;m_isStopped=true;OnProjectileStop();DestroyMe(); }
    [Rva(0x96f6e0)] public void RecycleSelfImmediately() { throw new NoImpl(0x96f6e0); }
    [Rva(0x970fc0)] public void _DealHitTraceTarget() { if (m_hasHitTraceTarget || !BattleUtil.ValidAndAlive(m_traceTarget)) return; m_hasHitTraceTarget=true; var t=traceTarget; if (CheckTargetAlreadyHitAndUpdate(t)) return; OnHitTarget(t); ++m_currentHitNum; if ((stopAfterMaxHit && m_currentHitNum >= m_maxHitNum) || stopAfterFirstHit) StopMe(); }
    [Rva(0x971080)] public void _DelayToBorn() { gameObject.SetActive(true); OnProjectileBorn(); }
    [Rva(0x970e10)] public void _CreateMainEffect(string effect) { m_mainEffect=string.IsNullOrEmpty(effect)?(Torappu.Battle.Effects.Effect)null:BattleController.instance.CreateEffect(effect,_bodyTransform,source,true,1f); }
    [Rva(0x96ba20)] public void ClearMainEffectIfNot() { if(m_mainEffect.isValid){if(BattleController.hasInstance) BattleController.instance.ThrowEffect(m_mainEffect);m_mainEffect.Lock().FinishMe(false);}m_mainEffect=(Torappu.Battle.Effects.Effect)null;if(_stopGraphicProjectileWhenClearMainEffect && m_graphicProjectile!=null && m_graphicProjectile.isValid)m_graphicProjectile.StopMe(); }
    [Rva(0x971d10)] public void _StopGraphicProjectileIfNot() { throw new NoImpl(0x971d10); }
    [Rva(0x96feb0)] public void ReplaceMainEffect(string effect) { ClearMainEffectIfNot();_CreateMainEffect(effect); }
    [Rva(0x96bca0)] public bool CreateExtraFollowEffect(string effectKey, bool setAsParent, bool clearOnProjectileStop, bool clearOnProjectileHit, bool replaceSameKey) { throw new NoImpl(0x96bca0); }
    [Rva(0x971120)] public ExtraFollowEffectManager _GetExtraFollowEffectManager() { throw new NoImpl(0x971120); }
    [Rva(0x971de0)] public void _TryClearMainEffectWhenReachedIfNot() { if(_clearMainEffectWhenReached)ClearMainEffectIfNot(); }
    [Rva(0x96b790)] public void Awake() { if(m_behaviours==null)m_behaviours=_containsChildrenBehaviours?GetComponentsInChildren<Behaviour>():GetComponents<Behaviour>(); }
    [Rva(0x96fe00)] public void ReplaceActionNodes(Event ev, List<Torappu.Battle.Action.ActionNode> newActionNodes) { throw new NoImpl(0x96fe00); }
    [Rva(0x96c8c0)] public IList<Torappu.Battle.Action.ActionNode> GetActionNodes(Event ev) { throw new NoImpl(0x96c8c0); }
    [Rva(0x9700f0)] public void RunActions(Event ev, Tile tile) { throw new NoImpl(0x9700f0); }
    [Rva(0x971230)] public FP _GetProjectileTimeScale() { throw new NoImpl(0x971230); }
    [Rva(0x96fc90)] public bool RegisterMoveScale(FP moveScale) { throw new NoImpl(0x96fc90); }
    [Rva(0x970860)] public void UnregisterMoveScale(FP moveScale) { throw new NoImpl(0x970860); }
    [Rva(0x971e50)] public void _UpdateEffectTimeScale() { throw new NoImpl(0x971e50); }
    [Rva(0x9719f0)] public void _InitOuterAdjustableSettings() { movementAdjustable=m_movement!=null && m_movement.movementAdjustable && (_movementAdjustableStatus==OuterAdjustable.YES || (_movementAdjustableStatus==OuterAdjustable.AUTOMATIC && !string.IsNullOrEmpty(_mainEffect)));eliminatable=_eliminatableStatus==OuterAdjustable.YES || (_eliminatableStatus==OuterAdjustable.AUTOMATIC && movementAdjustable); }
    [Rva(0x970d00)] public bool _CalculateEliminatable() { throw new NoImpl(0x970d00); }
    [Rva(0x970d80)] public bool _CalculateMovementAdjustable() { throw new NoImpl(0x970d80); }
    [Rva(0x971350)] public Behaviour[] _InitBahavioursIfNot() { if(m_behaviours==null)m_behaviours=_containsChildrenBehaviours?GetComponentsInChildren<Behaviour>():GetComponents<Behaviour>();return m_behaviours; }
    [Rva(0x972000)] public Projectile() {
        _keepAlreadyHitTime = -1f;
        _actionController = new ActionController();
        m_eventCallbacks = new Action<Projectile>[7];
        m_lifeTime = (FP)0;
        m_maxHitNum = 1;
        m_keepAlreadyHitTime = (FP)(-1);
        m_ExtraLogIds = new List<int>();
        m_ability = (Ability)null;
        m_targetsAlreadyHit = new Dictionary<ObjectPtr<Entity>, FP>();
    }

    public enum Event
    {
        ON_HIT_OBJECT = 0,
        ON_REACHED_TARGET = 1,
        ON_HIT_TILE = 2,
        ON_PROJECTILE_STOP = 3,
        ON_PROJECTILE_ELIMINATE = 4,
        ON_PROJECTILE_BORN = 5,
        ON_PROJECTILE_TRIGGER = 6,
        E_NUM = 7,
    }

    public enum Type
    {
        NORMAL = 0,
        ONLY_LOGIC = 1,
        ONLY_GRAPHIC = 2,
    }

    public enum ProjectileType
    {
        DEFAULT = 0,
        ALCHEMY_UNIT = 1,
    }

    public enum OuterAdjustable
    {
        AUTOMATIC = 0,
        YES = 1,
        NO = 2,
    }

    public abstract partial class FriendComponent : MonoBehaviour
    {
        [Rva(0x96afc0)] public void StopProjectile(Projectile projectileCachedByFriendComp) { { projectileCachedByFriendComp.StopMe(); } }
        [Rva(0x96b040)] public FriendComponent() {  }
    }

    public abstract partial class Behaviour : FriendComponent
    {
        public Projectile projectile { get; set; }
        public Entity traceTarget
        {
            [Rva(0x96a3f0)] get { return projectile != null ? projectile.m_traceTarget.Lock() : null; }
        }
        public Entity source
        {
            [Rva(0x96a2b0)] get { return projectile!=null ? projectile.m_source.Lock() : null; }
        }
        public int currentHitNum
        {
            [Rva(0x969e90)] get { return projectile!=null ? projectile.m_currentHitNum : 0; }
        }
        public bool isStopped
        {
            [Rva(0x96a110)] get { return projectile==null || projectile.m_isStopped; }
        }
        public bool hasReached
        {
            [Rva(0x969fd0)] get { return projectile!=null && projectile.m_hasReached; }
        }
        public bool behavioursInited
        {
            [Rva(0x969de0)] get { return projectile.m_behavioursInited; }
        }
        public uint behaviourUniqueId { get; set; }
        [Rva(0x969570)] public virtual void Init(ILocatable start, ILocatable target, Projectile projectile) { behaviourUniqueId = BattleController.GenNextUniqueId(); this.projectile = projectile; }
        [Rva(0x969960)] public virtual void OnTick(FP deltaTime) { }
        [Rva(0x9697e0)] public virtual void OnProjectileBorn() { }
        [Rva(0x9698a0)] public virtual void OnProjectileStop() { }
        [Rva(0x969900)] public virtual void OnProjectileTrigger() { }
        [Rva(0x969840)] public virtual void OnProjectileReached() { }
        [Rva(0x969780)] public virtual void OnHitTarget(Entity target) { }
        [Rva(0x969720)] public virtual void OnHitTargetLeft(Entity target) {  }
        [Rva(0x9696c0)] public virtual void OnAttackTimeChanged(FP newValue) { }
        [Rva(0x969c80)] public virtual void TryRegisterExtraActionNode() { }
        [Rva(0x9694e0)] public virtual FP GetTimeScale() { return FP.One; }
        [Rva(0x969a70)] public void Stop() { projectile.StopMe(); }
        [Rva(0x9699c0)] public void Reached() { if(projectile._fireProjectileReachedEvent && projectile.source!=null)projectile.source.eventPool.Emit((Entity.Event)0x29,projectile);if(projectile.m_hasReached)return;projectile.m_hasReached=true;projectile.DealProjectileReached();projectile._TryClearMainEffectWhenReachedIfNot(); }
        [Rva(0x969b20)] public void TouchReached() { projectile.DealProjectileReached(); }
        [Rva(0x969bd0)] public void TryClearMainEffectWhenReachedIfNot() { projectile._TryClearMainEffectWhenReachedIfNot(); }
        [Rva(0x9692e0)] public void GetNewEffectIfHooked(ref string effectKey) { if(projectile!=null && projectile.m_effectReplacePairs!=null && projectile.m_effectReplacePairs.Length>0 && BattleUtil.TryHookEffect(projectile.effectReplacePairs,effectKey,out var hooked))effectKey=hooked; }
        [Rva(0x969140)] public void AssignBodyTransformLocalPos(Vector3 localPos) { if(BattleController.isDeterministic)localPos=DeterministicUtil.TruncateLocalPos(localPos);projectile._bodyTransform.localPosition=localPos; }
        [Rva(0x969ce0)] public Behaviour() { }
    }

    public partial class ActionController
    {
        public bool _detachBuffsWhenTargetLeave;
        public bool _detachAllBuffsWhenStopped;
        public bool _onlyAddBuffsToTraceTarget;
        public bool _onlyAddBuffsToTargetOnce;
        public bool _dontAddBuffs;
        public bool _excludeAttachments;
        public bool _useSelfBlackboard;
        public BuffData[] _extraBuffsInTheEnd;
        public bool _useExtraBuffsWhenStopHit;
        public bool _addExtraBuffsWhenReached;
        public bool _detachAllExtraBuffsWhenStopped;
        public int m_addBuffsToTargetCnt;
        public List<Torappu.Battle.Action.ActionNode>[] m_actionsToAttach;
        public List<BuffData> m_buffsToAttach;
        public IList<IAbilityAttachment> m_attachmentsToAttach;
        public Dictionary<ObjectPtr<Entity>, List<uint>> m_attachedBuffsForTargetMap;
        public Dictionary<ObjectPtr<Entity>, List<uint>> m_attachedExtraBuffsForTargetMap;

        public Blackboard blackboard { get; set; }
        public Projectile projectile { get; set; }
        public BuffData[] extraBuffsInTheEnd
        {
            [Rva(0x523c50)] get { return _extraBuffsInTheEnd; }
        }
        public bool hasExtraBuffsInTheEnd
        {
            [Rva(0x964120)] get { throw new NoImpl(0x964120); }
        }
        public List<Torappu.Battle.Action.ActionNode>[] actionsToAttach
        {
            [Rva(0x5222c0)] get { return m_actionsToAttach; }
        }
        [Rva(0x962200)] public void Init(Ability ability, Projectile projectile) { blackboard=_useSelfBlackboard ? Blackboard.Of(ability.blackboard) : ability.blackboard;this.projectile=projectile;
            RegisterBuffs(ability.GetActiveBuffs(),false);m_attachmentsToAttach=ability.GetAbilityAttachments();
            for(int i=0;i<7;i++){m_actionsToAttach[i]?.Clear();RegisterActions((Event)i,ability.GetProjectileActions((Event)i,projectile),true);}
            m_attachedBuffsForTargetMap.Clear();m_attachedExtraBuffsForTargetMap.Clear();m_addBuffsToTargetCnt=0; }
        [Rva(0x962050)] public void InitFromProjectile(Projectile sourceProjectile, Projectile projectile) { throw new NoImpl(0x962050); }
        [Rva(0x962a60)] public void RegisterActions(Event ev, IList<Torappu.Battle.Action.ActionNode> actions, bool additive) { if (projectile.m_type==Type.ONLY_GRAPHIC || actions==null || actions.Count==0) return; int i=(int)ev; if(m_actionsToAttach[i]==null) m_actionsToAttach[i]=new List<Torappu.Battle.Action.ActionNode>(); else if(!additive) m_actionsToAttach[i].Clear(); m_actionsToAttach[i].AddRange(actions); }
        [Rva(0x962c60)] public void RegisterBuffs(IList<BuffData> buffDataList, bool additive) { if(m_buffsToAttach==null) m_buffsToAttach=new List<BuffData>(); else if(!additive) m_buffsToAttach.Clear(); if(buffDataList!=null && buffDataList.Count>0) m_buffsToAttach.AddRange(buffDataList); }
        [Rva(0x962d70)] public void RegisterExtraBlackboard(Blackboard extraBlackboard, bool additive) { throw new NoImpl(0x962d70); }
        [Rva(0x9624b0)] public void OnHitTarget(Entity target) { if(projectile.m_type==Type.ONLY_GRAPHIC)return; if(!_dontAddBuffs && (!_onlyAddBuffsToTraceTarget || projectile.traceTarget==target) && (!_onlyAddBuffsToTargetOnce || m_addBuffsToTargetCnt==0)){++m_addBuffsToTargetCnt; _AttachBuffs(m_buffsToAttach,target); if(!_excludeAttachments) AbilityAttachment.Apply(m_attachmentsToAttach,target,projectile.source,projectile.ability,blackboard);} _AttachExtraBuffWhenStopHit(target); _RunActions(Event.ON_HIT_OBJECT,target); }
        [Rva(0x9623c0)] public void OnHitTargetLeft(Entity target) { throw new NoImpl(0x9623c0); }
        [Rva(0x9626a0)] public void OnProjectileStop() { if(_detachAllBuffsWhenStopped) foreach(var entry in m_attachedBuffsForTargetMap){var t=entry.Key.Lock();if(t!=null)t.RemoveBuffs(entry.Value);} if(_detachAllExtraBuffsWhenStopped) foreach(var entry in m_attachedExtraBuffsForTargetMap){var t=entry.Key.Lock();if(t!=null)t.RemoveBuffs(entry.Value);} if(!projectile.m_isEliminated){_AttachExtraBuffWhenStop();_RunActions(Event.ON_PROJECTILE_STOP,null);}else _RunActions(Event.ON_PROJECTILE_ELIMINATE,null); }
        [Rva(0x962a50)] public void OnProjectileTrigger() { throw new NoImpl(0x962a50); }
        [Rva(0x962640)] public void OnProjectileBorn() { throw new NoImpl(0x962640); }
        [Rva(0x962650)] public void OnProjectileReached() { throw new NoImpl(0x962650); }
        [Rva(0x962020)] public IList<Torappu.Battle.Action.ActionNode> GetActionNodes(Event ev) { throw new NoImpl(0x962020); }
        [Rva(0x962e50)] public void ReplaceActionNodes(Event ev, List<Torappu.Battle.Action.ActionNode> newActionNodes) { throw new NoImpl(0x962e50); }
        [Rva(0x963d70)] public void _RunActions(Event ev, Entity rewriteTarget) { var guard=BattleController.instance.context.BeginChangeGard();try {guard.projectile=projectile;guard.source=projectile.source;guard.target=rewriteTarget==null?projectile.traceTarget:rewriteTarget;guard.mainTarget=projectile.traceTarget;guard.ability=projectile.ability;Torappu.Battle.Action.ActionUtil.RunActions(m_actionsToAttach[(int)ev],(Torappu.Battle.Action.ActionNode.SourceType)4,blackboard);}finally{guard.Dispose();}projectile.m_eventCallbacks[(int)ev]?.Invoke(projectile); }
        [Rva(0x962e70)] public void RunActionsOnTile(Event ev, Tile tile) { throw new NoImpl(0x962e70); }
        [Rva(0x9630e0)] public void _AttachBuffs(IList<BuffData> buffs, Entity target) {
        if ((projectile == null || projectile.m_isStopped) && _detachAllBuffsWhenStopped)
            return;
        ObjectPtr<Entity> ptr = ObjectPtr.Wrap(target);
        if (!m_attachedBuffsForTargetMap.TryGetValue(ptr, out var attached))
        {
            attached = new List<uint>();
            m_attachedBuffsForTargetMap.Add(ptr, attached);
        }
        if (buffs == null || buffs.Count == 0)
            return;
        for (int i = 0; i < buffs.Count; ++i)
        {
            if (!BuffDBUtil.TryGetBuff(buffs[i], out var config))
                throw new GameDataException(string.Concat("[Entity] Buff key ", buffs[i].buffKey,
                    " is invalid or template key ", buffs[i].templateKey, " is invalid!"));
            if (projectile.damageMissFlag && config.data.isDamageMissable)
                continue;
            var buff = target.AddBuff(config, projectile.source, projectile.ability, blackboard, null, projectile, null);
            if (buff != null)
                attached.Add(buff.instanceUid);
        }
    }
        [Rva(0x9638e0)] public void _AttachExtraBuffWhenStopHit(Entity target) { if(target==null || _extraBuffsInTheEnd==null || _extraBuffsInTheEnd.Length==0 || !_useExtraBuffsWhenStopHit || !projectile.isStopped)return; for(int i=0;i<_extraBuffsInTheEnd.Length;i++) AttachExtraBuffsToTargetMap(target,target.AddBuff(_extraBuffsInTheEnd[i],projectile.m_source.Lock(),projectile.m_ability.Lock(),blackboard,null,null,null)); }
        [Rva(0x963b60)] public void _AttachExtraBuffWhenStop() { var target=projectile.traceTarget; if (_addExtraBuffsWhenReached || _useExtraBuffsWhenStopHit || target==null || !target.alive || projectile.type==Type.ONLY_GRAPHIC || _extraBuffsInTheEnd==null || _extraBuffsInTheEnd.Length==0) return; for(int i=0;i<_extraBuffsInTheEnd.Length;i++) AttachExtraBuffsToTargetMap(target,target.AddBuff(_extraBuffsInTheEnd[i],projectile.source,projectile.ability,blackboard,null,null,null)); }
        [Rva(0x963660)] public void _AttachExtraBuffWhenReached(Entity target) { if(target==null || _extraBuffsInTheEnd==null || _extraBuffsInTheEnd.Length==0 || !_addExtraBuffsWhenReached || !projectile.hasReached)return; for(int i=0;i<_extraBuffsInTheEnd.Length;i++) AttachExtraBuffsToTargetMap(target,target.AddBuff(_extraBuffsInTheEnd[i],projectile.m_source.Lock(),projectile.m_ability.Lock(),blackboard,null,null,null)); }
        [Rva(0x961ec0)] public void AttachExtraBuffsToTargetMap(Entity target, Buff buff) { ObjectPtr<Entity> k=target;if(!m_attachedExtraBuffsForTargetMap.TryGetValue(k,out var ids)){ids=new List<uint>();m_attachedExtraBuffsForTargetMap.Add(k,ids);}if(buff!=null)ids.Add(buff.instanceUid); }
        [Rva(0x964010)] public ActionController() {
            _extraBuffsInTheEnd = new BuffData[0];
            m_actionsToAttach = new List<Torappu.Battle.Action.ActionNode>[7];
            m_attachedBuffsForTargetMap = new Dictionary<ObjectPtr<Entity>, List<uint>>();
            m_attachedExtraBuffsForTargetMap = new Dictionary<ObjectPtr<Entity>, List<uint>>();
        }
    }

    public partial class ExtraFollowEffectManager
    {
        public List<ExtraFollowEffect> m_effects;

        [Rva(0x96a9c0)] public bool Create(string effectKey, Transform bodyTransform, Entity source, bool setAsParent, bool clearOnProjectileStop, bool clearOnProjectileHit, bool replaceSameKey) { throw new NoImpl(0x96a9c0); }
        [Rva(0x96a6a0)] public void ClearAll() { throw new NoImpl(0x96a6a0); }
        [Rva(0x96a7d0)] public void ClearByKey(string effectKey) { throw new NoImpl(0x96a7d0); }
        [Rva(0x96a920)] public void ClearOnProjectileStop() { throw new NoImpl(0x96a920); }
        [Rva(0x96a880)] public void ClearOnProjectileHit() { throw new NoImpl(0x96a880); }
        [Rva(0x96ae90)] public List<ExtraFollowEffect> _GetEffects() { throw new NoImpl(0x96ae90); }
        [Rva(0x96ada0)] public void FinishAt(int index) { throw new NoImpl(0x96ada0); }
        [Rva(0x52acc0)] public ExtraFollowEffectManager() { }

        public partial struct ExtraFollowEffect
        {
            public string key;
            public ObjectPtr<Torappu.Battle.Effects.Effect> effect;
            public bool clearOnProjectileStop;
            public bool clearOnProjectileHit;

            [Rva(0x96af20)] public ExtraFollowEffect(string key, Torappu.Battle.Effects.Effect effect, bool clearOnProjectileStop, bool clearOnProjectileHit) : this() { throw new NoImpl(0x96af20); }
        }
    }
}
