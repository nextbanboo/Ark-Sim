using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class Unit : Entity, IEffectSource, IProjectileSource, IAbilitySource, IActionNodeSource, ISpecialAudioSignalSource, IBuffSource, ITalentOwner, Torappu.Battle.UI.IHudPluginSource
{
    public UnitAnimator _animator;
    public UnitMode[] _modes;
    public Ability[] _commonAbilities;
    public Transform _uiMountPoint;
    public Vector2 _unitHudOffset;
    public Transform _effectTransform;
    public ShadowController _shadow;
    public Color _defaultBodyColor;
    public bool _hideShadowOnRecycle;
    public float _overrideGraphicBound;
    public StringReplacePair[] _hudPluginReplacePairs;
    public PalsyController m_palsyController;
    public GameObject _colliderSprite;
    public bool _showDebugName;
    public bool m_awaked;
    public UnitMode m_currentMode;
    public Ability m_overrideAttack;
    public TargetTrigger m_overrideTrigger;
    public Ability m_overrideCombat;
    public Color m_defaultBodyColor;
    public List<MountPoint> m_mountPoints;
    public Vector3 m_originGraphicHolderPos;
    public Vector3? m_appliedGrapicLocalPos;
    public ITweenHandler m_graphicHolderHeightTween;
    public Collider2D[] m_hitColliers;
    public List<KeyValuePair<Ability, Blackboard>> m_rootDynamicAbilities;
    public ObjectPtr<Buff> m_spShowedBuff;
    public bool m_isSpShowedBuffCountdown;
    public AdvancedSpShowBuffType m_advancedShowType;
    public ObjectPtr<Buff> m_nightmareShowedBuff;
    public bool m_nightmareWakePending;
    public bool m_nightmareHidePending;
    public bool m_attackRangeDirty;
    public List<Tile> m_attackRangeTiles;
    public bool m_originAttackRangeDirty;
    public List<Tile> m_originAttackRangeTiles;
    public GraphicFollowController m_graphicFollow;

    public PalsyController palsyController
    {
        [Rva(0xb4f730)] get { return m_palsyController; }
    }
    public virtual UnitMode defaultMode
    {
        [Rva(0xb4d310)] get { return _modes[0]; }
    }
    public UnitMode currentMode
    {
        [Rva(0xb4d190)] get { return m_currentMode; }
    }
    public virtual bool needUpdateRootHeight
    {
        [Rva(0xb4f0d0)] get { return false; }
    }
    public GameObject colliderSprite
    {
        [Rva(0xb4fdd0)] set { _colliderSprite = value; }
    }
    public int currentModeIndex
    {
        [Rva(0xb4d040)] get { return m_currentMode!=null?m_currentMode.index:-1; }
    }
    public override int faceSign
    {
        [Rva(0xb4d7a0)] get { return animator!=null?animator.faceSign:base.faceSign; }
    }
    public override bool faceToBack
    {
        [Rva(0xb4d8d0)] get { return animator!=null && animator.faceToBack; }
    }
    public override bool faceToDown
    {
        [Rva(0xb4da00)] get { throw new NoImpl(0xb4da00); }
    }
    public override SharedConsts.Direction faceLOrR
    {
        [Rva(0xb4d670)] get { return animator!=null?animator.faceLOrR:base.faceLOrR; }
    }
    public virtual string talentRange
    {
        [Rva(0xb4fca0)] get { return string.Empty; }
    }
    public virtual Ability combat
    {
        [Rva(0xb4cf80)] get { return m_overrideCombat!=null?m_overrideCombat:m_currentMode._combat; }
    }
    public virtual bool hasCombat
    {
        [Rva(0xb4e2c0)] get { return m_currentMode._combat != null; }
    }
    public virtual Ability attack
    {
        [Rva(0xb4cd20)] get { return m_overrideAttack!=null?m_overrideAttack:m_currentMode._attack; }
    }
    public bool hasAttack
    {
        [Rva(0xb4e210)] get { return m_currentMode._attack!=null; }
    }
    public virtual TargetTrigger attackTrigger
    {
        [Rva(0xb4cc60)] get { return m_overrideTrigger!=null?m_overrideTrigger:m_currentMode._attackTrigger; }
    }
    public override SourceApplyWay allApplyWay
    {
        [Rva(0xb4c8b0)] get { throw new NoImpl(0xb4c8b0); }
    }
    public abstract FP ColliderRadius { get; }
    public abstract bool isInCombat { get; }
    public abstract bool isInAttackState { get; }
    public abstract bool isInCombatState { get; }
    public abstract bool isInDyingState { get; }
    public abstract bool isInRebornState { get; }
    public override bool isHidden
    {
        [Rva(0xb4ed90)] get { return !isInCombat && base.isHidden; }
    }
    public virtual bool isMovingBySelf
    {
        [Rva(0xb4ee20)] get { return false; }
    }
    public bool showDebugName
    {
        [Rva(0xb4f960)] get { return _showDebugName; }
    }
    public bool hasRangeToShow
    {
        [Rva(0xb4e480)] get { return rangeToShow != null; }
    }
    public bool hasExtraRangeToShow
    {
        [Rva(0xb4e370)] get { return extraRangesToShow != null && extraRangesToShow.Length != 0; }
    }
    public virtual IDrawableRange rangeToShow
    {
        [Rva(0xb4f790)] get { return (m_currentMode != null ? m_currentMode : defaultMode).rangeToShow; }
    }
    public virtual IDrawableRange[] extraRangesToShow
    {
        [Rva(0xb4d510)] get { return m_currentMode!=null?m_currentMode.extraRangesToShow:defaultMode.extraRangesToShow; }
    }
    public virtual string defaultRangeId
    {
        [Rva(0xb4d390)] get { return null; }
    }
    public override float graphicBoundRadius
    {
        [Rva(0xb4dce0)] get { throw new NoImpl(0xb4dce0); }
    }
    public bool hideUIAttackRange
    {
        [Rva(0xb4e740)] get { throw new NoImpl(0xb4e740); }
    }
    public virtual UnitAnimator animator
    {
        [Rva(0xb4c9e0)] get { return _animator; }
    }
    public UnitAnimatorHooker animatorHooker
    {
        [Rva(0xb4c970)] get { return m_currentMode._animatorHooker; }
    }
    public override Color color
    {
        [Rva(0xb4ceb0)] get { throw new NoImpl(0xb4ceb0); }
        [Rva(0xb4fe50)] set { animator.color=value; }
    }
    public override Color defaultBodyColor
    {
        [Rva(0xb4d1f0)] get { return m_defaultBodyColor*BattleOptions.GLOBAL_UNIT_COLOR; }
    }
    public Color originDefaultBodyColor
    {
        [Rva(0xb4f610)] get { throw new NoImpl(0xb4f610); }
    }
    public override Transform bodyTransform
    {
        [Rva(0xb4cde0)] get { return m_currentMode._bodyTransform; }
    }
    public override Transform graphicTransform
    {
        [Rva(0xb4e160)] get { return animator?.graphicTransform; }
    }
    public override Transform graphicFootTransform
    {
        [Rva(0xb4de60)] get { return animator.graphicFootTransform; }
    }
    public override Transform graphicHolderTransform
    {
        [Rva(0xb4e0e0)] get { return graphicTransform; }
    }
    public override Transform uiPoint
    {
        [Rva(0xb4fd70)] get { return _uiMountPoint; }
    }
    public override Transform hitPoint
    {
        [Rva(0xb4e890)] get { if(animator==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no animator, cannot get hit point",name));return null;}return animator.hitTransform; }
    }
    public override Transform footPoint
    {
        [Rva(0xb4db30)] get { if(animator==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no animator, cannot get foot point",name));return null;}return animator.footTransform; }
    }
    public override Transform muzzlePoint
    {
        [Rva(0xb4ef40)] get { if(animator==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no animator, cannot get muzzle point",name));return null;}return animator.FetchMuzzleTransform(); }
    }
    public override Transform headPoint
    {
        [Rva(0xb4e590)] get { if(animator==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no animator, cannot get head point",name));return null;}return animator.headTransform; }
    }
    public override Transform effectTransform
    {
        [Rva(0xb4d3f0)] get { return _effectTransform; }
    }
    public override EntityCategory category
    {
        [Rva(0xb4ce50)] get { return EntityCategory.DEFAULT; }
    }
    public virtual FP hpToShow
    {
        [Rva(0xb4ebf0)] get { return m_hp; }
    }
    public virtual FP shieldToShow
    {
        [Rva(0xb4f8e0)] get { throw new NoImpl(0xb4f8e0); }
    }
    public FP hpRatioToShow
    {
        [Rva(0xb4eac0)] get { throw new NoImpl(0xb4eac0); }
    }
    public virtual FP[] epArrayToShow
    {
        [Rva(0xb4d4b0)] get { return m_epArray; }
    }
    public ElementType minEpTypeToShow
    {
        [Rva(0xb4eee0)] get { throw new NoImpl(0xb4eee0); }
    }
    public ShadowController shadowController
    {
        [Rva(0xb4f880)] get { return _shadow; }
    }
    public FP graphicHeight
    {
        [Rva(0xb4df10)] get { if(graphicHolderTransform==null)return (FP)(-transform.localPosition.z);return (FP)(-transform.localPosition.z-graphicHolderTransform.localPosition.z); }
    }
    public bool isDummy { get; set; }
    public BasicTalent[] talents { get; set; }
    public bool hasNightmareShowedBuff
    {
        [Rva(0xb4e400)] get { throw new NoImpl(0xb4e400); }
    }
    public bool nightmareWakePending
    {
        [Rva(0xb4f390)] get { return m_nightmareWakePending; }
    }
    public bool nightmareHidePending
    {
        [Rva(0xb4f130)] get { return m_nightmareHidePending; }
    }
    public FP nightmareShowedBuffProgress
    {
        [Rva(0xb4f190)] get { throw new NoImpl(0xb4f190); }
    }
    public virtual Vector2 hudOffset
    {
        [Rva(0xb4ec50)] get { return _unitHudOffset; }
    }
    public bool hasSpShowedBuff
    {
        [Rva(0xb4e510)] get { return m_spShowedBuff.isValid; }
    }
    public bool isSpShowedBuffCountdown
    {
        [Rva(0xb4ee80)] get { return m_isSpShowedBuffCountdown; }
    }
    public virtual FP spShowedBuffProgress
    {
        [Rva(0xb4f9c0)] get { throw new NoImpl(0xb4f9c0); }
    }
    public virtual Torappu.Battle.UI.HudPluginMask hudPluginMask
    {
        [Rva(0xb4ecc0)] get { throw new NoImpl(0xb4ecc0); }
    }
    public virtual bool enableNormalHud
    {
        [Rva(0xb4d450)] get { return true; }
    }
    public List<Tile> attackRangeTiles
    {
        [Rva(0xb4ca40)] get { m_attackRangeTiles??=new List<Tile>();if(m_attackRangeDirty){m_attackRangeTiles.Clear();var r=GetRangeOfMode(currentModeIndex);if(r!=null)Map.instance.TryGetTiles(r,m_attackRangeTiles);if(hasExtraRangeToShow)foreach(var x in extraRangesToShow)Map.instance.TryGetTiles(x,m_attackRangeTiles);for(int i=0;i<m_attackRangeTiles.Count;i++)for(int j=i+1;j<m_attackRangeTiles.Count;j++)if(m_attackRangeTiles[i].Equals(m_attackRangeTiles[j])){m_attackRangeTiles[j]=m_attackRangeTiles[m_attackRangeTiles.Count-1];m_attackRangeTiles.RemoveAt(m_attackRangeTiles.Count-1);}m_attackRangeDirty=false;}return m_attackRangeTiles; }
    }
    public List<Tile> originAttackRangeTiles
    {
        [Rva(0xb4f3f0)] get { m_originAttackRangeTiles??=new List<Tile>();if(m_originAttackRangeDirty){m_originAttackRangeTiles.Clear();var r=GetRangeOfMode(currentModeIndex);if(r!=null)Map.instance.TryGetTilesByOrigin(r,m_originAttackRangeTiles);if(hasExtraRangeToShow)foreach(var x in extraRangesToShow)Map.instance.TryGetTilesByOrigin(x,m_originAttackRangeTiles);for(int i=0;i<m_originAttackRangeTiles.Count;i++)for(int j=i+1;j<m_originAttackRangeTiles.Count;j++)if(m_originAttackRangeTiles[i].Equals(m_originAttackRangeTiles[j])){m_originAttackRangeTiles[j]=m_originAttackRangeTiles[m_originAttackRangeTiles.Count-1];m_originAttackRangeTiles.RemoveAt(m_originAttackRangeTiles.Count-1);}m_originAttackRangeDirty=false;}return m_originAttackRangeTiles; }
    }
    public GraphicFollowController graphicFollow
    {
        [Rva(0xb4dda0)] get { return m_graphicFollow ??= new GraphicFollowController(this); }
    }
    public virtual string hitRangeId
    {
        [Rva(0xb4ea40)] get { return string.Empty; }
    }
    public Collider2D[] hitColliders
    {
        [Rva(0xb4e830)] get { return m_hitColliers; }
    }
    public Vector3 originGraphicHolderLocal
    {
        [Rva(0xb4f6a0)] get { throw new NoImpl(0xb4f6a0); }
    }
    [Rva(0xb42ad0)] public virtual Entity FetchHost() { return null; }
    [Rva(0xb49450)] public void SetSpShowedBuff(ObjectPtr<Buff> buff, bool isSkillCountdown) { throw new NoImpl(0xb49450); }
    [Rva(0xb493a0)] public void SetSpShowedBuff(ObjectPtr<Buff> buff, AdvancedSpShowBuffType advancedType) { throw new NoImpl(0xb493a0); }
    [Rva(0xb492f0)] public void SetNightmareShowedBuff(ObjectPtr<Buff> buff) { throw new NoImpl(0xb492f0); }
    [Rva(0xb49e20)] public void TriggerNightmareWake() { throw new NoImpl(0xb49e20); }
    [Rva(0xb42000)] public void ConsumeNightmareWake() { throw new NoImpl(0xb42000); }
    [Rva(0xb49280)] public void SetNightmareHidePending(bool pending) { m_nightmareHidePending = pending; }
    [Rva(0xb433e0)] public virtual void GatherHudPluginTypes(List<string> pluginNames) { throw new NoImpl(0xb433e0); }
    [Rva(0xb48b30)] public void ReplaceHudPluginTypes(List<string> pluginNames, StringReplacePair replacePair) { throw new NoImpl(0xb48b30); }
    [Rva(0xb443b0)] public IDrawableRange GetRangeOfMode(int mode) { if(mode<0 || mode>=_modes.Length)return null;if(_modes[mode]!=currentMode)MapUtil.FaceTo2d(_modes[mode]._bodyTransform,SharedConsts.FOUR_WAYS[(int)direction]);return _modes[mode].rangeToShow; }
    [Rva(0xb49d50)] public void ToggleMode(bool restartFSM) { throw new NoImpl(0xb49d50); }
    [Rva(0xb499f0)] public void SwitchMode(int index, bool restartFSM) { SwitchMode(index,false,false,restartFSM); }
    [Rva(0xb49900)] public void SwitchMode(int index, bool force, bool isInit, bool restartFSM) { if(index>=0 && index<_modes.Length)SwitchMode(_modes[index],force,isInit,restartFSM); }
    [Rva(0xb49ca0)] public void SwitchToDefaultMode(bool restartFSM) { SwitchMode(defaultMode,false,false,restartFSM); }
    [Rva(0xb42920)] public void EnableShadow(bool enable) { if(_shadow!=null)GameObjectUtil.SetActiveIfNecessary(_shadow.gameObject,enable); }
    [Rva(0xb42880)] public void EnableHoldEffect(bool enable) { throw new NoImpl(0xb42880); }
    [Rva(0xb42a00)] public void EnableVisualPart(bool enable) { throw new NoImpl(0xb42a00); }
    [Rva(0xb49500)] public bool SetSpineSkin(string skinKey) { throw new NoImpl(0xb49500); }
    [Rva(0xb43c90)] public TargetSelector GetCurrentModeSelector() { if(m_currentMode==null || m_currentMode._attackTrigger==null)return null;return currentMode._attackTrigger.selector; }
    [Rva(0xb478b0)] public float PlayAnimation(string animKey, float speed) { return PlayAnimation(animKey,false,speed,false); }
    [Rva(0xb42060)] public bool ContainsAnimation(string animKey, bool allowEmpty) { return animator.ContainsAnimation(animKey,allowEmpty); }
    [Rva(0xb476c0)] public float PlayAnimationInFixedTime(string animKey, float time) { throw new NoImpl(0xb476c0); }
    [Rva(0xb45050)] public void ModifyDefaultColor(Color newColor) { throw new NoImpl(0xb45050); }
    [Rva(0xb47970)] public override float PlayAnimation(string animKey, bool forceFromStart, float speed, bool forcePlay) { return !isInDyingState || forcePlay ? animator.PlayAnimation(animKey,forceFromStart,speed) : 0f; }
    [Rva(0xb4a460)] public override void UpdateAnimPlaybackSpeed(float speed) { animator.UpdateTimeScale(speed); }
    [Rva(0xb439b0)] public override bool GetAnimationTime(string animKey, out float time) { if(animator==null){time=0f;return false;}return animator.GetAnimationTime(animKey,out time); }
    [Rva(0xb43860)] public override bool GetAnimationTime(string animKey, out float time, out float speed) { if(animator==null){time=0f; speed=1f; return false;} return animator.GetAnimationTime(animKey,out time,out speed); }
    [Rva(0xb4a040)] public override bool TryIgnoreEffect(string originEffectKey) { if(animator==null){DLog.LogError((LogChannel)0x32,string.Format("Unit {0} has no animator, cannot ignore effect {1}",name,originEffectKey));return false;}return animator.TryIgnoreEffect(originEffectKey); }
    [Rva(0xb43b00)] public UnitAnimatorHooker GetAnimatorHooker(int modeIndex) { if(_modes==null || modeIndex<0 || modeIndex>=_modes.Length)return null;return _modes[modeIndex]._animatorHooker; }
    public abstract void PlayAudioSignal(string ev, bool ignorePredefined);
    [Rva(0xb47f60)] public virtual void PreloadSpecialAudioSignals(string unitId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0xb47f60); }
    [Rva(0xb44090)] public override MountPoint GetMountPoint(MountPointType mountPoint) { if(animator is SpineAnimator spine && spine.useBakeMuzzle && mountPoint!=MountPointType.FOOT){var baked=spine.GetBakeMountPoint(mountPoint);if(baked!=null)return baked;}if((int)mountPoint>=5 && (int)mountPoint<=29 && mountPoint!=MountPointType.GROUND)return _LazyLoadMountPoint(animator.GetMountPoint(mountPoint));return base.GetMountPoint(mountPoint); }
    [Rva(0xb43f80)] public override MountPoint GetMountPointForEffect(MountPointType mountPoint) { if((int)mountPoint>=5 && (int)mountPoint<=29 && mountPoint!=MountPointType.GROUND)return _LazyLoadMountPoint(animator.GetMountPoint(mountPoint));return base.GetMountPoint(mountPoint); }
    [Rva(0xb4b5f0)] public MountPoint _LazyLoadMountPoint(Transform mpTransform) { if(mpTransform==null)return MountPoint.INVALID;foreach(var m in m_mountPoints)if(m.m_transform==mpTransform)return m;var point=new MountPoint(this,mpTransform);m_mountPoints.Add(point);return point; }
    [Rva(0xb43bc0)] public virtual Blackboard GetAttackBlackboard(UnitMode mode) { return null; }
    [Rva(0xb47470)] public void OverrideAttack(Ability ability, TargetTrigger trigger, bool cancel) { throw new NoImpl(0xb47470); }
    [Rva(0xb475b0)] public void OverrideCombat(Ability ability, bool cancel) { throw new NoImpl(0xb475b0); }
    [Rva(0xb43110)] public virtual void GatherEffects(List<string> effects) { throw new NoImpl(0xb43110); }
    [Rva(0xb42f70)] public void GatherBuffs(List<BuffData> buffs) { throw new NoImpl(0xb42f70); }
    [Rva(0xb43690)] public virtual void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0xb43690); }
    [Rva(0xb42e60)] public virtual void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> actions) { throw new NoImpl(0xb42e60); }
    [Rva(0xb42b30)] public void GatherAbilities(string hostId, string tmplId, List<string> abilities) { throw new NoImpl(0xb42b30); }
    [Rva(0xb44ff0)] public bool IsAttackRangeDirty() { return m_attackRangeDirty; }
    [Rva(0xb43e50)] public virtual string GetModeRangeId(UnitMode mode, RangeIdUsage usage) { return defaultRangeId; }
    [Rva(0xb43f00)] public virtual float GetModeRangeRadius(UnitMode mode) { return -1f; }
    [Rva(0xb45dc0)] public virtual void OnGameOver() { var a = animator; if (a != null) a.OnGameOver(); buffContainer.OnGameOver(); }
    [Rva(0xb43c30)] public virtual Torappu.Battle.Abilities.AbstractBasicAttack GetCurrentAttackOrCombatAbility() { return null; }
    [Rva(0xb46050)] public override void OnInit(float initHeight) { base.OnInit(initHeight);for(int i=0;i<_modes.Length;i++)_modes[i].OnInit();InitCommonAbilities();InitDynamicAbilities();_TouchBakeMuzzleData();SwitchMode(defaultMode,true,true,false);m_defaultBodyColor=_defaultBodyColor;RegisterHitRangeProvider(new RangeIdHitRangeProvider(this)); }
    [Rva(0xb463b0)] public override void OnPostInit() { if(animator!=null) animator.OnUnitPostInit(); shouldRenderFlag=true; }
    [Rva(0xb49660)] public bool SwitchMode(UnitMode nextMode, bool force, bool isInit, bool restartFSM) { if(!force && nextMode==m_currentMode)return false; var oldFace=faceTo; var dir=SharedConsts.FOUR_WAYS[(int)direction]; if(m_currentMode!=null) InactiveMode(m_currentMode,true); var prev=m_currentMode; m_currentMode=nextMode; ActivateMode(nextMode,prev,isInit); OnSwitchMode(nextMode,prev,!isInit && restartFSM); if(!isInit){FaceTo(oldFace,true,false); SetBodyDirection(dir,true);} return true; }
    [Rva(0xb409f0)] public void ActivateMode(UnitMode next, UnitMode last, bool isInit) { if(isInit && animator!=null) animator.OnReset(null); next.gameObject.SetActive(true); if(startIniting){var abilities=next.m_abilities; for(int i=0;i<abilities.Count;i++){if(abilities[i]!=null) abilities[i].Attach(this);}} next.OnActivate(last,isInit); }
    [Rva(0xb445b0)] public void InactiveMode(UnitMode mode, bool inactiveGameObject) { if(mode==null)return; var list=mode.m_abilities; for(int i=0;i<list.Count;i++){var a=list[i]; if(a!=null)a.Detach();} for(int i=0;i<mode.talents.Length;i++){var t=mode.talents[i]; if(t.isValid && t.isAttached)t.Detach();} for(int i=0;i<(mode.m_dynaimcAbilites?.Count??0);i++) mode.m_dynaimcAbilites[i].Key.Detach(); if(inactiveGameObject) mode.gameObject.SetActive(false); }
    [Rva(0xb41b40)] public void AttachCommonAbilities() { throw new NoImpl(0xb41b40); }
    [Rva(0xb44ae0)] public void InitCommonAbilities() { var mode=defaultMode;var bb=GetAttackBlackboard(mode);var id=GetModeRangeId(mode,(RangeIdUsage)4);float radius=GetModeRangeRadius(mode);int n=_commonAbilities?.Length??0;for(int i=0;i<n;i++){var a=_commonAbilities[i];if(a!=null)a.SetData(this,new Ability.Options{blackboard=bb,signalId=string.Empty,rangeId=id,rangeRadius=radius,familyGroup=(Ability.FamilyGroup)4});} }
    [Rva(0xb41c80)] public void AttachRootDynamicAbilities() { throw new NoImpl(0xb41c80); }
    [Rva(0xb44dc0)] public void InitDynamicAbilities() { var id=GetModeRangeId(defaultMode,RangeIdUsage.GENERAL_ABILITY); var r=GetModeRangeRadius(defaultMode); for(int i=0;i<(m_rootDynamicAbilities?.Count??0);i++){var v=m_rootDynamicAbilities[i];if(v.Key!=null) _SetDynamicAbilityData(v.Key,v.Value,id,r);} }
    [Rva(0xb48cc0)] public void RuntimeSetDynamicAbilityData(Ability ability, Blackboard targetBlackboard) { throw new NoImpl(0xb48cc0); }
    [Rva(0xb4b900)] public void _SetDynamicAbilityData(Ability ability, Blackboard targetBlackboard, string rangeId, float rangeRadius) { ability.SetData(this,new Ability.Options{blackboard=targetBlackboard,signalId=string.Empty,rangeId=targetBlackboard.GetStringOrDefault("range_id",rangeId,true),rangeRadius=targetBlackboard.GetFloatOrDefault("range_radius",rangeRadius,true),familyGroup=(Ability.FamilyGroup)4}); }
    [Rva(0xb41450)] public virtual void AssignDynamicAbility(IList<DynamicAbilityData> dynamicAbilities) { if(isDummy || dynamicAbilities==null || dynamicAbilities.Count==0)return;for(int i=0,count=dynamicAbilities.Count;i<count;i++){var d=dynamicAbilities[i];if(d==null)continue;bool existing=false;for(int j=0,commonCount=_commonAbilities?.Length??0;j<commonCount;j++)if(_commonAbilities[j]!=null && d.prefabKey.Equals(_commonAbilities[j].name)){existing=true;break;}if(existing)continue;var ab=BattleController.instance.factory.CreateDynamicAbility(d.prefabKey);if(ab==null)continue;var store=ab.GetComponent<StoreValueComponent>();if((store==null || !MathUtil.GT(store.GetFloat("DYNAMIC_ABILITY_AT_ROOT",false),0f)) && !d.atRoot){if((_modes?.Length??0)==0){Torappu.ObjectPool.PoolManager.Recycle(ab);continue;}for(int j=0;j<_modes.Length;j++){var mode=_modes[j];var a=j==0?ab:BattleController.instance.factory.CreateDynamicAbility(d.prefabKey);a.transform.parentInternal=mode._bodyTransform;Misc.Reset(a.transform);if(a!=null)mode.RegisterDynamicAbility(a,d.blackboard);}}else{ab.transform.parentInternal=directionTransform==null?transform:directionTransform;Misc.Reset(ab.transform);m_rootDynamicAbilities.Add(new KeyValuePair<Ability,Blackboard>(ab,d.blackboard));}} }
    [Rva(0xb40c30)] public void AddRuntimeDynamicAbility(DynamicAbilityData abilityData, IRuntimeDynamicAbilitySource source) { throw new NoImpl(0xb40c30); }
    [Rva(0xb48510)] public bool RemoveRootDynamicAbility(Ability ability) { throw new NoImpl(0xb48510); }
    [Rva(0xb486b0)] public bool RemoveUnitModeDynamicAbility(Ability ability) { throw new NoImpl(0xb486b0); }
    [Rva(0xb4b020)] public void _ClearRootDynamicAbilities() { throw new NoImpl(0xb4b020); }
    [Rva(0xb48250)] public void RemoveDynamicAbilityByAlias(string alias) { throw new NoImpl(0xb48250); }
    [Rva(0xb4aca0)] public override void UpdateBodyColor() { throw new NoImpl(0xb4aca0); }
    [Rva(0xb437a0)] public static string GenerateTalentSignalId(string charId, string tmplId, string talentKey) { return string.Format("{0}.T.{1}",string.IsNullOrEmpty(tmplId)?charId:tmplId,talentKey); }
    [Rva(0xb41dd0)] public bool CheckReborn(out RebornData rebornData) { int n=talents?.Length??0;for(int i=0;i<n;i++){if(talents[i].isAttached && talents[i].CheckReborn(out rebornData))return true;}rebornData=default;return false; }
    [Rva(0xb42130)] public virtual void DoFakeDeath(RebornData rebornData) { buffContainer.ClearWithWhiteList(rebornData.buffsRetainedWhenReborn,false);ClearHoldEffects();UpdateBodyColor();BattleController.instance.eventPool.Emit((BattleEvent)0x2b,this);buffContainer.OnOwnerReborn(); }
    [Rva(0xb422b0)] public virtual void DoReborn(RebornData data) { eventPool.Emit((Event)0x1d,null);SetHpInternal(maxHp*data.hpRatio,true,false,false);SwitchMode(data.modeIndex,true,false,false);if(data.buffs==null)return;for(int i=0;i<data.buffs.Length;i++)AddBuff(data.buffs[i],this,null,data.blackboard,null,null,null); }
    [Rva(0xb44870)] public void InheritRebornHpRatio(FP hpRatio) { throw new NoImpl(0xb44870); }
    [Rva(0xb470d0)] public void OnStartAttack() { }
    [Rva(0xb45ae0)] public void OnFinishAttack() { }
    [Rva(0xb45b40)] public override void OnFinish(FinishReason reason) { base.OnFinish(reason); animator.OnFinish(); InactiveMode(m_currentMode,false); m_overrideAttack=null; m_overrideTrigger=null; m_overrideCombat=null; m_appliedGrapicLocalPos=null; if(_shadow!=null && !_hideShadowOnRecycle) _shadow.gameObject.SetActive(false); if(_colliderSprite!=null) _colliderSprite.SetActive(false); if(!isDummy) BattleController.instance.OnUnitFinished(this,reason); }
    [Rva(0xb47130)] public virtual void OnSwitchMode(UnitMode next, UnitMode last, bool restartFSM) { if(restartFSM && m_stateMachine.isRunning){var state=m_stateMachine.currentStateId; m_stateMachine.Stop(); m_stateMachine.Start(state);} OnAttackRangeChanged(); buffContainer.OnUnitSwitchMode(); }
    [Rva(0xb45950)] public override void OnFaceChanged(Vector2 newDir, Vector2 oldDir, bool force, bool isIdle) { if(animator!=null) animator.OnFaceChanged(newDir,oldDir,force,isIdle); }
    [Rva(0xb45170)] public override void OnAttackRangeChanged() { m_attackRangeDirty=true; m_originAttackRangeDirty=true; base.OnAttackRangeChanged(); }
    [Rva(0xb47250)] public override void OnTakeDamage(ref Modifier modifier, bool force) { base.OnTakeDamage(ref modifier,force);if(!modifier.isCancelled)animator.OnTakeDamage(ref modifier); }
    [Rva(0xb46ca0)] public override void OnReset() { base.OnReset();isDummy=false;m_spShowedBuff=(Buff)null;m_nightmareShowedBuff=(Buff)null;m_nightmareWakePending=false;m_nightmareHidePending=false;m_attackRangeDirty=true;m_originAttackRangeDirty=true;_InitUnitModes();if((_modes?.Length??0)>0)m_currentMode=defaultMode;if(_shadow!=null){_shadow.gameObject.SetActive(true);_shadow.Reset(this);}if(_colliderSprite!=null)_colliderSprite.SetActive(true);m_mountPoints.Clear();UnregisterHitRangeProvider("RANGE_ID_HIT_RANGE_CHECKER_PROVIDER");m_palsyController.Reset(this); }
    [Rva(0xb49a90)] public override void SwitchSide(SideType newSide) { throw new NoImpl(0xb49a90); }
    [Rva(0xb45620)] public override void OnBorn() { base.OnBorn();BattleController.instance.RegisterUnit(this);int n=_commonAbilities?.Length??0;for(int i=0;i<n;i++){var a=_commonAbilities[i];if(a!=null)a.Attach(this);}for(int i=0;i<(m_rootDynamicAbilities?.Count??0);i++){var a=m_rootDynamicAbilities[i].Key;if(a!=null)a.Attach(this);}BattleController.instance.OnUnitBorn(this);buffContainer.OnOwnerPostBorn(); }
    [Rva(0xb450d0)] public override void OnAllocate() { if(!m_awaked){m_awaked=true;OnAwake();} base.OnAllocate(); }
    [Rva(0xb466f0)] public override void OnRecycle() { if(m_rootDynamicAbilities!=null && m_rootDynamicAbilities.Count>0){foreach(var p in m_rootDynamicAbilities)Torappu.ObjectPool.PoolManager.Recycle(p.Key);m_rootDynamicAbilities.Clear();}for(int i=0;i<(_modes?.Length??0);i++){var m=_modes[i];if(m.m_dynaimcAbilites!=null && m.m_dynaimcAbilites.Count>0){foreach(var p in m.m_dynaimcAbilites)Torappu.ObjectPool.PoolManager.Recycle(p.Key);m.m_dynaimcAbilites.Clear();}}BattleController.instance.UnregisterUnit(this);for(int i=0,count=talents?.Length??0;i<count;i++)talents[i].OnRecycle();if(_shadow!=null && _hideShadowOnRecycle)_shadow.gameObject.SetActive(false);_KillGraphicHolderHeightTween();_ApplyGraphicHolderPos(m_originGraphicHolderPos);graphicFollow.ReleaseAll();base.OnRecycle(); }
    [Rva(0xb47380)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(_shadow!=null && _shadow.gameObject.activeSelf)_shadow.OnUpdate(); }
    [Rva(0xb46280)] public override void OnLateTick(FP deltaTime) { var a=animator;if(a!=null)a.OnTick(deltaTime);graphicFollow.Tick(); }
    [Rva(0xb45330)] public virtual void OnAwake() { if(_animator==null)_animator=GetComponentInChildren<UnitAnimator>(true);if(graphicHolderTransform!=null){m_originGraphicHolderPos=graphicHolderTransform.localPosition;m_appliedGrapicLocalPos=null;}if(_uiMountPoint==null)_uiMountPoint=transform;if(_effectTransform==null){_effectTransform=new GameObject("Effect").transform;_effectTransform.parentInternal=transform;Misc.Reset(_effectTransform);}m_hitColliers=GetComponents<Collider2D>();talents=GetComponentsInChildren<BasicTalent>(true); }
    [Rva(0xb480a0)] public void RecollectTalents() { talents=GetComponentsInChildren<BasicTalent>(true); }
    [Rva(0xb45eb0)] public override void OnHpZero(bool noSource, bool skipReborn) { if(!skipReborn && CheckReborn(out var reborn)){OnReborn(reborn);return;}base.OnHpZero(noSource,skipReborn); }
    [Rva(0xb464f0)] public virtual void OnReborn(RebornData rebornData) { DoFakeDeath(rebornData);DoReborn(rebornData);BattleController.instance.CreateEffects(rebornData.effects,this,this,faceVector,1f); }
    [Rva(0xb451e0)] public override void OnAttributeDirty(AttributeType attributeType, FP oldValue) { base.OnAttributeDirty(attributeType,oldValue);if((int)attributeType==15 && attackTrigger!=null)attackTrigger.OnAbilityExtendUpdated(abilityRangeForwardExtend); }
    [Rva(0xb47aa0)] public virtual void PopulateSnapshotToHashBuilder(HashCodeBuilder builder) { throw new NoImpl(0xb47aa0); }
    [Rva(0xb47d20)] public virtual void PopulateSnapshotToStrBuilder(System.Text.StringBuilder builder) { throw new NoImpl(0xb47d20); }
    [Rva(0xb4b190)] public void _InitUnitModes() { for(int i=0,n=_modes?.Length??0;i<n;i++){var mode=_modes[i]; if(!mode.m_inited){mode.m_inited=true;mode.host=this;mode.index=i;mode._bodyTransform=mode._bodyTransform==null ? mode.transform : mode._bodyTransform;mode._InitTalents();mode._InitAbilities();} _modes[i].gameObject.SetActive(false);} if(animator!=null)animator.Init(this); }
    [Rva(0xb4ab50)] public void UpdateAttackSelector(string blackboardKey, FP value, int modeIndex) { if(modeIndex<0){foreach(var m in _modes)_UpdateModeAttackSelector(m,blackboardKey,value);}else if(_modes!=null && modeIndex<_modes.Length)_UpdateModeAttackSelector(_modes[modeIndex],blackboardKey,value); }
    [Rva(0xb4aa00)] public void UpdateAttackSelector(string blackboardKey, string value, int modeIndex) { if(modeIndex<0){foreach(var m in _modes)_UpdateModeAttackSelector(m,blackboardKey,value);}else if(CollectionExtensions.CheckValidIndex(_modes,modeIndex))_UpdateModeAttackSelector(_modes[modeIndex],blackboardKey,value); }
    [Rva(0xb4c3f0)] public void _UpdateModeAttackSelector(UnitMode mode, string blackboardKey, FP value) { if(mode==null || mode._attack==null)return;mode._attack.AssignBlackboard(blackboardKey,value);mode._attack.UpdateSelector(); }
    [Rva(0xb4c260)] public void _UpdateModeAttackSelector(UnitMode mode, string blackboardKey, string value) { if(mode==null || mode._attack==null)return;mode._attack.AssignBlackboard(blackboardKey,value);mode._attack.UpdateSelector(); }
    [Rva(0xb4a530)] public void UpdateAttackBlackboard(Blackboard newBlackboard, int modeIndex) { throw new NoImpl(0xb4a530); }
    [Rva(0xb4c130)] public void _UpdateModeAttackBlackboard(UnitMode mode, Blackboard newBlackboard) { throw new NoImpl(0xb4c130); }
    [Rva(0xb4a660)] public void UpdateAttackRange(string newRangeId, int modeIndex) { throw new NoImpl(0xb4a660); }
    [Rva(0xb488f0)] public void ReplaceAttackAndCombatDamageType(int modeIndex, DamageType damageType) { throw new NoImpl(0xb488f0); }
    [Rva(0xb44260)] public string GetRangeIdByModeIndex(int modeIndex) { if (!CollectionExtensions.CheckValidIndex(_modes, modeIndex)) return null; var m = _modes[modeIndex]; return m._attack != null && m._attackTrigger != null ? m._attack.rangeId : null; }
    [Rva(0xb48e50)] public override void SetGraphicHolderHeightOffset(FP heightOffset, FP duration, string audioSignalOnStop, bool useGlobalPos) { var d=new __c__DisplayClass293_0{__4__this=this,useGlobalPos=useGlobalPos,audioSignalOnStop=audioSignalOnStop};if(graphicHolderTransform==null)return;_KillGraphicHolderHeightTween();FP start=(FP)(-graphicHolderTransform.localPosition.z);if(m_graphicFollow!=null && m_graphicFollow.isActive)start-=(FP)m_graphicFollow.currentLocalOffset.z;FP end=(FP)(-m_originGraphicHolderPos.z)+heightOffset;if(!MathUtil.GT(duration,FP.Zero)){DoSetGraphicHolderHeight(end,useGlobalPos);return;}m_graphicHolderHeightTween=BattleController.StartBattleTween(start,new Action<FP>(d._SetGraphicHolderHeightOffset_b__0),end,duration).OnStop(new System.Action(d._SetGraphicHolderHeightOffset_b__1)).SetEase((EaseFunctions.Interpolator.EaseType)2).Play(); }
    [Rva(0xb424f0)] public void DoSetGraphicHolderHeight(FP height, bool useGlobalPos) { if(graphicHolderTransform==null)return;Vector3 p=m_appliedGrapicLocalPos??m_originGraphicHolderPos;if(useGlobalPos){p=graphicHolderTransform.position;p.z=-(float)height;p=transform.InverseTransformVector(p);}else p.z=-(float)height;var spine=animator as SpineAnimator;if(spine!=null)spine.UpdateBaseline();_ApplyGraphicHolderPos(p); }
    [Rva(0xb48120)] public void RefreshGraphicHolderPosForFollow() { if(graphicHolderTransform==null)return;_ApplyGraphicHolderPos(m_appliedGrapicLocalPos ?? m_originGraphicHolderPos); }
    [Rva(0xb4ae30)] public void _ApplyGraphicHolderPos(Vector3 localPos) { m_appliedGrapicLocalPos=localPos;if(m_graphicFollow!=null && m_graphicFollow.isActive)localPos=m_graphicFollow.currentLocalOffset+localPos;if(BattleController.isDeterministic)localPos=DeterministicUtil.TruncateLocalPos(localPos);graphicHolderTransform.localPosition=localPos; }
    [Rva(0xb4b870)] public void _ResetGraphicHolderHeight() { throw new NoImpl(0xb4b870); }
    [Rva(0xb4b450)] public void _KillGraphicHolderHeightTween() { if(m_graphicHolderHeightTween!=null){m_graphicHolderHeightTween.Kill(false);m_graphicHolderHeightTween=null;} }
    [Rva(0xb49ea0)] public bool TryFindFirstCommonAbility(string searchName, out Ability result) { for(int i=0,n=CollectionExtensions.SafeCount(_commonAbilities);i<n;i++){var a=_commonAbilities[i];if(a!=null && string.Equals(a.searchName,searchName)){result=a;return true;}}result=null;return false; }
    public abstract string GetBakeMuzzleDataPath();
    [Rva(0xb4bab0)] public void _TouchBakeMuzzleData() { var s=animator as SpineAnimator;if(s==null)return;var config=s.skinHooker?.battleLogicConfig;var path=GetBakeMuzzleDataPath();if(config==null || !config.enabled){string msg;if(string.IsNullOrEmpty(path))msg="[BakeMuzzleCheck] Missing baked muzzle data for unit \"";else if(BakeMuzzleDataHolder.instanceOrNull==null)msg="[BakeMuzzleCheck] Failed to init data holder for unit \"";else if(BakeMuzzleDataHolder.instanceOrNull.Touch(path))return;else msg="[BakeMuzzleCheck] Failed to load baked muzzle data for unit \"";DLog.LogError(string.Concat(msg,id,"\", expected resource \"",path,"\"."));return;}var h=BakeMuzzleDataHolder.instanceOrNull;bool ok=h!=null && !string.IsNullOrEmpty(config.sourceBakePath) && h.Touch(config.sourceBakePath) && !string.IsNullOrEmpty(path) && h.Touch(path);if(ok){s.SetUseSkinSpineIfBakeMuzzleInvalid(false);return;}DLog.LogError(string.Concat("[SkinBattleLogic] Cannot load bake data for unit \"",id,"\": source \"",config.sourceBakePath,"\", skin \"",path,"\"."));if(!config.useSpineIfBakeMuzzleInvalid)BattleController.instance.CriticalAlertAndForceExit(StringRes.ALERT_BATTLE_RES_CORRUPTED_ERROR,"hot_update");s.SetUseSkinSpineIfBakeMuzzleInvalid(config.useSpineIfBakeMuzzleInvalid); }
    [Rva(0xb4c580)] public Unit() { throw new NoImpl(0xb4c580); }
    [Rva(0xb4a3c0)] public Color _UpdateBodyColor_b__248_0() { throw new NoImpl(0xb4a3c0); }
    [Rva(0xb4a410)] public void _UpdateBodyColor_b__248_1(Color val) { throw new NoImpl(0xb4a410); }

    public partial struct RebornData
    {
        public int modeIndex;
        public bool keepAlive;
        public FP rebornTime;
        public FP hpRatio;
        public BuffData[] buffs;
        public Blackboard blackboard;
        public string[] effects;
        public FP hpRechargeRatio;
        public List<string> buffsRetainedWhenReborn;
        public bool clearEffectsAfterReborn;
        public bool rebornAfterWave;
        public int rebornAfterWaveCnt;

    }

    public partial class PalsyController
    {
        public Unit m_owner;
        public List<ObjectPtr<Buff>> m_maxStackCntHolder;
        public int m_limitedPalsyStackCnt;
        public int m_defaultPalsyStackCnt;

        public int currentPalsyMaxStackCnt
        {
            [Rva(0xb3c470)] get { return m_owner!=null && m_maxStackCntHolder.Count>0?m_limitedPalsyStackCnt:m_defaultPalsyStackCnt; }
        }
        [Rva(0xb3bd00)] public void Reset(Unit owner)
        {
            m_owner = owner;
            m_maxStackCntHolder.Clear();
            m_limitedPalsyStackCnt = BattleMiscDB.data.miscConfig.palsyLimitedStackCnt;
            if (BuffDBUtil.TryGetBuffData(SharedConsts.PALSY_BUFF_KEY, out var buff))
                m_defaultPalsyStackCnt = buff.maxStackCnt;
        }
        [Rva(0xb3b860)] public void AddPalsyLimit(Buff source) { int old=currentPalsyMaxStackCnt;m_maxStackCntHolder.Add(source);if(m_owner!=null && m_owner.buffContainer.TryGetOverrideGroup("palsy[stack]",out _))_UpdateMaxStackCntChanges(old); }
        [Rva(0xb3bb80)] public void RemovePalsyLimit(Buff source) { int old=currentPalsyMaxStackCnt;m_maxStackCntHolder.Remove(source);if(m_owner!=null && m_owner.buffContainer.TryGetOverrideGroup("palsy[stack]",out _))_UpdateMaxStackCntChanges(old); }
        [Rva(0xb3ba60)] public void OnPalsyStackAdd(Buff palsyBuff) { if(m_owner==null)return;if(m_owner.buffContainer.TryGetOverrideGroup("palsy[stack]",out var group))_TryOverflow(group,palsyBuff.stackCnt); }
        [Rva(0xb3be30)] public void TryOverflowPalsy() { throw new NoImpl(0xb3be30); }
        [Rva(0xb3bf30)] public void _TryOverflow(Buff.OverrideGroup overrideGroup, int addedStack) { int limit=currentPalsyMaxStackCnt;if(overrideGroup!=null)addedStack+=overrideGroup.stackCnt;bool show=false;for(int i=0;i<addedStack-limit;i++)show|=m_owner.buffContainer.OnPalsyOverflow();if(overrideGroup!=null)overrideGroup.SetMaxStackCnt(currentPalsyMaxStackCnt,true);if(show)BattleController.instance.CreateEffect(BattleMiscDB.data.miscConfig.palsyOverflowEffect,m_owner,m_owner,1f); }
        [Rva(0xb3c0d0)] public void _UpdateMaxStackCntChanges(int originCnt) { for(int i=m_maxStackCntHolder.Count-1;i>=0;i--){var src=m_maxStackCntHolder[i];if(src==(Buff)null || !src.isValid)m_maxStackCntHolder.RemoveAt(i);}int cur=currentPalsyMaxStackCnt;if(cur!=originCnt && m_owner!=null && m_owner.buffContainer.TryGetOverrideGroup("palsy[stack]",out var grp)){int count=grp.stackCnt;for(int i=0;i<count-cur;i++)m_owner.buffContainer.OnPalsyOverflow();if(grp!=null)grp.SetMaxStackCnt(currentPalsyMaxStackCnt,true);} }
        [Rva(0xb3c3b0)] public PalsyController() { throw new NoImpl(0xb3c3b0); }
    }

    public partial struct StringReplacePair
    {
        public string from;
        public string to;

    }

    public partial class RangeIdHitRangeProvider : IHitRangeProvider
    {
        public const string RANGE_ID_HIT_RANGE_CHECKER_PROVIDER = "RANGE_ID_HIT_RANGE_CHECKER_PROVIDER";
        public RangeData m_data;
        public ObjectPtr<Unit> m_owner;

        public string providerId
        {
            [Rva(0xb3c930)] get { return "RANGE_ID_HIT_RANGE_CHECKER_PROVIDER"; }
        }
        [Rva(0xb3c8a0)] public RangeIdHitRangeProvider(ObjectPtr<Unit> owner) { m_owner = owner; }
        [Rva(0xb3c530)] public bool IsInHitRange(HitRangeOption option) { var owner=m_owner.Lock();if(owner==null)return true;var id=owner.hitRangeId;if(string.IsNullOrEmpty(id))return true;if(!RangeDB.instance.TryGetValue(id,out var r)){DLog.LogError(string.Format("HitRangeId [{0}] not found",id));return true;}return r.grids.Contains(GridPosition.RotateVector(option.pos-owner.gridPosition,owner.direction,r.direction)); }
        [Rva(0xb3c810)] public bool IsTargetIn(HitRangeOption option) { return true; }
        protected RangeIdHitRangeProvider() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class __c__DisplayClass293_0
    {
        public Unit __4__this;
        public bool useGlobalPos;
        public string audioSignalOnStop;

        [Rva(0x52acc0)] public __c__DisplayClass293_0() { }
        [Rva(0xb3c9b0)] public void _SetGraphicHolderHeightOffset_b__0(FP val) { __4__this.DoSetGraphicHolderHeight(val,useGlobalPos); }
        [Rva(0xb3c9e0)] public void _SetGraphicHolderHeightOffset_b__1() { __4__this.m_graphicHolderHeightTween=null;if(!string.IsNullOrEmpty(audioSignalOnStop))BattleController.PlayAudioAtPos("ON_CUSTOM_TRIGGER",audioSignalOnStop,__4__this.transform.position,null); }
    }
}
