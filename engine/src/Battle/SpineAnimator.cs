using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class SpineAnimator : UnitAnimator, IEffectSource, IProjectileSource, IOnPrefabUpdated
{
    public AnimationData[] _animations;
    public SpineSkinData[] _spineSkins;
    public CustomMixAnimSetting[] _mixSettings;
    public float _spineScale;
    public bool _enableShowDamageFlash;
    public bool _cacheBoundsCenter;
    public bool _resetSkinToInitial;
    public bool m_initDataFlag;
    public Dictionary<string, AnimationData> m_animationDict;
    public Dictionary<string, SpineSkinData> m_spineSkinDataDict;
    public Dictionary<Spine.Unity.SkeletonAnimation, Dictionary<string, Spine.Skin>> m_spineSkinCache;
    public DG.Tweening.Tween m_lastTween;
    public BakeMuzzleController bakeMuzzleController;
    public bool m_useSkinSpineIfBakeMuzzleInvalid;
    public float m_originFaceSwitcherX;
    public FP m_skipTickTime;
    public float m_resetAlphaCache;
    public CharacterSkinHooker m_skinHooker;
    public CharacterAudioHooker m_audioHooker;
    public SpineSkinAudioHooker m_spineSkinHooker;
    public Spine.Unity.BoneFollower[] m_boneFollowers;
    public ConstMuzzle[] m_constMuzzles;
    public CurrentAniState m_currentAniState;
    public SpineEffectEmitter m_spineEffectEmitter;
    public const string RUNTIME_SKIN_NAME = "RuntimeSkin";

    public override Color color
    {
        [Rva(0x63b270)] get { return Spine.Unity.SkeletonExtensions.GetColor(skeleton.skeleton); }
        [Rva(0x63b320)] set { if(!lockColor) Spine.Unity.SkeletonExtensions.SetColor(skeleton.skeleton,value); }
    }
    public bool lockColor { get; set; }
    public bool useBakeMuzzle
    {
        [Rva(0x64ab50)] get { return bakeMuzzleController.isValid; }
    }
    public override CharacterSkinHooker skinHooker
    {
        [Rva(0x64aa30)] get { return m_skinHooker; }
    }
    public CharacterAudioHooker audioHooker
    {
        [Rva(0x64a910)] get { return m_audioHooker; }
    }
    public SpineSkinAudioHooker spineSkinHooker
    {
        [Rva(0x64aaf0)] get { return m_spineSkinHooker; }
    }
    public AnimationData[] animations
    {
        [Rva(0x64a8b0)] get { return _animations; }
        [Rva(0x64ac20)] set { _animations = value; }
    }
    public CustomMixAnimSetting[] mixSettings
    {
        [Rva(0x64a9d0)] get { return _mixSettings; }
    }
    public abstract Spine.Unity.SkeletonAnimation skeleton { get; }
    public abstract string bakedDataKey { get; }
    public abstract FaceSwitcher faceSwitcher { get; }
    public virtual bool useNewSpineFormat
    {
        [Rva(0x64abc0)] get { return false; }
    }
    public float spineScale
    {
        [Rva(0x64aa90)] get { return _spineScale; }
    }
    [Rva(0x647140)] public void SetUseSkinSpineIfBakeMuzzleInvalid(bool useSpine) { throw new NoImpl(0x647140); }
    [Rva(0x644750)] public override void Init(Unit host) { _InitSpine(host); }
    protected void _InitSpine(Unit host) { base.Init(host); InitAnimationDataIfNot(); for(int i=0,n=m_boneFollowers?.Length??0;i<n;i++)m_boneFollowers[i].EnableManualUpdate=BattleController.isDeterministic; for(int i=0,n=m_constMuzzles?.Length??0;i<n;i++)m_constMuzzles[i].Init(host); if(m_spineEffectEmitter!=null)m_spineEffectEmitter.Init(host);ForEachSkeleton(new Action<Spine.Unity.SkeletonAnimation>(_Init_b__58_0)); }
    public abstract string GetFaceKey(IFaceConfiguration faceConfig);
    public abstract IFaceConfiguration GetFaceConfiguration(string faceKey);
    public abstract IFaceConfiguration GetActiveFace();
    [Rva(0x6435c0)] public string GetActiveFaceKey() { return GetFaceKey(GetActiveFace()); }
    [Rva(0x644e90)] public void OnMeshUpdated(Spine.Unity.SkeletonRenderer render) { throw new NoImpl(0x644e90); }
    [Rva(0x647310)] public override void Stop() { skeleton.state.ClearTracks();skeleton.AnimationName="";m_currentAniState.animKey="";bakeMuzzleController.OnAnimatorStop();base.Stop(); }
    [Rva(0x642b60)] public override void DoResetColor(UnitAnimator oldAnimator) { lockColor=false; base.DoResetColor(oldAnimator); }
    [Rva(0x645010)] public override void OnReset(UnitAnimator old) { base.OnReset(old); ForEachFaceConfiguration(__c.__9__66_0 ??= new Action<IFaceConfiguration>(__c.__9._OnReset_b__66_0)); ReplaceShader(); UpdateBaseline(); CameraController.instance.FaceToCameraOnlyX(graphicTransform); bakeMuzzleController.OnReset(); if(_resetSkinToInitial && skeleton!=null) skeleton.skeleton.SetSkin(skeleton.initialSkinName); }
    [Rva(0x643b90)] public override CurrentAniState GetCurrentAniState() { return m_currentAniState; }
    [Rva(0x647000)] public bool SetSpineSkin(string skinKey) { throw new NoImpl(0x647000); }
    [Rva(0x6487d0)] public override void UpdateTimeScale(float speed) { base.UpdateTimeScale(speed);if(!m_initDataFlag || string.IsNullOrEmpty(m_currentAniState.animKey))return;m_currentAniState.playSpeed=speed;var data=GetAnimationData(m_currentAniState.animKey,true);float b=speed*data.speed;if(!MathUtil.Equals(skeleton.timeScale,b))skeleton.timeScale=b;bakeMuzzleController.OnUpdateTimeScale(b); }
    [Rva(0x645d60)] public override float PlayAnimationInternal(string animKey, bool forceFromStart, float speed)
    {
        if (hooker != null && !hooker.ValidateAnimSwitchable(skeleton.AnimationName, animKey))
            return 0f;
        return PlayAnimation(GetAnimationData(animKey, false), forceFromStart, speed);
    }
    [Rva(0x642a60)] public override bool ContainsAnimationInternal(string animKey, bool allowEmpty) { var d=GetAnimationData(animKey,true); if(allowEmpty) return d!=null; return d!=null && d.valid && !string.IsNullOrEmpty(d.animName); }
    [Rva(0x643920)] public override bool GetAnimationTimeInternal(string animKey, out float time) { var d=GetAnimationData(animKey,true);if(d==null){time=0f;return false;}time=d.time/d.speed;return true; }
    [Rva(0x643a00)] public override bool GetAnimationTimeInternal(string animKey, out float time, out float speed) { var d=GetAnimationData(animKey,true);if(d==null){time=0f;speed=1f;return false;}time=d.time/d.speed;speed=d.speed;return true; }
    [Rva(0x645370)] public override void OnTakeDamage(ref Modifier modifier) { var d=new __c__DisplayClass74_0{__4__this=this};if(!_enableShowDamageFlash || !BattleController.instance.gameMode.CheckRenderInvisible(host,BattleRenderInvisibleMask.SPINE) || modifier.source==null || modifier.source==modifier.target)return;d.baseColor=color;__c.__9__74_0??=new DG.Tweening.Core.DOGetter<float>(__c.__9._OnTakeDamage_b__74_0);var t=DG.Tweening.DOTween.To(__c.__9__74_0,new DG.Tweening.Core.DOSetter<float>(d._OnTakeDamage_b__1),1f,0.3f);DG.Tweening.TweenSettingsExtensions.SetUpdate(t,true);DG.Tweening.TweenSettingsExtensions.OnComplete(t,new DG.Tweening.TweenCallback(d._OnTakeDamage_b__2));DG.Tweening.TweenSettingsExtensions.SetTarget(t,host);m_lastTween=DG.Tweening.TweenExtensions.Play(t); }
    [Rva(0x644cf0)] public override void OnFinish() { if(m_lastTween!=null){DG.Tweening.TweenExtensions.Kill(m_lastTween,false);m_lastTween=null;} ForEachSkeleton(__c.__9__75_0 ??= new Action<Spine.Unity.SkeletonAnimation>(__c.__9._OnFinish_b__75_0)); base.OnFinish(); }
    [Rva(0x645810)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); var spine=skeleton; if(spine!=null && BattleController.isDeterministic) bakeMuzzleController.OnTick(deltaTime); if(spine!=null && spine.EnableManualUpdate && _TryGetSpineTickDelta(deltaTime,out var spineDelta) && !SpineAnimatorBatchUpdater.TryDeferPose(this,spineDelta)){ApplySpinePose(spineDelta);ApplyBoneFollowers();} }
    [Rva(0x644c40)] public override void NoLogicTick(float delta) { throw new NoImpl(0x644c40); }
    [Rva(0x64a1b0)] public bool _TryGetSpineTickDelta(FP deltaTime, out FP spineDelta)
    {
        if (!Torappu.Config.RemoteConfig.instance.spineTickInAdditionalFrame && BattleController.instance.isAdditionalFrame)
        {
            m_skipTickTime += deltaTime;
            spineDelta = (FP)0;
            return false;
        }
        spineDelta = deltaTime + m_skipTickTime;
        m_skipTickTime = (FP)0;
        return true;
    }
    [Rva(0x6427c0)] public void ApplySpinePose(FP deltaTime) { throw new NoImpl(0x6427c0); }
    [Rva(0x646d70)] public void SetEventQueueDrainDisabled(bool disabled) { throw new NoImpl(0x646d70); }
    [Rva(0x642df0)] public void DrainSpineEventQueue() { throw new NoImpl(0x642df0); }
    [Rva(0x643020)] public void EnsureAnimationTimelinesLoaded() { throw new NoImpl(0x643020); }
    [Rva(0x6425f0)] public void ApplyBoneFollowers() { throw new NoImpl(0x6425f0); }
    [Rva(0x648950)] public void Update() { if(!BattleController.hasInstance || BattleController.instance.gameMode==null || host==null)return;bool v=BattleController.instance.gameMode.CheckRenderInvisible(host,(BattleRenderInvisibleMask)1);bool enabledNow=skeleton.Torappu_GetEnable();if(v && !enabledNow)skeleton.Torappu_OnBecameVisible();else if(!v && enabledNow)skeleton.Torappu_OnBecameInvisible();if(!BattleController.isDeterministic)bakeMuzzleController.OnUpdate((FP)Time.deltaTime); }
    [Rva(0x649e90)] public void _SetupInitSpineSkin() { if(!(host is Enemy enemy) || enemy==null || enemy.data==null)return;var sk=skeleton.Skeleton;var skins=enemy.data.m_runtimeData.skinData;if((skins?.Count??0)==0 || sk.skin==null || string.Equals(sk.skin.name,"RuntimeSkin"))return;var combined=new Spine.Skin("RuntimeSkin");combined.AddSkin(sk.data.FindSkin(skeleton.initialSkinName));for(int i=0;i<skins.Count;i++){var piece=sk.data.FindSkin(skins[i]);if(piece!=null)combined.AddSkin(piece);}sk.SetSkin(combined);sk.SetSlotsToSetupPose(); }
    [Rva(0x645b30)] public override void OnUnitPostInit() { base.OnUnitPostInit(); _SetupInitSpineSkin(); if(BattleController.isDeterministic && host!=null && host.isDummy) EnableSkeletonManualUpdate(false); bakeMuzzleController.TryInitialize(m_useSkinSpineIfBakeMuzzleInvalid ? null : this); }
    [Rva(0x642f00)] public void EnableSkeletonManualUpdate(bool enable)
    {
        var capture = new __c__DisplayClass88_0 { enable = enable };
        ForEachSkeleton(new Action<Spine.Unity.SkeletonAnimation>(capture._EnableSkeletonManualUpdate_b__0));
    }
    [Rva(0x647e00)] public override bool TryHookEffect(string originEffectKey, out string newEffectKey) { if(m_skinHooker!=null && m_skinHooker.TryHookEffect(originEffectKey,out newEffectKey))return true;newEffectKey=null;return false; }
    [Rva(0x647bc0)] public override bool TryHookAudio(string signal, string subSignal, out string newSignal, out string newSubsignal) { if(m_audioHooker!=null && m_audioHooker.TryHookAudio(signal,subSignal,out newSignal,out newSubsignal))return true; if(m_spineSkinHooker!=null && skeleton.skeleton.skin!=null && m_spineSkinHooker.TryHookAudio(signal,subSignal,skeleton.skeleton.skin.name,out newSignal,out newSubsignal))return true; return base.TryHookAudio(signal,subSignal,out newSignal,out newSubsignal); }
    [Rva(0x647f20)] public override bool TryHookProjectile(string originProjectileKey, out string graphicProjectileKey, out string logicProjectile, out Entity.MountPointType muzzlePoint) { if(m_skinHooker!=null && m_skinHooker.TryHookProjectile(originProjectileKey,out graphicProjectileKey,out logicProjectile,out muzzlePoint))return true;return base.TryHookProjectile(originProjectileKey,out graphicProjectileKey,out logicProjectile,out muzzlePoint); }
    [Rva(0x6433b0)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x6433b0); }
    [Rva(0x6432c0)] public void GatherEffectsBlackList(List<string> blackList, List<string> blackListIncludeSkin) { throw new NoImpl(0x6432c0); }
    [Rva(0x6434e0)] public void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x6434e0); }
    [Rva(0x6428d0)] public override void Awake() { base.Awake();m_skinHooker=GetComponent<CharacterSkinHooker>();m_audioHooker=GetComponent<CharacterAudioHooker>();m_spineSkinHooker=GetComponent<SpineSkinAudioHooker>();m_boneFollowers=GetComponentsInChildren<Spine.Unity.BoneFollower>(true);m_constMuzzles=GetComponentsInChildren<ConstMuzzle>(true);m_spineEffectEmitter=GetComponent<SpineEffectEmitter>(); }
    [Rva(0x644fb0)] public void OnPrefabUpdated() { }
    [Rva(0x645f30)] public float PlayAnimation(AnimationData data, bool forceFromStart, float speed) { if(data==null || !data.valid || string.IsNullOrEmpty(data.animName))return 0f;m_currentAniState.playSpeed=speed;m_currentAniState.animKey=data.animKey;float scale=speed*data.speed;if(!MathUtil.Equals(skeleton.timeScale,scale))skeleton.timeScale=scale;bakeMuzzleController.OnUpdateTimeScale(scale);skeleton.loop=data.loop;if(skeleton.Torappu_GetEnable() && _cacheBoundsCenter)skeleton.cacheFixedBoundsCenterOnce=data.loop;string target=GetAnimName(data);if(!TryApplyCustomMixAnimSettings(skeleton.AnimationName,target,data.loop)){skeleton.AnimationName=target;bakeMuzzleController.loop=data.loop;bakeMuzzleController.animationName=target;if(forceFromStart && !data.loop){skeleton.state.SetAnimation(0,target,data.loop);bakeMuzzleController.OnSetAnimation(target,data.loop);}}return data.time/scale; }
    [Rva(0x647830)] public bool TryApplyCustomMixAnimSettings(string sourceAnimName, string targetAnimName, bool loop) { int n=_mixSettings?.Length??0;for(int i=0;i<n;i++){var setting=_mixSettings[i];if((setting.acceptAllSource || string.Equals(setting.sourceAnimName,sourceAnimName)) && string.Equals(setting.targetAnimName,targetAnimName)){skeleton.state.SetAnimation(0,setting.mixAnimName,false);bakeMuzzleController.OnSetAnimation(setting.mixAnimName,false);skeleton.state.AddAnimation(0,targetAnimName,loop,0f);bakeMuzzleController.OnAddAnimation(targetAnimName,loop,0f);skeleton._animationName=targetAnimName;return true;}if((setting.acceptAllSource || string.Equals(setting.illegalSourceAnimName,sourceAnimName)) && string.Equals(setting.illegalTargetAnimName,targetAnimName))return true;}return false; }
    [Rva(0x646e90)] public virtual void SetSpineSkinInternal(SpineSkinData data) { throw new NoImpl(0x646e90); }
    [Rva(0x643840)] public virtual AnimationData GetAnimationData(string animKey, bool ignoreInvalid) { if(!m_animationDict.TryGetValue(animKey,out var d))return null; if(!ignoreInvalid && !d.valid) return null;return d; }
    [Rva(0x6440e0)] public SpineSkinData GetSpineSkinData(string skinKey) { throw new NoImpl(0x6440e0); }
    [Rva(0x643c20)] public Spine.Skin GetOrCreateSpineSkin(SpineSkinData data, Spine.Unity.SkeletonAnimation skel) { throw new NoImpl(0x643c20); }
    [Rva(0x644210)] public virtual void InitAnimationDataIfNot() { if(m_initDataFlag)return; m_initDataFlag=true; m_originFaceSwitcherX=faceSwitcher!=null ? faceSwitcher.transform.localPosition.x : 0f; foreach(var a in _animations) m_animationDict.Add(a.animKey,a); UpdateAnimationData(true); foreach(var s in _spineSkins) m_spineSkinDataDict.Add(s.skinKey,s); UpdateSpineSkinData(); }
    [Rva(0x6481b0)] public virtual void UpdateAnimationData(bool checkMissing) { foreach(var kv in m_animationDict){var data=kv.Value;var a=skeleton.state.data.skeletonData.FindAnimation(GetAnimName(data));if(a==null){if(data.ignoreMissing || !checkMissing)data.valid=false;else DLog.LogError(string.Concat("No animation for ",kv.Key));}else{data.time=a.duration;data.valid=true;}} }
    [Rva(0x648560)] public virtual void UpdateSpineSkinData() { foreach(var kv in m_spineSkinDataDict){var data=kv.Value;foreach(var skin in data.skinPaths)if(skeleton.state.data.skeletonData.FindSkin(skin)==null)DLog.LogError(string.Format("No skin for {0} -> {1}",data.skinKey,skin));} }
    [Rva(0x646b60)] public void ResetSkeletonToDefaultPose(Spine.Unity.SkeletonAnimation skeleton) { skeleton.AnimationName=null; skeleton.state.ClearTracks(); bakeMuzzleController.OnAnimatorStop(); skeleton.skeleton.SetToSetupPose(); var data=GetAnimationData("Default",false); skeleton.state.SetAnimation(0,data==null?null:GetAnimName(data),false); bakeMuzzleController.OnSetAnimation(data==null?null:GetAnimName(data),false); OnEvent(Behaviour.Event.ON_SPINE_ANIMATOR_RESET_SKELETON,new ValueBundle{objVal=skeleton}); MakeDisappearNextFrame(skeleton); }
    [Rva(0x649ab0)] public void _RegisterSkeletonEvents(Spine.Unity.SkeletonAnimation skeleton)
    {
        skeleton.state.Event -= _OnEvent;
        skeleton.state.Event += _OnEvent;
    }
    [Rva(0x644a10)] public void MakeDisappearNextFrame(Spine.Unity.SkeletonAnimation skeleton) { if(host is Enemy)return;m_resetAlphaCache=skeleton.skeleton.a;if(!gameObject.activeInHierarchy){_ResetSetAlphaInFirstFrame(skeleton);return;}var ch=host as Character;if(ch==null || ch.data?.shared==null || (int)ch.data.shared.lastFinishReason!=11)skeleton.skeleton.a=0f;StartCoroutine(_ResetSetAlphaInFirstFrame(skeleton)); }
    [Rva(0x6444c0)] public virtual void InitShaders() { throw new NoImpl(0x6444c0); }
    [Rva(0x63e490)] public virtual void ReplaceShader() { }
    [Rva(0x646450)] [Visual] public void ReplaceSkeletonAtlasShaders(IFaceConfiguration face) { }
    [Rva(0x6468f0)] [Visual] public void ResetSkeletonAtlasShaders(Spine.Unity.SkeletonAnimation spine) { }
    [Rva(0x648480)] public virtual void UpdateBaseline() { if(host!=null) SpineAnimatorRenderHelper.ApplyBaselineEffect(this,host.height,null,-1); }
    [Rva(0x643ae0)] public virtual MountPoint GetBakeMountPoint(Entity.MountPointType mountType)
    {
        if (!bakeMuzzleController.isValid) return null;
        return bakeMuzzleController.GetMountPoint(mountType);
    }
    [Rva(0x644570)] public virtual void InitSkeletonAnimation(Spine.Unity.SkeletonAnimation skeleton) { if(skeleton == null)return;_SetSkeletonManualUpdate(skeleton,BattleController.isDeterministic);_RegisterSkeletonEvents(skeleton); }
    [Rva(0x649cc0)] public static void _SetSkeletonManualUpdate(Spine.Unity.SkeletonAnimation skeleton, bool enable) { if(skeleton==null)return;skeleton.EnableManualUpdate=enable;if(!enable){if(skeleton==null)return;skeleton.skipUnityLateUpdateForBatchedMesh=false;SpineAnimatorBatchUpdater.s_registeredMeshes.Remove(skeleton);return;}if(!SpineAnimatorBatchUpdater.s_enabled || skeleton==null)return;skeleton.skipUnityLateUpdateForBatchedMesh=true;SpineAnimatorBatchUpdater.s_registeredMeshes.Add(skeleton); }
    [Rva(0x647440)] public void SyncAnimationState(IFaceConfiguration toFace, IFaceConfiguration fromFace) { var from=fromFace.GetSkeleton();var to=toFace.GetSkeleton();to.timeScale=from.timeScale;var name=GetSyncTargetAnimName(from.AnimationName);if(name==null || to.Skeleton.data.FindAnimation(name)==null){bakeMuzzleController.OnSetAnimation(to.AnimationName,to.loop);return;}to.loop=from.loop;if(!_TryGotoMixTarget(from,to)){to.AnimationName=name;bakeMuzzleController.animationName=to.AnimationName;float end=from.state.GetCurrent(0).animationEnd;if(MathUtil.GT(end,0f)){to.state.GetCurrent(0).AnimationLast=from.state.GetCurrent(0).animationLast;var entry=to.state.GetCurrent(0);float t=(from.state.GetCurrent(0).trackTime/end)*to.state.GetCurrent(0).animationEnd;entry.trackTime=t<0f?0f:t>1f?1f:t;bakeMuzzleController.OnSyncAnimationState(toFace,fromFace);}}_ForceUpdateAnimation(to); }
    [Rva(0x649180)] public void _ForceUpdateAnimation(Spine.Unity.SkeletonAnimation skeleton) { skeleton.Update(0f);bakeMuzzleController.OnUpdate((FP)0f);int n=m_boneFollowers?.Length??0;for(int i=0;i<n;i++)if(m_boneFollowers[i].skeletonRenderer==skeleton)m_boneFollowers[i].DoLateUpdate(); }
    [Rva(0x64a340)] public bool _TryGotoMixTarget(Spine.Unity.SkeletonAnimation from, Spine.Unity.SkeletonAnimation to) { int n=_mixSettings?.Length??0;for(int i=0;i<n;i++){if(!string.Equals(from.AnimationName,_mixSettings[i].mixAnimName) || from.state.GetCurrent(0).next==null || !string.Equals(from.state.GetCurrent(0).next.animation.name,_mixSettings[i].targetAnimName))continue;to.AnimationName=_mixSettings[i].targetAnimName;if(to.loop)bakeMuzzleController.loop=to.loop;bakeMuzzleController.animationName=_mixSettings[i].targetAnimName;return true;}return false; }
    [Rva(0x642c40)] public override void DoUpdateFaceSign(int faceSign) { if(faceSwitcher==null)return;var p=faceSwitcher.transform.localPosition;p.x=faceSign*m_originFaceSwitcherX;faceSwitcher.transform.localPosition=p; }
    [Rva(0x6431b0)] public void FlipSkeletonAnimation(Spine.Unity.SkeletonAnimation skeleton, int faceSign) { var a=skeleton.transform.localEulerAngles;a.y=faceSign<0 ? 180f : 0f;skeleton.transform.localEulerAngles=a; }
    public abstract void ForEachSkeleton(Action<Spine.Unity.SkeletonAnimation> func);
    public abstract void ForEachFaceConfiguration(Action<IFaceConfiguration> func);
    [Rva(0x649350)] public void _OnEvent(Spine.TrackEntry entry, Spine.Event e) { if(!gameObject.activeInHierarchy)return;string key=e.data.name;if(key==AnimationConsts.ON_ATTACK_EVENT){if(bakeMuzzleController.isValid || (!m_useSkinSpineIfBakeMuzzleInvalid && skinHooker?.battleLogicConfig?.enabled==true))return;host.eventPool.Emit((Entity.Event)19,null);}else if(key=="OnAttackFinished"){host.eventPool.Emit((Entity.Event)20,null);}else if(key=="OnPlayEffect"){if(m_spineEffectEmitter)m_spineEffectEmitter.PlayEffect(e.intValue);}else if(key=="OnActivateEffect"){host.eventPool.Emit((Entity.Event)37,null);}else if(key=="OnDeactivateEffect"){host.eventPool.Emit((Entity.Event)38,null);}else if(AnimationConsts.ON_PLAY_AUDIO_EVENTS.Contains(key) && !string.IsNullOrEmpty(e.stringValue) && host!=null){BattleController.PlayAudioAtPos("ON_SPINE_EVENT_TRIGGER",string.Format("{0}.{1}",host.id,e.stringValue),host.worldPosition,host);} }
    [Rva(0x649bf0)] public IEnumerator _ResetSetAlphaInFirstFrame(Spine.Unity.SkeletonAnimation skeleton) { return new __ResetSetAlphaInFirstFrame_d__125(0){__4__this=this,skeleton=skeleton}; }
    [Rva(0x648fe0)] public bool _CheckShowDamageFlash(ref Modifier modifier) { throw new NoImpl(0x648fe0); }
    [Rva(0x649900)] public void _PlayBattleAudio(string signalId) { throw new NoImpl(0x649900); }
    [Rva(0x647b40)] public virtual bool TryGetSpinePrefix(out string prefix) { prefix=null;return false; }
    [Rva(0x643700)] public string GetAnimName(AnimationData data) { bool hasPrefix=TryGetSpinePrefix(out var prefix);string name=string.IsNullOrEmpty(data.animName) ? data.animKey : hasPrefix ? string.Concat(prefix,data.animName) : data.animName; return ReplaceAnimNameForActiveFace(name); }
    [Rva(0x6463e0)] public virtual string ReplaceAnimNameForActiveFace(string animName) { return animName; }
    [Rva(0x643670)] public virtual string GetAnimNameForFace(string animName, IFaceConfiguration face) { throw new NoImpl(0x643670); }
    [Rva(0x6441a0)] public virtual string GetSyncTargetAnimName(string fromAnimName) { return fromAnimName; }
    [Rva(0x648ba0)] public void _CheckMesh() { throw new NoImpl(0x648ba0); }
    [Rva(0x643f20)] public static Spine.Unity.SkeletonAnimation GetSkeletonOrNull(UnitAnimator animator) { return animator != null && animator is SpineAnimator spine ? spine.skeleton : null; }
    [Rva(0x64a670)] public SpineAnimator() { throw new NoImpl(0x64a670); }
    [Rva(0x648050)] public void _Init_b__58_0(Spine.Unity.SkeletonAnimation skeletonEach) { if(skeletonEach!=null){skeletonEach.OnMeshAndMaterialsUpdated-=OnMeshUpdated;skeletonEach.OnMeshAndMaterialsUpdated+=OnMeshUpdated;} }

    public partial class AnimationData
    {
        public string animKey;
        public string animName;
        public bool loop;
        public float speed;
        public bool ignoreMissing;
        public float time;
        public bool valid;

        [Rva(0x636e70)] public string GetAnimName() { throw new NoImpl(0x636e70); }
        [Rva(0x636e20)] public string GetAnimNameWithPrefix(string prefix) { throw new NoImpl(0x636e20); }
        [Rva(0x636ea0)] public override string ToString() { throw new NoImpl(0x636ea0); }
        [Rva(0x637260)] public AnimationData() { throw new NoImpl(0x637260); }
    }

    public partial class SpineSkinData
    {
        public string skinKey;
        public string[] skinPaths;

        [Rva(0x52acc0)] public SpineSkinData() { }
    }

    public partial struct CustomMixAnimSetting
    {
        public string sourceAnimName;
        public string targetAnimName;
        public string mixAnimName;
        public string illegalSourceAnimName;
        public string illegalTargetAnimName;
        public bool acceptAllSource;

        [Rva(0x6375d0)] public override string ToString() { throw new NoImpl(0x6375d0); }
    }

    public sealed partial class __c
    {
        public static __c __9;
        public static Action<IFaceConfiguration> __9__66_0;
        public static DG.Tweening.Core.DOGetter<float> __9__74_0;
        public static Action<Spine.Unity.SkeletonAnimation> __9__75_0;

        static __c() { } // .cctor 0x64e490: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0x64dc80)] public void _OnReset_b__66_0(IFaceConfiguration face) { SpineAnimatorRenderHelper.ClearFacePropertyBlocks(face); }
        [Rva(0x55cce0)] public float _OnTakeDamage_b__74_0() { return 0f; }
        [Rva(0x64dc30)] public void _OnFinish_b__75_0(Spine.Unity.SkeletonAnimation skeletonEach) { if(skeletonEach==null)return;skeletonEach.skipUnityLateUpdateForBatchedMesh=false;SpineAnimatorBatchUpdater.s_registeredMeshes.Remove(skeletonEach); }
    }

    public sealed partial class __ResetSetAlphaInFirstFrame_d__125 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Spine.Unity.SkeletonAnimation skeleton;
        public SpineAnimator __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __ResetSetAlphaInFirstFrame_d__125(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x64e790)] public bool MoveNext() { switch(__1__state){case 0:__1__state=-1;__2__current=Yields.sharedWaitForEndOfFrame;__1__state=1;return true;case 1:__1__state=-1;skeleton.skeleton.a=__4__this.m_resetAlphaCache;__4__this.m_resetAlphaCache=1f;break;}return false; }
        [Rva(0x64e860)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __ResetSetAlphaInFirstFrame_d__125() { } // Placeholder: for subclasses and for loading snapshots
    }
}
