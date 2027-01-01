using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class Entity : BObject, IComparable<Entity>, IGraphicFollowSource
{
    public const float FACE_TO_TARGET_MIN_DISTANCE_SQR = 0.0400000028f;
    public StateMachine m_stateMachine;
    public FP m_hp;
    public FP m_es;
    public int m_respawnCnt;
    public FP[] m_epArray;
    public bool m_isLocated;
    public bool m_startIniting;
    public bool m_isDialogTarget;
    public Vector2 m_faceTo;
    public MotionMode m_changeableMotionMode;
    public long m_nextAbnormalPresentSeq;
    public long m_groundBoundPresentSeq;
    public long m_levitatePresentSeq;
    public Attributes m_attributes;
    public EventPool<Event> m_eventPool;
    public PrecisePeriodicTimer m_hpRecoverTimer;
    public HashSet<ObjectPtr<Torappu.Battle.Effects.Effect>> m_holdEffects;
    public List<Torappu.Battle.Effects.ColorModifier> m_colorModifiers;
    public PrecisePeriodicTimer m_epRecoverTimer;
    public ListSet<Ability> m_abilities;
    public bool m_abilitiesDirtyFlag;
    public bool m_isSuicide;
    public SharedConsts.Direction m_direction;
    public List<Ability> m_cachedAbilities;
    public SpController m_spController;
    public EPController m_epController;
    public ShieldUIController m_shieldController;
    public Dictionary<string, BuffEffectHolder> m_buffEffects;
    public List<IAbilityAttachment>[] m_abilityAttachments;
    public MountPoint m_footMountPoint;
    public MountPoint m_hitMountPoint;
    public MountPoint m_muzzleMountPoint;
    public MountPoint m_headMountPoint;
    public MountPoint m_uiMountPoint;
    public static List<ObjectPtr<Torappu.Battle.Effects.Effect>> s_effects;
    public HitRangeManager m_hitRangeManager;
    public HatredOffsetManager m_hatredOffsetManager;
    public static bool s_softLock;

    public bool isAlive
    {
        [Rva(0x748bc0)] get { { return isValid; } }
    }
    public string id { get; set; }
    public string tmplId { get; set; }
    public string realId
    {
        [Rva(0x74b930)] get { return string.IsNullOrEmpty(tmplId)?id:tmplId; }
    }
    public virtual bool isMine
    {
        [Rva(0x7499d0)] get { return true; }
    }
    public virtual bool alive
    {
        [Rva(0x745360)] get { return m_stateMachine.isRunning && MathUtil.GT(m_hp,(FP)0); }
    }
    public virtual bool aliveOrDying
    {
        [Rva(0x745250)] get { return alive; }
    }
    public virtual bool aliveOrReborn
    {
        [Rva(0x7452e0)] get { return m_stateMachine.isRunning; }
    }
    public bool isStateRunning
    {
        [Rva(0x74a170)] get { return m_stateMachine.isRunning; }
    }
    public int currentStateId
    {
        [Rva(0x7465d0)] get { return m_stateMachine.currentStateId; }
    }
    public bool hpIsFull
    {
        [Rva(0x748510)] get { throw new NoImpl(0x748510); }
    }
    public bool epIsFull
    {
        [Rva(0x746e60)] get { throw new NoImpl(0x746e60); }
    }
    public bool isInEpBreakRecovery
    {
        [Rva(0x7496d0)] get { return m_epController.isInBreakRecovery; }
    }
    public ElementType epRecoveryType
    {
        [Rva(0x746fe0)] get { return m_epController.recoveryType; }
    }
    public Attributes attributes
    {
        [Rva(0x7457d0)] get { return m_attributes; }
    }
    public EventPool<Event> eventPool
    {
        [Rva(0x747430)] get { return m_eventPool; }
    }
    public FinishReason finishReason { get; set; }
    public Context context
    {
        [Rva(0x746490)] get { return BattleController.instance.context; }
    }
    public override Vector2 faceTo
    {
        [Rva(0x7477a0)] get { return m_faceTo; }
    }
    public SharedConsts.Direction faceDirection
    {
        [Rva(0x7474b0)] get { return MapUtil.ParseDirection(m_faceTo,0f); }
    }
    public virtual int faceSign
    {
        [Rva(0x747630)] get { return m_faceTo.x<0f?-1:1; }
    }
    public Vector2 faceVector
    {
        [Rva(0x747830)] get { return faceSign<0?Vector2.left:Vector2.right; }
    }
    public virtual bool faceToBack
    {
        [Rva(0x7476c0)] get { return false; }
    }
    public virtual bool faceToDown
    {
        [Rva(0x747730)] get { return false; }
    }
    public abstract FP hatred { get; }
    public abstract EntityCategory category { get; }
    public MotionMode pathMotionMode { get; set; }
    public MotionMode changeableMotionMode
    {
        [Rva(0x7462f0)] get { if(isGroundBound && (!isLevitate || m_groundBoundPresentSeq>m_levitatePresentSeq)) return MotionMode.WALK; if(isLevitate && (!isGroundBound || m_levitatePresentSeq>m_groundBoundPresentSeq)) return MotionMode.FLY; return m_changeableMotionMode; }
        [Rva(0x74cc80)] set { var old=m_changeableMotionMode; m_changeableMotionMode=value; if(old!=value) OnMotionModeChanged(old,value); }
    }
    public MotionMode rawChangeableMotionMode
    {
        [Rva(0x74b8b0)] get { return m_changeableMotionMode; }
    }
    public abstract SourceApplyWay allApplyWay { get; }
    public abstract Tile rootTile { get; }
    public abstract Tile oldTile { get; }
    public abstract List<ObjectPtr<Projectile>> managedProjectiles { get; }
    public Tile originTile { get; set; }
    public bool isOnHighland
    {
        [Rva(0x749b90)] get { throw new NoImpl(0x749b90); }
    }
    public SpController spController
    {
        [Rva(0x74bbe0)] get { return m_spController; }
    }
    public EPController epController
    {
        [Rva(0x746d40)] get { return m_epController; }
    }
    public ShieldUIController shieldUIController
    {
        [Rva(0x74ba40)] get { return m_shieldController; }
    }
    public bool unfinished
    {
        [Rva(0x74c6d0)] get { return finishReason==FinishReason.NONE; }
    }
    public bool isLocated
    {
        [Rva(0x749950)] get { return m_isLocated; }
    }
    public abstract FP createdTime { get; }
    public int respawnCnt
    {
        [Rva(0x74b9d0)] get { return m_respawnCnt; }
        [Rva(0x74d4a0)] set { m_respawnCnt = value; }
    }
    public SharedConsts.Direction direction
    {
        [Rva(0x746b20)] get { return m_direction; }
        [Rva(0x74cd50)] set { if(m_direction==value)return;buffContainer.OnBeforeDirectionChange();m_direction=value;buffContainer.OnDirectionChanged(); }
    }
    public virtual SharedConsts.Direction faceLOrR
    {
        [Rva(0x747580)] get { return faceSign>-1?(SharedConsts.Direction)3:(SharedConsts.Direction)1; }
    }
    public virtual Transform bodyTransform
    {
        [Rva(0x745a30)] get { return transform; }
    }
    public virtual Transform graphicTransform
    {
        [Rva(0x747e30)] get { return transform; }
    }
    public virtual Transform graphicFootTransform
    {
        [Rva(0x747db0)] get { return transform; }
    }
    public abstract Transform graphicHolderTransform { get; }
    public virtual Transform directionTransform
    {
        [Rva(0x746ab0)] get { return null; }
    }
    public abstract Color color { get; set; }
    public string stateDebugStr
    {
        [Rva(0x74c1c0)] get { throw new NoImpl(0x74c1c0); }
    }
    public Buff.BuffContainer buffContainer { get; set; }
    public MapLayer mapLayer { get; set; }
    public bool isNotAliveAndStartFinishing
    {
        [Rva(0x749ad0)] get { return inited&&!alive&&finishReason!=0; }
    }
    public bool startIniting
    {
        [Rva(0x74c140)] get { return m_startIniting; }
    }
    public bool canRecoverHp
    {
        [Rva(0x745d60)] get { return MathUtil.GT(sumUpHpRecoveryPerSec,(FP)0); }
    }
    public bool canRecoverSp
    {
        [Rva(0x745e40)] get { return MathUtil.GT(spRecoveryPerSec,(FP)0); }
    }
    public bool canRecoverEp
    {
        [Rva(0x745c80)] get { return MathUtil.GT(sumUpEpRecoveryPerSec,(FP)0); }
    }
    public bool canUseAbility
    {
        [Rva(0x745f20)] get { return !isStunned && !isFrozen && !isLevitate && !attributes.GetAbnormalFlag(AbnormalFlag.PALSYING) && !isDoze; }
    }
    public bool canUseAtkOrCbt
    {
        [Rva(0x746060)] get { if(isStunned || isFrozen || isLevitate || attributes.GetAbnormalFlag(AbnormalFlag.PALSYING) || isDoze || attributes.GetAbnormalFlag(AbnormalFlag.FORCE_DISARMED)) return false; return !attributes.GetAbnormalFlag(AbnormalFlag.DISARMED) || attributes.GetAbnormalFlag(AbnormalFlag.INVINCIBLE); }
    }
    public bool canMove
    {
        [Rva(0x745b30)] get { return !isStunned && !attributes.GetAbnormalFlag(AbnormalFlag.UNMOVABLE) && !attributes.GetAbnormalFlag(AbnormalFlag.UNMOVABLE_PRIVATE) && !isFrozen && !isLevitate; }
    }
    public bool isSuicide
    {
        [Rva(0x74a2b0)] get { return m_isSuicide; }
    }
    public virtual float delayToRecycle
    {
        [Rva(0x746a40)] get { return 0.0f; }
    }
    public abstract bool isFixedRotation { get; }
    public virtual int initState
    {
        [Rva(0x7489f0)] get { return 0; }
    }
    public virtual Color defaultBodyColor
    {
        [Rva(0x746970)] get { return SharedConsts.DEFAULT_UNIT_COLOR; }
    }
    public bool shouldRenderFlag { get; set; }
    public virtual float graphicBoundRadius
    {
        [Rva(0x747d00)] get { throw new NoImpl(0x747d00); }
    }
    public abstract Transform footPoint { get; }
    public abstract Transform hitPoint { get; }
    public abstract Transform muzzlePoint { get; }
    public abstract Transform headPoint { get; }
    public abstract Transform uiPoint { get; }
    public virtual Transform effectTransform
    {
        [Rva(0x746ba0)] get { return transform; }
    }
    public MountPoint footMountPoint
    {
        [Rva(0x7479d0)] get { if(m_footMountPoint==null){if(footPoint==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no footPoint.",name));return null;}m_footMountPoint=new MountPoint(this,footPoint);}else if(footPoint==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no footPoint.",name));}else if(m_footMountPoint.m_transform!=footPoint)m_footMountPoint=new MountPoint(this,footPoint);return m_footMountPoint; }
    }
    public MountPoint hitMountPoint
    {
        [Rva(0x7481e0)] get { if(m_hitMountPoint==null){if(hitPoint==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no hitPoint.",name));return null;}m_hitMountPoint=new MountPoint(this,hitPoint);}else if(hitPoint==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no hitPoint.",name));}else if(m_hitMountPoint.m_transform!=hitPoint)m_hitMountPoint=new MountPoint(this,hitPoint);return m_hitMountPoint; }
    }
    public MountPoint muzzleMountPoint
    {
        [Rva(0x74b3e0)] get { if(m_muzzleMountPoint==null){if(muzzlePoint==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no muzzlePoint.",name));return null;}m_muzzleMountPoint=new MountPoint(this,muzzlePoint);}else if(muzzlePoint==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no muzzlePoint.",name));}else if(m_muzzleMountPoint.m_transform!=muzzlePoint)m_muzzleMountPoint=new MountPoint(this,muzzlePoint);return m_muzzleMountPoint; }
    }
    public MountPoint headMountPoint
    {
        [Rva(0x747eb0)] get { if(m_headMountPoint==null){if(headPoint==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no headPoint.",name));return null;}m_headMountPoint=new MountPoint(this,headPoint);}else if(headPoint==null){DLog.LogError((LogChannel)0x32,HGString.Format("Unit {0} has no headPoint.",name));}else if(m_headMountPoint.m_transform!=headPoint)m_headMountPoint=new MountPoint(this,headPoint);return m_headMountPoint; }
    }
    public MountPoint uiMountPoint
    {
        [Rva(0x74c550)] get { if(m_uiMountPoint==null || m_uiMountPoint.m_transform!=uiPoint)m_uiMountPoint=new MountPoint(this,uiPoint);return m_uiMountPoint; }
    }
    public FP hp
    {
        [Rva(0x7486c0)] get { return m_hp; }
        [Rva(0x74cf40)] set { SetHpInternal(value,false,false,false); }
    }
    public FP es
    {
        [Rva(0x7473b0)] get { return m_es; }
        [Rva(0x74ce20)] set { SetEsInternal(value); }
    }
    public FP hpRatio
    {
        [Rva(0x7485d0)] get { return MathUtil.Clamp01(hp/maxHp); }
    }
    public FP sp
    {
        [Rva(0x74c0a0)] get { throw new NoImpl(0x74c0a0); }
        [Rva(0x74d5c0)] set { SetSpInternal(value,false); }
    }
    public int maxSp { get; set; }
    public FP spRatio
    {
        [Rva(0x74bd00)] get { return MathUtil.Clamp01(sp / (FP)maxSp); }
    }
    public FP minusHp { get; set; }
    public FP maxMinusHpRatio { get; set; }
    public FP maxMinusHp
    {
        [Rva(0x74aca0)] get { return maxHp*maxMinusHpRatio; }
    }
    public FP[] epArray
    {
        [Rva(0x746c20)] get { return m_epArray; }
    }
    public ElementType minEpType
    {
        [Rva(0x74b010)] get { int r=0;var min=maxEp;for(int i=1;i<6;i++){FP x=m_epArray[i];if(x<min){r=i;min=x;}}return (ElementType)r; }
    }
    public FP minEpRatio
    {
        [Rva(0x74ae40)] get { var type=minEpType;if((int)type==0)return FP.One;return TSMath.Clamp(epArray[Convert.ToInt32(type)]/maxEp,(FP)0,(FP)1); }
    }
    public virtual FP maxEp
    {
        [Rva(0x74aa50)] get { throw new NoImpl(0x74aa50); }
    }
    public FP attackTime
    {
        [Rva(0x745620)] get { return BattleFormula.CalculateAttackInterval(attributes.GetValue(AttributeType.BASE_ATTACK_TIME),attributes.GetValue(AttributeType.ATTACK_SPEED)); }
    }
    public FP maxHp
    {
        [Rva(0x74ab90)] get { throw new NoImpl(0x74ab90); }
    }
    public virtual FP maxEs
    {
        [Rva(0x74aaf0)] get { throw new NoImpl(0x74aaf0); }
    }
    public virtual FP esToShow
    {
        [Rva(0x747330)] get { return m_es; }
    }
    public FP esRatioToShow
    {
        [Rva(0x747110)] get { throw new NoImpl(0x747110); }
    }
    public FP atk
    {
        [Rva(0x7454e0)] get { throw new NoImpl(0x7454e0); }
    }
    public FP def
    {
        [Rva(0x7468d0)] get { throw new NoImpl(0x7468d0); }
    }
    public FP magicResistance
    {
        [Rva(0x74a710)] get { throw new NoImpl(0x74a710); }
    }
    public FP epDamageResistance
    {
        [Rva(0x746dc0)] get { return attributes.GetValue((AttributeType)0x1f); }
    }
    public FP epResistance
    {
        [Rva(0x747070)] get { throw new NoImpl(0x747070); }
    }
    public FP damageHitratePhysical
    {
        [Rva(0x7466f0)] get { throw new NoImpl(0x7466f0); }
    }
    public FP damageHitrateMagical
    {
        [Rva(0x746650)] get { throw new NoImpl(0x746650); }
    }
    public int cost
    {
        [Rva(0x746530)] get { return attributes.GetValueRoundToInt(AttributeType.COST); }
    }
    public virtual int blockCnt
    {
        [Rva(0x745990)] get { return attributes.GetValueRoundToInt(AttributeType.BLOCK_CNT); }
    }
    public float moveSpeed
    {
        [Rva(0x74b290)] get { throw new NoImpl(0x74b290); }
    }
    public FP attackSpeed
    {
        [Rva(0x745580)] get { throw new NoImpl(0x745580); }
    }
    public FP baseAttackTime
    {
        [Rva(0x745850)] get { throw new NoImpl(0x745850); }
    }
    public FP defPenetrateRatio
    {
        [Rva(0x746830)] get { throw new NoImpl(0x746830); }
    }
    public FP defPenetrateFixed
    {
        [Rva(0x746790)] get { throw new NoImpl(0x746790); }
    }
    public FP magicResistPenetrate
    {
        [Rva(0x74a670)] get { throw new NoImpl(0x74a670); }
    }
    public FP magicResistPenetrateFixed
    {
        [Rva(0x74a5d0)] get { throw new NoImpl(0x74a5d0); }
    }
    public FP oneMinusStatusResistance
    {
        [Rva(0x74b710)] get { throw new NoImpl(0x74b710); }
    }
    public FP sumUpHpRecoveryPerSec
    {
        [Rva(0x74c310)] get { return attributes.GetValue(AttributeType.HP_RECOVERY_PER_SEC) + maxHp * attributes.GetValue(AttributeType.HP_RECOVERY_PER_SEC_BY_MAX_HP_RATIO); }
    }
    public FP spRecoveryPerSec
    {
        [Rva(0x74bf40)] get { var sp=attributes.GetValue(AttributeType.SP_RECOVERY_PER_SEC); var ratio=attributes.GetValue(AttributeType.SP_RECOVER_RATIO); return ratio*sp; }
    }
    public FP sumUpEpRecoveryPerSec
    {
        [Rva(0x74c270)] get { throw new NoImpl(0x74c270); }
    }
    public FP abilityRangeForwardExtend
    {
        [Rva(0x7451b0)] get { throw new NoImpl(0x7451b0); }
    }
    public int tauntLevel
    {
        [Rva(0x74c430)] get { return attributes.GetValueRoundToInt(AttributeType.TAUNT_LEVEL); }
    }
    public int baseForceLevel
    {
        [Rva(0x7458f0)] get { return attributes.GetValueRoundToInt(AttributeType.BASE_FORCE_LEVEL); }
    }
    public int massLevel
    {
        [Rva(0x74a830)] get { throw new NoImpl(0x74a830); }
    }
    public FP epBreakRecoverSpeed
    {
        [Rva(0x746ca0)] get { return attributes.GetValue((AttributeType)0x23); }
    }
    public FP slowDown
    {
        [Rva(0x74bb40)] get { throw new NoImpl(0x74bb40); }
    }
    public FP animSlowDown
    {
        [Rva(0x745460)] get { return BattleUtil.GetConvertedAnimSlowDown(slowDown); }
    }
    public bool isStunned
    {
        [Rva(0x74a1f0)] get { return attributes.GetAbnormalFlag(AbnormalFlag.STUNNED)||attributes.GetAbnormalFlag(AbnormalFlag.STUNNED_NO_AMPLIFY_DAMAGE); }
    }
    public bool isCold
    {
        [Rva(0x748f30)] get { throw new NoImpl(0x748f30); }
    }
    public bool isFrozen
    {
        [Rva(0x749340)] get { return attributes.GetAbnormalFlag(AbnormalFlag.FROZEN); }
    }
    public bool isDoze
    {
        [Rva(0x749140)] get { return attributes.GetAbnormalFlag(AbnormalFlag.DOZE); }
    }
    public bool isLevitate
    {
        [Rva(0x7498b0)] get { return attributes.GetAbnormalFlag(AbnormalFlag.LEVITATE); }
    }
    public bool isGroundBound
    {
        [Rva(0x7493e0)] get { return attributes.GetAbnormalFlag(AbnormalFlag.GROUND_BOUND); }
    }
    public bool isActuallyGroundBound
    {
        [Rva(0x748a60)] get { return isGroundBound && (!isLevitate || m_levitatePresentSeq < m_groundBoundPresentSeq); }
    }
    public bool isActuallyLevitate
    {
        [Rva(0x748b10)] get { return isLevitate && (!isGroundBound || m_groundBoundPresentSeq < m_levitatePresentSeq); }
    }
    public bool isUnmovable
    {
        [Rva(0x74a510)] get { throw new NoImpl(0x74a510); }
    }
    public bool isSleeping
    {
        [Rva(0x74a0e0)] get { throw new NoImpl(0x74a0e0); }
    }
    public bool isIsolate
    {
        [Rva(0x749810)] get { throw new NoImpl(0x749810); }
    }
    public bool spRecoverStopped
    {
        [Rva(0x74bea0)] get { return attributes.GetAbnormalFlag((AbnormalFlag)1); }
    }
    public bool spModifyStopped
    {
        [Rva(0x74bc60)] get { throw new NoImpl(0x74bc60); }
    }
    public bool isMotionTargetFree
    {
        [Rva(0x749a40)] get { return isMotionTargetFreeWithImmuneFlag((AbnormalFlag)0x2e,(AbnormalCombo)4); }
    }
    public FP spRecoverRatio
    {
        [Rva(0x74be00)] get { throw new NoImpl(0x74be00); }
    }
    public bool isTargetFree
    {
        [Rva(0x74a330)] get { return !m_isLocated || isDisappeared || isTargetFreeWithImmuneFlag(AbnormalFlag.E_NUM,AbnormalCombo.E_NUM); }
    }
    public bool isFeared
    {
        [Rva(0x749280)] get { return attributes.GetAbnormalFlag(AbnormalFlag.FEARED)||attributes.GetAbnormalFlag(AbnormalFlag.FEARED_PRIVATE); }
    }
    public bool isPalsy
    {
        [Rva(0x749cb0)] get { return attributes.GetAbnormalFlag((AbnormalFlag)39); }
    }
    public bool isPalsying
    {
        [Rva(0x749d50)] get { return attributes.GetAbnormalFlag(AbnormalFlag.PALSYING); }
    }
    public bool isAttracted
    {
        [Rva(0x748ce0)] get { return attributes.GetAbnormalFlag(AbnormalFlag.ATTRACTED); }
    }
    public virtual FP initHp
    {
        [Rva(0x748970)] get { throw new NoImpl(0x748970); }
    }
    public bool isBlockFree
    {
        [Rva(0x748d80)] get { return attributes.GetAbnormalFlag(AbnormalFlag.BLOCK_FREE)||attributes.GetAbnormalFlag(AbnormalFlag.FEARED)||attributes.GetAbnormalFlag(AbnormalFlag.ATTRACTED)||isDisappeared; }
    }
    public virtual bool isHidden
    {
        [Rva(0x749610)] get { return attributes.GetAbnormalFlag(AbnormalFlag.HIDDEN) || attributes.GetAbnormalFlag(AbnormalFlag.INVINCIBLE); }
    }
    public virtual bool isHiddenToAlly
    {
        [Rva(0x749520)] get { return attributes.GetAbnormalFlag(AbnormalFlag.HIDDEN) || (!attributes.GetAbnormalFlag(AbnormalFlag.DOZE) && attributes.GetAbnormalFlag(AbnormalFlag.INVINCIBLE)); }
    }
    public bool isInvincible
    {
        [Rva(0x749760)] get { return attributes.GetAbnormalFlag(AbnormalFlag.INVINCIBLE) || isDisappeared; }
    }
    public bool isUndeadable
    {
        [Rva(0x74a470)] get { return attributes.GetAbnormalFlag((AbnormalFlag)6); }
    }
    public bool isHealFree
    {
        [Rva(0x749480)] get { return attributes.GetAbnormalFlag((AbnormalFlag)7); }
    }
    public bool isAllyTargetFree
    {
        [Rva(0x748c40)] get { return attributes.GetAbnormalFlag((AbnormalFlag)15); }
    }
    public bool isEPFreeAll
    {
        [Rva(0x7491e0)] get { return attributes.GetAbnormalFlag((AbnormalFlag)21); }
    }
    public bool isUnbalanceImmune
    {
        [Rva(0x74a3d0)] get { return attributes.GetAbnormalFlag((AbnormalFlag)8); }
    }
    public bool isDisarmed
    {
        [Rva(0x749050)] get { throw new NoImpl(0x749050); }
    }
    public bool isSilenced
    {
        [Rva(0x749f00)] get { return attributes.GetAbnormalFlag((AbnormalFlag)0xc); }
    }
    public bool isSkillActivatable
    {
        [Rva(0x74a040)] get { return !attributes.GetAbnormalFlag(AbnormalFlag.SKILL_NOT_ACTIVATABLE); }
    }
    public bool isSkillActivatableInAbnormal
    {
        [Rva(0x749fa0)] get { return attributes.GetAbnormalFlag((AbnormalFlag)34); }
    }
    public bool isSilencedOrStunned
    {
        [Rva(0x749df0)] get
        {
            return attributes.GetAbnormalFlag(AbnormalFlag.SILENCED) || isStunned;
        }
    }
    public bool inAbnormalState
    {
        [Rva(0x748860)] get
        {
            return isSilencedOrStunned || isFrozen || isLevitate || isDoze;
        }
    }
    public bool inAbnormalStateButNotDoze
    {
        [Rva(0x7487c0)] get
        {
            return isSilencedOrStunned || isFrozen || isLevitate;
        }
    }
    public bool isCamouflage
    {
        [Rva(0x748e70)] get { return attributes.GetAbnormalFlag(AbnormalFlag.CAMOUFLAGE) && !attributes.CheckAbnormalImmune(AbnormalFlag.INVISIBLE); }
    }
    public int maxDeployCnt
    {
        [Rva(0x74a8d0)] get { throw new NoImpl(0x74a8d0); }
    }
    public int maxDeployStackCnt
    {
        [Rva(0x74a990)] get { throw new NoImpl(0x74a990); }
    }
    public bool isDialogTarget
    {
        [Rva(0x748fd0)] get { return m_isDialogTarget; }
        [Rva(0x74d0a0)] set { m_isDialogTarget = value; }
    }
    public abstract bool AsValidIBlocker(out IBlocker iBlocker);
    [Rva(0x7370f0)] public FP GetAbnormalResistance(AbnormalFlag abnormalFlag) { return attributes.GetAbnormalResistance(abnormalFlag); }
    [Rva(0x7396f0)] public bool IsStillTargetFreeWithImmuneFlag(AbnormalFlag immuneFlag, AbnormalCombo immuneCombo) { return !m_isLocated || isDisappeared || isTargetFreeWithImmuneFlag(immuneFlag,immuneCombo); }
    [Rva(0x74ca80)] public bool isTargetFreeWithImmuneFlag(AbnormalFlag immuneFlag, AbnormalCombo immuneCombo) { return attributes.GetAbnormalFlagWithImmune(AbnormalFlag.TARGET_FREE,immuneFlag,immuneCombo) || attributes.GetAbnormalFlagWithImmune(AbnormalFlag.INVINCIBLE,immuneFlag,immuneCombo) || attributes.GetAbnormalFlagWithImmune(AbnormalFlag.INVISIBLE,immuneFlag,immuneCombo) || attributes.GetAbnormalFlagWithImmune(AbnormalFlag.TOWER_TARGET_FREE,immuneFlag,immuneCombo); }
    [Rva(0x74c820)] public virtual bool isStillMotionTargetFreeWithImmuneFlag(AbnormalFlag immuneFlag, AbnormalCombo immuneCombo, MotionMode sourceMotionMode) { return isMotionTargetFreeWithImmuneFlag(immuneFlag,immuneCombo) && changeableMotionMode!=sourceMotionMode; }
    [Rva(0x74c750)] public bool isMotionTargetFreeWithImmuneFlag(AbnormalFlag immuneFlag, AbnormalCombo immuneCombo) { return attributes.GetAbnormalFlagWithImmune(AbnormalFlag.MOTION_TARGET_FREE,immuneFlag,immuneCombo); }
    [Rva(0x7362b0)] public void FaceToDirection(bool force, bool idle) { FaceTo(SharedConsts.FOUR_WAYS[(int)m_direction],force,idle); }
    [Rva(0x736450)] public void FaceToFront(bool force, bool idle) { FaceTo(SharedConsts.FOUR_WAYS[(int)faceLOrR]*0.5f+SharedConsts.FOUR_WAYS[2],force,idle); }
    [Rva(0x7360d0)] public void FaceToBack(bool force, bool idle) { var w = SharedConsts.FOUR_WAYS; var a = w[(int)faceLOrR] * 0.5f; var u = w[0]; FaceTo(new Vector2(a.x + u.x, a.y + u.y), force, idle); }
    [Rva(0x736750)] public void FaceTo(Vector2 direction, bool force, bool idle) { bool canTurn=!isFixedRotation && canMove; if(force || canTurn){var old=m_faceTo; m_faceTo=direction; OnFaceChanged(direction,old,force,idle);} }
    [Rva(0x736630)] public void FaceToTarget(Vector2 targetMapPos, bool force, bool idle) { var diff=targetMapPos-mapPosition;if(0.040000003f < diff.y*diff.y+diff.x*diff.x)FaceTo(diff,force,idle); }
    [Rva(0x73fe50)] public bool SetBodyDirection(Vector2 direction, bool force) { return SetBodyDirection(MapUtil.ParseDirection(direction,0f),force); }
    [Rva(0x73ff40)] public bool SetBodyDirection(SharedConsts.Direction direction, bool force) { if(!force && direction==this.direction)return false; MapUtil.FaceTo2d(bodyTransform,SharedConsts.FOUR_WAYS[(int)direction]); if(directionTransform!=null) MapUtil.FaceTo2d(directionTransform,SharedConsts.FOUR_WAYS[(int)direction]); if(m_direction!=direction){buffContainer.OnBeforeDirectionChange();m_direction=direction;buffContainer.OnDirectionChanged();} OnDirectionChanged();return true; }
    [Rva(0x73fd70)] public virtual void SetBodyAndFaceDirection(Vector2 direction, bool force) { SetBodyDirection(direction,force);FaceTo(direction,force,false); }
    public abstract void SetGraphicHolderHeightOffset(FP heightOffset, FP duration, string audioSignalOnStop, bool useGlobalPos);
    [Rva(0x737fe0)] public virtual EffectReplacePair[] GetEffectReplacePairs() { return null; }
    [Rva(0x738260)] public virtual MountPoint GetMountPoint(MountPointType mountPoint) { switch(mountPoint){case MountPointType.FOOT:return footMountPoint;case MountPointType.HIT:return hitMountPoint;case MountPointType.MUZZLE:return muzzleMountPoint;case MountPointType.HEAD:return headMountPoint;case MountPointType.UI:return uiMountPoint;case MountPointType.GROUND:return new MountPoint(this,transform);default:throw new ArgumentOutOfRangeException("Invalid MountPointType: "+mountPoint.ToString());} }
    [Rva(0x738050)] public virtual MountPoint GetMountPointForEffect(MountPointType mountPoint) { switch((int)mountPoint){case 0:return footMountPoint;case 1:return hitMountPoint;case 2:return muzzleMountPoint;case 3:return headMountPoint;case 4:return uiMountPoint;case 7:return new MountPoint(this,transform);default:throw new ArgumentOutOfRangeException(string.Concat("Invalid MountPointType: ",mountPoint.ToString()));} }
    [Rva(0x732b50)] public Buff AddBuff(BuffConfig config, Entity source, Ability ability, Blackboard extraBlackboard, Blackboard extraBlackboard2, Projectile sourceProjectile, string customOverrideEffectKey) { return buffContainer.NewBuff(config,source,ability,extraBlackboard,extraBlackboard2,sourceProjectile,customOverrideEffectKey); }
    [Rva(0x732cb0)] public Buff AddBuff(BuffData data, Entity source, Ability ability, Blackboard extraBlackboard, Blackboard extraBlackboard2, Projectile sourceProjectile, string customOverrideEffectKey) { if(!BuffDBUtil.TryGetBuff(data,out var config))throw new GameDataException(string.Concat("[Entity] Buff key ",data.buffKey," is invalid or template key ",data.templateKey," is invalid!"));return AddBuff(config,source,ability,extraBlackboard,extraBlackboard2,sourceProjectile,customOverrideEffectKey); }
    [Rva(0x733280)] public uint[] AddBuffs(IList<BuffData> data, Entity source, Ability ability, Blackboard extraBlackboard, Blackboard extraBlackboard2, Projectile sourceProjectile) { var ids=new uint[data.Count];for(int i=0;i<data.Count;i++){var b=AddBuff(data[i],source,ability,extraBlackboard,extraBlackboard2,sourceProjectile,null);if(b!=null)ids[i]=b.instanceUid;}return ids; }
    [Rva(0x732f20)] public void AddBuffsToIdList(IList<uint> idList, IList<BuffData> data, Entity source, Ability ability, Blackboard extraBlackboard, Blackboard extraBlackboard2, Projectile sourceProjectile) { int n=data==null?0:data.Count;if(idList==null){for(int i=0;i<n;i++)AddBuff(data[i],source,ability,extraBlackboard,extraBlackboard2,null,null);}else{for(int i=0;i<n;i++){var b=AddBuff(data[i],source,ability,extraBlackboard,extraBlackboard2,sourceProjectile,null);if(b!=null)idList.Add(b.instanceUid);}} }
    [Rva(0x732270)] public Buff AddBuffById(string key, Entity source, Ability ability, Blackboard extraBlackboard) { if(!BuffDBUtil.TryGetBuff(key,out var config,null))throw new ArgumentException("[Entity] Buff key "+key+" is invalid!");return AddBuff(config,source,ability,extraBlackboard,null,null,null); }
    [Rva(0x73f1d0)] public bool RemoveBuff(uint instanceUid) { return buffContainer.RemoveBuff(instanceUid); }
    [Rva(0x73f5c0)] public void RemoveBuffs(IList<uint> instanceUids) { buffContainer.RemoveBuffs(instanceUids); }
    [Rva(0x73f360)] public void RemoveBuffs(IList<ObjectPtr<Buff>> buffs) { int n=buffs==null?0:buffs.Count;for(int i=0;i<n;i++)if(buffs[i].isValid)buffContainer.RemoveBuff(buffs[i].Lock().instanceUid); }
    [Rva(0x73f670)] public void RemoveBuffs(string buffKey, bool decCntIfStack, bool updateOverrideMap, int decCnt, Buff excludedBuff) { if(decCntIfStack)buffContainer.DecStackCntBuffsOrMarkFinish(buffKey,updateOverrideMap,decCnt,excludedBuff);else buffContainer.RemoveBuffs(buffKey,excludedBuff); }
    [Rva(0x73f790)] public void RemoveOneBuffByKey(string buffKey, bool checkBuffFinished) { throw new NoImpl(0x73f790); }
    [Rva(0x73f280)] public void RemoveBuffsByBuffSource(Entity entity, string buffKey, bool alsoClearNullSource) { buffContainer.RemoveBuffsByBuffSource(entity,buffKey,alsoClearNullSource); }
    [Rva(0x73efa0)] public void RemoveAllStatusResistableBuffs() { buffContainer.RemoveAllStatusResistableBuffs(); }
    [Rva(0x73eef0)] public void RemoveAllBuffsWithCertainAbnormalFlag(AbnormalFlag abnormalFlag) { buffContainer.RemoveAllBuffsWithCertainAbnormalFlag(abnormalFlag); }
    [Rva(0x73ee40)] public void RemoveAllBuffsWithCertainAbnormalCombo(AbnormalCombo abnormalCombo) { throw new NoImpl(0x73ee40); }
    [Rva(0x736fa0)] public void ForceRefreshFinishedBuffs() { buffContainer.ForceRefreshFinishedBuffs(); }
    [Rva(0x7376a0)] public Buff GetBuffByUid(uint instanceUid) { throw new NoImpl(0x7376a0); }
    [Rva(0x734850)] public bool CheckTriggerableBuffByKeys(string[] buffKeys, Buff excludedBuff) { return buffContainer.CheckTriggerableBuffByKeys(buffKeys,excludedBuff); }
    [Rva(0x741e50)] public bool TriggerBuffByKeys(string[] buffKeys, Buff excludedBuff, bool force) { return buffContainer.TriggerBuffByKeys(buffKeys,excludedBuff,force); }
    [Rva(0x741d70)] public bool TriggerAllBuffsByKeys(string[] buffKeys, Buff excludedBuff, bool force) { return buffContainer.TriggerAllBuffsByKeys(buffKeys,excludedBuff,force); }
    [Rva(0x735170)] public bool ContainsBuff(string buffKey) { return buffContainer.ContainsBuff(buffKey); }
    [Rva(0x7350a0)] public bool ContainsBuffFromCertainSource(string buffKey, Entity source) { return buffContainer.ContainsBuffFromCertainSource(buffKey,source); }
    [Rva(0x734fd0)] public bool ContainsBuffFromCertainCardUid(string buffKey, uint cardUid) { throw new NoImpl(0x734fd0); }
    [Rva(0x735340)] public bool ContainsStatusResistableBuff() { return buffContainer.ContainsStatusResistableBuff(); }
    [Rva(0x7352b0)] public bool ContainsResistableAbnormalFlagsBuff() { throw new NoImpl(0x7352b0); }
    [Rva(0x735220)] public bool ContainsIrresistibleAbnormalFlagsBuff() { return buffContainer.ContainsIrresistibleAbnormalFlagsBuff(); }
    [Rva(0x737bc0)] public int GetBuffStackCount(string buffKey) { buffContainer.TryGetFirstBuffStackCount(buffKey,out var n); return n; }
    [Rva(0x737ae0)] public int GetBuffStackCountFromCertainSource(string buffKey, Entity source) { buffContainer.TryGetFirstBuffStackCountFromCertainSource(buffKey,source,out int n);return n; }
    [Rva(0x737c80)] public int GetBuffValidStackCountFromCertainSource(string buffKey, Entity source) { buffContainer.TryGetFirstBuffValidStackCountFromCertainSource(buffKey,source,out int n);return n; }
    [Rva(0x737920)] public int GetBuffCountByKeyFromAllBuffs(string buffKey) { buffContainer.TryGetBuffCountByKeyFromAllBuffs(buffKey,out int n);return n; }
    [Rva(0x737840)] public int GetBuffCountByKeyFromAllBuffsWithCertainSource(string buffKey, Entity source) { buffContainer.TryGetBuffCountByKeyFromAllBuffsWithCertainSource(buffKey,source,out int n);return n; }
    [Rva(0x737750)] public int GetBuffCountByBlackboardFromAll(string buffKey, string blackboardKey, int blackboardValue) { throw new NoImpl(0x737750); }
    [Rva(0x742210)] public bool TryGetBuffBlackboardValueByBuffKey(string buffKey, string blackboardKey, bool getMax, out FP result) { throw new NoImpl(0x742210); }
    [Rva(0x737d60)] public int GetBuffValidStackCount(string buffKey) { buffContainer.TryGetFirstBuffValidStackCount(buffKey,out int n);return n; }
    [Rva(0x737ef0)] public FP GetBuffValueMultiplierByKeyFromAllBuffs(string buffKey, string blackboardKey, out int cnt, Func<FP, FP> getResultFromBlackboardValue) { return buffContainer.GetBuffValueMultiplierByKeyFromAllBuffs(buffKey,blackboardKey,out cnt,getResultFromBlackboardValue); }
    [Rva(0x737e20)] public FP GetBuffValueAccumulateByKeyFromAllBuffs(string buffKey, string blackboardKey) { throw new NoImpl(0x737e20); }
    [Rva(0x73faf0)] public void ResetAllBuffsTriggerTimer() { throw new NoImpl(0x73faf0); }
    [Rva(0x741b30)] public void Suicide(bool noSource, bool skipReborn) { if (!alive) return; m_isSuicide = true; SetHpInternal((FP)0, true, noSource, skipReborn); }
    [Rva(0x736e50)] public void FinishWithNoReason() { FinishMe((FinishReason)7); }
    [Rva(0x736ef0)] public virtual void FinishWithReachExit(bool switchState) { FinishMe((FinishReason)1); }
    [Rva(0x7417f0)] public void ShowDebugLog(string message, Color? messageColor, bool log) { throw new NoImpl(0x7417f0); }
    [Rva(0x7418b0)] public void ShowMessage(string message, Color? messageColor, bool log) { throw new NoImpl(0x7418b0); }
    [Rva(0x7379e0)] public Torappu.Battle.Effects.Effect GetBuffEffect(string effect) { return m_buffEffects.TryGetValue(effect, out var holder) && holder.refCounter > 0 ? holder.effect.Lock() : null; }
    [Rva(0x738580)] public void HoldEffect(Torappu.Battle.Effects.Effect effect) { effect.transform.parentInternal=effectTransform;m_holdEffects.Add(effect); }
    [Rva(0x73f860)] public void RepinGroundPlaneEffects(float height) { throw new NoImpl(0x73f860); }
    [Rva(0x738470)] public void HoldColorModifier(Torappu.Battle.Effects.ColorModifier changer) { if (m_colorModifiers.Contains(changer)) return; m_colorModifiers.Add(changer); UpdateBodyColor(); }
    [Rva(0x73ed60)] public void ReleaseColorModifier(Torappu.Battle.Effects.ColorModifier changer) { throw new NoImpl(0x73ed60); }
    [Rva(0x737470)] public Color GetBodyColor() { var result=defaultBodyColor; for(int i=0;i<m_colorModifiers.Count;i++){var mod=m_colorModifiers[i]; if((bool)mod) result=result*m_colorModifiers[i].color;} return result; }
    [Rva(0x735ff0)] public void EnsureMinSp(FP sp) { if(MathUtil.GT(sp,this.sp))this.sp=sp; }
    [Rva(0x742070)] public bool TryFindFirstAttachedAbility(string searchName, out Ability result, bool requireActive) { int n=m_abilities.count;for(int i=0;i<n;i++){var a=m_abilities[i];if(string.Equals(a.searchName,searchName) && (!requireActive || a.isActiveAndEnabled)){result=a;return true;}}result=null;return false; }
    [Rva(0x739680)] public virtual bool IsStayStill() { return false; }
    [Rva(0x741f30)] public Ability TryFindFirstAttachedAbility(string searchName) { int n = m_abilities.count; for (int i = 0; i < n; i++) if (string.Equals(m_abilities[i].searchName, searchName)) return m_abilities[i]; return null; }
    public T TryFindFirstAttachedAbility<T>(string searchName) where T : Ability { int n = m_abilities.count; for (int i = 0; i < n; i++) if (m_abilities[i] is T a && (string.IsNullOrEmpty(searchName) || string.Equals(a.searchName, searchName))) return a; return null; }
    [Rva(0x7369f0)] public int FindAttachedAbilities(string searchName, List<Ability> result) { throw new NoImpl(0x7369f0); }
    [Rva(0x7371a0)] public int GetAllAttachedAbilities(List<Ability> result) { throw new NoImpl(0x7371a0); }
    [Rva(0x734120)] public virtual void ChangePathMotionMode(MotionMode mode) { pathMotionMode=mode;changeableMotionMode=pathMotionMode; }
    [Rva(0x734090)] public virtual void ChangeMotionMode(MotionMode mode) { changeableMotionMode=mode; }
    [Rva(0x73fb80)] public virtual void ResetMotionMode() { { changeableMotionMode = pathMotionMode; } }
    [Rva(0x741c50)] public virtual void SwitchSide(SideType side) { throw new NoImpl(0x741c50); }
    [Rva(0x740860)] public void SetHpDirectly(FP value) { throw new NoImpl(0x740860); }
    public abstract bool CheckHasFilterTag(string tag);
    [Rva(0x734710)] public bool CheckOneOfFilterTags(IList<string> tags) { throw new NoImpl(0x734710); }
    [Rva(0x7341d0)] public bool CheckAllOfFilterTags(IList<string> tags) { throw new NoImpl(0x7341d0); }
    [Rva(0x734580)] public bool CheckOneOfFilterBuffs(IList<string> buffs) { for (int i = 0, n = buffs?.Count ?? 0; i < n; i++) if (buffContainer.ContainsBuff(buffs[i])) return true; return false; }
    [Rva(0x7343c0)] public bool CheckOneOfFilterBuffsFromCertainSource(IList<string> buffs, Entity source) { for(int i=0,n=CollectionExtensions.SafeCount(buffs);i<n;i++)if(buffContainer.ContainsBuffFromCertainSource(buffs[i],source))return true;return false; }
    [Rva(0x742ba0)] public void UpdateSpData(SpData spData, bool onlyUpdateSpCost) { throw new NoImpl(0x742ba0); }
    [Rva(0x742ae0)] public virtual void UpdateBodyColor() { color=GetBodyColor(); }
    [Rva(0x737030)] public IList<IAbilityAttachment> GetAbilityAttachments(Ability.FamilyGroup group) { return m_abilityAttachments[(int)group]; }
    [Rva(0x73e940)] public void RegisterAbilityAttachment(IAbilityAttachment addition, int mask) { if(mask==0)return;_ClearAbilityAttachment(addition,mask);for(int i=0;i<m_abilityAttachments.Length;i++)if(Misc.IndexBelongToBinaryMask(i,mask))m_abilityAttachments[i].Add(addition); }
    [Rva(0x742770)] public void UnregisterAbilityAttachment(IAbilityAttachment addition) { throw new NoImpl(0x742770); }
    [Rva(0x7428f0)] public void UnregisterAbilityAttachment(IAbilityAttachment addition, int mask)
    {
        _ClearAbilityAttachment(addition, mask);
    }
    [Rva(0x742e20)] public void _ClearAbilityAttachment(IAbilityAttachment addition) { throw new NoImpl(0x742e20); }
    [Rva(0x742cf0)] public void _ClearAbilityAttachment(IAbilityAttachment addition, int mask) { for(int i=0;i<m_abilityAttachments.Length;i++){if(Misc.IndexBelongToBinaryMask(i,mask))m_abilityAttachments[i].Remove(addition);} }
    public abstract float PlayAnimation(string animKey, bool forceFromStart, float speed, bool forcePlay);
    public abstract void UpdateAnimPlaybackSpeed(float speed);
    public abstract bool GetAnimationTime(string animKey, out float time);
    public abstract bool GetAnimationTime(string animKey, out float time, out float speed);
    [Rva(0x7424c0)] public virtual bool TryHookEffect(string originEffectKey, out string newEffectKey) { newEffectKey=null;return false; }
    [Rva(0x742650)] public virtual bool TryIgnoreEffect(string originEffectKey) { return false; }
    [Rva(0x7423f0)] public virtual bool TryHookAudio(string signal, string subSingnal, out string newSignal, out string newSubsignal) { newSignal=null;newSubsignal=null;return false; }
    [Rva(0x742570)] public virtual bool TryHookProjectile(string originProjectile, out string graphicProjectileKey, out string logicProjectile, out MountPointType muzzlePoint) { graphicProjectileKey=null;logicProjectile=null;muzzlePoint=MountPointType.MUZZLE;return false; }
    [Rva(0x744b30)] public Entity() { throw new NoImpl(0x744b30); }
    [Rva(0x7387d0)] public void Init(AttributesData attributesData, SideType side, PlayerSide playerSide, MotionMode motionMode, Vector2 pos, float height) { throw new NoImpl(0x7387d0); }
    [Rva(0x738910)] public void Init(AttributesData attributesData, SideType side, PlayerSide playerSide, MotionMode motionMode, Vector2 pos, float height, SpData spData)
    { throw new NoImpl(0x738910); }
    [Rva(0x740c40)] public virtual bool SetHpInternal(FP value, bool force, bool noSource, bool skipReborn) { if(!alive && !force)return false;Buff consumer=null;bool hasMinus=!MathUtil.Equals(maxMinusHp,(FP)0),cancelled=false;if(MathUtil.LE(value,(FP)0) && buffContainer!=null){var mod=Modifier.NewTrySetHpZero(value-m_hp,this,playerSide);if(hasMinus){minusHp=MathUtil.GT(m_hp,(FP)1)?mod.value-m_hp:minusHp+mod.value;if(minusHp>=maxMinusHp)buffContainer.OnBeforeTrySetHpZero(ref mod,out consumer);}else{buffContainer.OnBeforeTrySetHpZero(ref mod,out consumer);cancelled=mod.isCancelled;if(cancelled && !force)value=m_hp+mod.realDelta;}}if(hasMinus){if(MathUtil.GT(value,m_hp)){FP inc=value-m_hp;value=TSMath.Max((FP)0,inc-minusHp)+m_hp;minusHp=TSMath.Max((FP)0,minusHp-inc);}minusHp=TSMath.Clamp(minusHp,(FP)0,!force && isUndeadable?maxMinusHp-(FP)1:maxMinusHp);}FP min=(FP)(!force && (isUndeadable || hasMinus || cancelled)?1:0);m_hp=TSMath.Clamp(value,min,maxHp);if(MathUtil.Equals(hpRatio,(FP)1))buffContainer.OnOwnerHpFull();if(MathUtil.LE(m_hp,(FP)0) || (hasMinus && minusHp>=maxMinusHp)){m_hp=(FP)0;OnHpZero(noSource,skipReborn);}if(unfinished && consumer!=null)buffContainer.OnPostTrySetHpZero(consumer);return true; }
    [Rva(0x740a80)] public bool SetHpInternalDirectly(FP value) { throw new NoImpl(0x740a80); }
    [Rva(0x740620)] public virtual bool SetEsInternal(FP value) { if(!alive)return false;m_es=TSMath.Clamp(value,(FP)0,maxEs);if(MathUtil.GT(m_es,FP.Zero))buffContainer.OnEsOverZero();return true; }
    [Rva(0x741600)] public virtual bool SetSpInternal(FP value, bool force)
    { throw new NoImpl(0x741600); }
    [Rva(0x73fc10)] public virtual bool SetAllEpInternal(FP value, bool force) { if(!alive && !force)return false;for(int i=1;i<6;i++)SetEpInternal(value,force,(ElementType)Convert.ToInt32(i));return true; }
    [Rva(0x7402e0)] public virtual bool SetEpInternal(FP value, bool force, ElementType curType) { if((!alive&&!force) || (int)curType==6)return false;if(MathUtil.LE(value,FP.Zero) && buffContainer!=null)buffContainer.OnBeforeTrySetEpZero();var v=TSMath.Clamp(value,FP.Zero,maxEp);m_epArray[(int)curType]=v;if(MathUtil.LE(v,FP.Zero)){m_epArray[(int)curType]=FP.Zero;m_epController.OnElementBreak(curType);}return true; }
    [Rva(0x735c00)] public bool DoSetSpInternal(FP value, bool force) { throw new NoImpl(0x735c00); }
    public abstract StateMachine ConstructStateMachine();
    [Rva(0x736ba0)] public virtual void FinishMe(FinishReason reason) { if(!unfinished)return; finishReason=reason; m_stateMachine.Stop();m_isDialogTarget=false;OnFinish(reason);BattleController.instance.gameMode.DestroyEntity(this,reason); }
    [Rva(0x73e820)] public void RecycleSelfImmediately() { DestroyMe(); }
    [Rva(0x73e8a0)] public void RecycleSelfWithDelay() { DestroyMe(delayToRecycle); }
    [Rva(0x732400)] public void AddBuffEffect(Buff buff) { string key=buff.effectKey;var source=buff.source;if(string.IsNullOrEmpty(key) || buff.isFinished)return;if(!m_buffEffects.TryGetValue(key,out var holder) || !holder.effect.isValid){Vector2 dir=faceVector;if(buff.enableInitDirectionFromSource){var src=buff.source;var dst=buff.owner;dir=src!=null && dst!=null ? (dst.mapPosition.x>src.mapPosition.x?Vector2.right:Vector2.left) : Vector2.right;}var fx=BattleController.instance.CreateEffect(key,this,source,(Vector3)dir,1f);if(fx==null)return;if(holder==null){holder=new BuffEffectHolder(fx);m_buffEffects.Add(key,holder);}else holder.Reset(fx);fx.transform.parentInternal=effectTransform;m_holdEffects.Add(fx);if(!string.IsNullOrEmpty(buff.audioSignal))BattleController.PlayAudioAtPos("ON_BUFF_SHOW_EFFECT",buff.audioSignal,worldPosition,null);}holder.refCounter++; }
    [Rva(0x743260)] public Vector2 _GetInitDirection(Buff buff) { throw new NoImpl(0x743260); }
    [Rva(0x73f030)] public void RemoveBuffEffect(string effectKey, bool immediatelyFinishEffect) { if(string.IsNullOrEmpty(effectKey) || !m_buffEffects.TryGetValue(effectKey,out var holder))return;if(holder.effect.isValid){if(--holder.refCounter!=0)return;holder.effect.Lock().FinishMe(immediatelyFinishEffect);}m_buffEffects.Remove(effectKey); }
    [Rva(0x734920)] public virtual void ClearAbilities() { if(m_abilities.count<1) return; for(int i=m_abilities.count-1;i>=0;i=Math.Min(i-1,m_abilities.count-1)) m_abilities[i].Detach(); m_abilities.Clear(); m_abilitiesDirtyFlag=true; }
    [Rva(0x734b10)] public void ClearHoldEffects() { s_effects.Clear();s_effects.AddRange(m_holdEffects);foreach(var ptr in s_effects){if(ptr.isValid)ptr.Lock().FinishMe(true);} s_effects.Clear();m_holdEffects.Clear();m_buffEffects.Clear();m_colorModifiers.Clear(); }
    [Rva(0x743100)] public void _EnsureMaxHpNotZero(AttributesData attributesData) { throw new NoImpl(0x743100); }
    [Rva(0x7445d0)] public void _UpdateHpRecovery(FP deltaTime) { if(!m_hpRecoverTimer.isValid)return; m_hpRecoverTimer.Update(deltaTime); while(m_hpRecoverTimer.isValid && m_hpRecoverTimer.Next()) hp=m_hp+(FP)1f; }
    [Rva(0x744380)] public void _UpdateEpRecovery(FP deltaTime) { if(!m_epRecoverTimer.isValid)return; m_epRecoverTimer.Update(deltaTime); while(m_epRecoverTimer.Next()){for(int i=1;i<(int)ElementType.E_NUM;i++)SetEpInternal(epArray[i]+(FP)1f,false,(ElementType)i);} }
    [Rva(0x743410)] public void _InternalOnly_AttachAbility(Ability ability) { m_abilities.Add(ability);m_abilitiesDirtyFlag=true; }
    [Rva(0x7434d0)] public void _InternalOnly_DetachAbility(Ability ability) { m_abilities.Remove(ability);m_abilitiesDirtyFlag=true; }
    [Rva(0x73d580)] public override void OnReset() { m_isLocated=false;m_startIniting=false;m_isSuicide=false;m_respawnCnt=0;m_stateMachine.Stop();m_eventPool.Reset();m_abilities.Clear();m_cachedAbilities.Clear();buffContainer.Clear(false);finishReason=FinishReason.NONE;DG.Tweening.DOTween.Kill(this,false);if(attributes!=null){attributes.onAttributeMarkedDirty-=OnAttributeDirty;attributes.onAbnormalFlagDirty-=_OnAbnormalFlagDirty;attributes.onAbnormalComboDirty-=_OnAbnormalComboDirty;}for(int i=0;i<m_abilityAttachments.Length;i++){if(m_abilityAttachments[i]==null)m_abilityAttachments[i]=new List<IAbilityAttachment>();else m_abilityAttachments[i].Clear();}ClearHoldEffects();m_footMountPoint=null;m_hitMountPoint=null;m_muzzleMountPoint=null;m_headMountPoint=null;m_uiMountPoint=null; }
    [Rva(0x73b520)] public override void OnBorn() { m_stateMachine.Start(initState); EmitEvent(Event.ON_BORN); buffContainer.OnOwnerBorn(); }
    [Rva(0x73caa0)] public virtual void OnLocate() { if(m_isLocated)return; m_isLocated=true; for(int i=0;i<m_abilities.count;i++)m_abilities[i].OnOwnerLocated(); EmitEvent(Event.ON_LOCATE); }
    [Rva(0x73c060)] public virtual void OnEsOverZero() { throw new NoImpl(0x73c060); }
    [Rva(0x73c8b0)] public virtual void OnHpZero(bool noSource, bool skipReborn) { buffContainer.OnOwnerBeforeDead();FinishMe((FinishReason)(noSource?8:2)); }
    [Rva(0x73c820)] public void OnHpFull() { throw new NoImpl(0x73c820); }
    [Rva(0x73bfc0)] public virtual void OnEpZero(ElementType elementType) { throw new NoImpl(0x73bfc0); }
    [Rva(0x73c380)] public virtual void OnFinish(FinishReason reason) { var who=BattleController.instance.context.m_source.Peek(); if(IfReasonIsDeath(reason)){if(BattleController.instance.logger!=null){var character=who as Character;if(character!=null)BattleController.instance.logger.LogExtraBattleInfoCharacterKillCount(character.id);if(reason==FinishReason.FALLDOWN)BattleController.instance.logger.LogExtraBattleInfoEnemyDieBecauseOfFallDown(id);} if(who!=null)who.OnTargetKilled(this); EmitEvent(Event.ON_DEATH);} buffContainer.OnOwnerFinish(reason,who);buffContainer.Clear(true);ClearAbilities();ClearHoldEffects();m_epController.OnFinish();EmitEvent(Event.ON_FINISH); }
    [Rva(0x734310)] public bool CheckCanSwitchToDisappearState() { throw new NoImpl(0x734310); }
    [Rva(0x73b1c0)] public override void OnBeforeDisappearChanged(bool newValue) { eventPool.Emit((Event)0x1e,newValue);if(newValue)buffContainer.OnBeforeDisappear();else buffContainer.OnBeforeAppear(); }
    [Rva(0x73bed0)] public override void OnDisappearChanged(bool newValue) { throw new NoImpl(0x73bed0); }
    [Rva(0x73c9f0)] public override void OnInit(float initHeight) { m_hitRangeManager.Reset(); m_hatredOffsetManager?.Reset(); }
    [Rva(0x73d4b0)] public override void OnRecycle() { DG.Tweening.ShortcutExtensions.DOKill(this,false); ClearAbilities(); buffContainer.ClearOnRecycle(); BattleController.instance.UnregisterBObject(this); instanceUid=0; }
    [Rva(0x73bc80)] public void OnCalculateCachedProjectileDamage(Entity target, ref BattleFormula.AttackInfo atkInfo) { buffContainer.OnCalculateCachedProjectileDamage(target,ref atkInfo); }
    [Rva(0x73bd50)] public void OnCalculateDamage(Entity target, ref BattleFormula.AttackInfo atkInfo) { buffContainer.OnCalculateDamage(target,ref atkInfo); }
    [Rva(0x739e50)] public void OnAfterCalculateDamage(Entity target, ref BattleFormula.AttackInfo atkInfo) { buffContainer.OnAfterCalculateDamage(target); }
    [Rva(0x73b3c0)] public void OnBeingCalculateDamage(ref BattleFormula.AttackInfo atkInfo) { buffContainer.OnBeingCalculateDamage(ref atkInfo); }
    [Rva(0x734e60)] public static void ClearStaticVariables() { throw new NoImpl(0x734e60); }
    [Rva(0x7398b0)] public bool IsUnhurtableWithModifier(Modifier modifier) { if(!isInvincible)return false;return !m_isLocated || isDisappeared || isTargetFreeWithImmuneFlag(AbnormalFlag.E_NUM,(AbnormalCombo)0) || !modifier.CheckSharedFlag(0x100); }
    [Rva(0x733590)] public bool ApplyModifier(ref Modifier modifier, bool force) { if(!alive || modifier.isCancelled)return false;var source=modifier.source;if(modifier.CheckSharedFlag(0x80)){if(modifier.CheckSharedFlag(0x8000) && (isDisappeared || IsUnhurtableWithModifier(modifier)))modifier.Cancel(Modifier.CancelReason.NONE);buffContainer.OnApplyingSkippedModifier(ref modifier);}else{buffContainer.OnBeforeApplyingModifier(ref modifier);EmitEvent((Event)8,modifier);BattleController.instance.eventPool.Emit((BattleEvent)12,modifier);if(modifier.isCancelled && (int)modifier.cancelReason==5)return false;if(source!=null){source.buffContainer.OnOutputModifier(ref modifier);source.EmitEvent((Event)11,modifier);if(modifier.isDamage){source.buffContainer.OnOutputDamage(ref modifier);source.EmitEvent((Event)14,modifier);}}_OnApplyingModifier(ref modifier,force);}if(modifier.isCancelled)return false;if(source!=null)source.buffContainer.OnBeforeTargetApplyModifier(ref modifier);if(!BattleController.instance.gameMode.OnEntityApplyModifier(this,ref modifier) || !DoApplyModifier(ref modifier,force))return false;if(!modifier.CheckSharedFlag(0x80))OnAppliedModifier(ref modifier);return true; }
    [Rva(0x743db0)] public void _OnBeforeApplyingModifier(ref Modifier modifier) { throw new NoImpl(0x743db0); }
    [Rva(0x7437f0)] public void _OnApplyingModifier(ref Modifier modifier, bool force) { buffContainer.OnApplyingModifier(ref modifier);EmitEvent((Event)9,modifier);BattleController.instance.eventPool.Emit((BattleEvent)13,modifier);if(modifier.isDamage)OnTakeDamage(ref modifier,force);if(modifier.isHeal){if(!force && attributes.GetAbnormalFlag(AbnormalFlag.HEAL_FREE))modifier.Cancel(Modifier.CancelReason.NONE);EmitEvent((Event)13,modifier);}if(!modifier.isElementDamage)return;if(!force){if(isEPFreeAll)modifier.Cancel(Modifier.CancelReason.NONE);if(IsUnhurtableWithModifier(modifier))modifier.Cancel(Modifier.CancelReason.UNHURTABLE);}buffContainer.OnTakeEPDamage(ref modifier); }
    [Rva(0x73a710)] public void OnApplyingSkippedModifer(ref Modifier modifier) { throw new NoImpl(0x73a710); }
    [Rva(0x73a120)] public void OnAppliedModifier(ref Modifier modifier) { buffContainer.OnAppliedModifier(ref modifier);EmitEvent(Event.ON_APPLIED_MODIFIER,modifier);BattleController.instance.eventPool.Emit(BattleEvent.ON_APPLIED_MODIFIER,modifier); if(modifier.isHeal && !modifier.CheckSharedFlag(1)) BattleController.PlayAudioAtPos("ON_MODIFIER_HEAL",null,worldPosition,null); var source=modifier.source; if(modifier.isDamage && source!=null)source.buffContainer.OnAfterOutputDamage(ref modifier); if(modifier.isHeal && source!=null)source.buffContainer.OnAfterOutputHeal(ref modifier); if(modifier.isElementDamage && source!=null)source.buffContainer.OnAfterOutputElementDamage(ref modifier); BattleController.instance.logger.LogModifier(ref modifier);BattleController.instance.logger.LogEpModifier(ref modifier); }
    [Rva(0x744000)] public void _OnOutputDamage(ref Modifier modifier) { throw new NoImpl(0x744000); }
    [Rva(0x73cfc0)] public void OnOutputModifier(ref Modifier modifier) { buffContainer.OnOutputModifier(ref modifier); EmitEvent(Event.ON_OUTPUT_MODIFIER,modifier); if(modifier.isDamage){buffContainer.OnOutputDamage(ref modifier); EmitEvent(Event.ON_OUTPUT_DAMAGE,modifier);} }
    [Rva(0x73b310)] public void OnBeforeTargetApplyModifier(ref Modifier modifier) { throw new NoImpl(0x73b310); }
    [Rva(0x739f10)] public void OnAfterOutputDamage(ref Modifier modifier) { throw new NoImpl(0x739f10); }
    [Rva(0x73a070)] public void OnAfterOutputHeal(ref Modifier modifier) { throw new NoImpl(0x73a070); }
    [Rva(0x739fc0)] public void OnAfterOutputElementDamage(ref Modifier modifier) { throw new NoImpl(0x739fc0); }
    [Rva(0x73d3e0)] public void OnProjectileSelectTargets(Projectile projectile, int targetCount) { buffContainer.OnProjectileSelectTargets(projectile,targetCount); }
    [Rva(0x73d260)] public void OnProjectileBorn(Projectile projectile) { buffContainer.OnProjectileBorn(projectile); }
    [Rva(0x73d310)] public void OnProjectileHitTarget(Projectile projectile, Entity target) { buffContainer.OnProjectileHitTarget(projectile,target); }
    [Rva(0x73c0f0)] public void OnEvadeDamage(ref Modifier modifier) { buffContainer.OnEvadeDamage(ref modifier);EmitEvent((Event)0xf,modifier); }
    [Rva(0x73b470)] public void OnBlockDamage(ref Modifier modifier) { buffContainer.OnBlockDamage(ref modifier); }
    [Rva(0x73cf00)] public void OnOutputAttackOrHeal(Ability ability) { buffContainer.OnOutputAtkOrHeal(ability);m_spController.OnOutputAttackOrHeal(ability); }
    [Rva(0x73ce50)] public void OnOutputAttackOrHealEachSpell(Ability ability) { buffContainer.OnOutputAtkOrHealEachSpell(ability); }
    [Rva(0x7353d0)] public virtual bool DoApplyModifier(ref Modifier modifier, bool force) { switch((int)modifier.targetType){case 0:{FP prevHp=hp,prevEs=es,delta=modifier.finalDelta;if(delta>=(FP)0 && modifier.CheckSharedFlag(0x400) && hp+delta>maxHp)es=es+((hp+delta)-maxHp);if(delta<(FP)0 && es>(FP)0){delta=TSMath.Min((FP)0,es+modifier.finalDelta);es=es+modifier.finalDelta;}hp=modifier.CheckSharedFlag(8)?TSMath.Max((FP)1,hp+delta):hp+delta;modifier.realDelta=((hp-prevHp)+es)-prevEs;return true;}case 1:{if(!force && attributes.GetAbnormalFlag(AbnormalFlag.SP_MODIFY_STOPPED))return false;FP before=sp;if(force || !attributes.GetAbnormalFlag(AbnormalFlag.SP_RECOVER_STOPPED) || modifier.finalDelta<(FP)0)sp=sp+modifier.finalDelta;modifier.realDelta=sp-before;return true;}case 5:{if(isEPFreeAll)return false;if((int)modifier.deltaType==1){for(int i=1;i<6;i++)_DoApplyEPModifierInternal(ref modifier,(ElementType)i,force);return true;}if((int)modifier.elementType<1 || (int)modifier.elementType>5)return false;_DoApplyEPModifierInternal(ref modifier,modifier.elementType,force);return true;}default:return false;} }
    [Rva(0x742f30)] public void _DoApplyEPModifierInternal(ref Modifier modifier, ElementType elementType, bool force) { var old=epArray[(int)elementType];SetEpInternal(old+modifier.finalDelta,force,elementType);modifier.realDelta=modifier.realDelta+(epArray[(int)elementType]-old); }
    [Rva(0x73b9d0)] public void OnBuffStart(Buff buff) { EmitEvent((Event)16,buff);AddBuffEffect(buff);if(!string.IsNullOrEmpty(buff.audioSignal))BattleController.PlayAudioAtPos("ON_BUFF_START",buff.audioSignal,worldPosition,null); }
    [Rva(0x73b890)] public void OnBuffShowEffect(Buff buff) { throw new NoImpl(0x73b890); }
    [Rva(0x73cd70)] public void OnOtherBuffStart(Buff otherBuff) { if(otherBuff.isStatusResistable)buffContainer.OnOtherResistableBuffStart(otherBuff);else buffContainer.OnOtherBuffStart(otherBuff); }
    [Rva(0x73ccc0)] public void OnOtherBuffLateEnable(Buff otherBuff) { buffContainer.OnOtherBuffLateEnable(otherBuff); }
    [Rva(0x73b700)] public void OnBuffFinish(Buff buff, bool immediatelyFinishEffect) { EmitEvent((Event)17,buff);RemoveBuffEffect(buff.effectKey,immediatelyFinishEffect);if(!string.IsNullOrEmpty(buff.audioSignal))BattleController.PlayAudioAtPos("ON_BUFF_FINISH",buff.audioSignal,worldPosition,null); }
    [Rva(0x73bb30)] public void OnBuffTrigger(Buff buff) { EmitEvent((Event)18,buff);if(!string.IsNullOrEmpty(buff.audioSignal))BattleController.PlayAudioAtPos("ON_BUFF_TRIGGER",buff.audioSignal,worldPosition,null); }
    [Rva(0x73b600)] public void OnBuffExtend(Buff oldBuff, Buff newBuff) { if(oldBuff==null)return;var key=oldBuff.effectKey;if(newBuff!=null && oldBuff.OverrideEffectKey(newBuff.effectKey)){RemoveBuffEffect(key,false);AddBuffEffect(oldBuff);} }
    [Rva(0x739da0)] public void OnAbilityStart(Ability ability) { buffContainer.OnAbilityStart(ability); }
    [Rva(0x739c00)] public virtual void OnAbilityFinish(Ability ability, Ability.FinishReason reason) { buffContainer.OnAbilityFinish(ability);if((int)reason==1)buffContainer.OnAbilityInterrupted(ability); }
    [Rva(0x73b110)] public void OnBeforeAbilitySpellOn(Ability ability) { buffContainer.OnBeforeAbilitySpellOn(ability); }
    [Rva(0x739cf0)] public void OnAbilitySpellOn(Ability ability) { buffContainer.OnAbilitySpellOn(ability); }
    [Rva(0x739b30)] public void OnAbilityCastOnTarget(Ability ability, Entity target) { buffContainer.OnAbilityCastOnTarget(ability,target); }
    [Rva(0x73e3f0)] public override void OnTick(FP deltaTime) { m_stateMachine.Tick(deltaTime); buffContainer.Tick(deltaTime); if(!alive)return; _UpdateHpRecovery(deltaTime); _UpdateEpRecovery(deltaTime);m_spController.OnTick(deltaTime);m_epController.OnTick(deltaTime);if(m_abilities.count<1)return; if(m_abilitiesDirtyFlag){m_cachedAbilities.Clear();m_cachedAbilities.AddRange(m_abilities);m_abilitiesDirtyFlag=false;} var uid=instanceUid;for(int i=0,count=m_cachedAbilities.Count;i<count;i++){if(uid!=instanceUid)return;var a=m_cachedAbilities[i];if(!a.IsOnFirstCastFrame())a.OnTick(deltaTime);} }
    [Rva(0x744290)] public void _UpdateCachedAbilities() { throw new NoImpl(0x744290); }
    [Rva(0x73a980)] public virtual void OnAttributeDirty(AttributeType attributeType, FP oldValue) { switch((int)attributeType){case 0:hp=(hp/oldValue)*maxHp;goto case 13;case 13:case 19:_UpdateHpRecovery((FP)0);if(canRecoverHp)m_hpRecoverTimer.ResetButKeepPastTime((FP)1f/sumUpHpRecoveryPerSec);else m_hpRecoverTimer.MarkInvalid();break;case 7:case 8:for(int i=0;i<m_abilities.count;i++)m_abilities[i].OnAttackTimeChanged(BattleFormula.CalculateAttackInterval(attributes.GetValue(AttributeType.BASE_ATTACK_TIME),attributes.GetValue(AttributeType.ATTACK_SPEED)));break;case 14:case 30:m_spController.UpdateSpRecoveryPerSec(spRecoveryPerSec,oldValue);break;case 15:for(int i=0;i<m_abilities.count;i++)m_abilities[i].OnAbilityExtendUpdated(attributes.GetValue(AttributeType.ABILITY_RANGE_FORWARD_EXTEND));break;case 28:for(int i=1;i<=5;i++)m_epArray[i]=(m_epArray[i]/oldValue)*maxEp;goto case 29;case 29:_UpdateEpRecovery((FP)0);if(canRecoverEp)m_epRecoverTimer.ResetButKeepPastTime((FP)1f/sumUpEpRecoveryPerSec);else m_epRecoverTimer.MarkInvalid();break;case 36:for(int i=0;i<m_abilities.count;i++)m_abilities[i].OnSlowDownChanged();break;} }
    [Rva(0x743630)] public void _OnAbnormalFlagDirty(AbnormalFlag abnormalFlag) { if((int)abnormalFlag==45){if(isGroundBound){if(m_groundBoundPresentSeq==0)m_groundBoundPresentSeq=++m_nextAbnormalPresentSeq;}else m_groundBoundPresentSeq=0;}else if((int)abnormalFlag==25){if(isLevitate){if(m_levitatePresentSeq==0)m_levitatePresentSeq=++m_nextAbnormalPresentSeq;}else m_levitatePresentSeq=0;}EmitEvent((Event)34,abnormalFlag);buffContainer.OnOwnerAbnormalFlagDirty(); }
    [Rva(0x744160)] public void _UpdateAbnormalPresentSeq(AbnormalFlag abnormalFlag) { throw new NoImpl(0x744160); }
    [Rva(0x743590)] public void _OnAbnormalComboDirty(AbnormalCombo abnormalCombo) { buffContainer.OnOwnerAbnormalFlagDirty(); }
    [Rva(0x73c250)] public virtual void OnFaceChanged(Vector2 newDir, Vector2 oldDir, bool force, bool isIdle) { SetBodyDirection(newDir,force);MapUtil.FaceTo2d(graphicTransform,newDir); }
    [Rva(0x73cc00)] public virtual void OnMotionModeChanged(MotionMode oldMode, MotionMode newMode) { buffContainer.OnMotionModeChanged(); }
    [Rva(0x73be20)] public virtual void OnDirectionChanged() { if(validAndBorned) OnAttackRangeChanged(); }
    [Rva(0x73a8b0)] public virtual void OnAttackRangeChanged() { BattleController.instance.eventPool.Emit((BattleEvent)0x2a,this); }
    [Rva(0x73e340)] public void OnTargetKilled(Entity target) { buffContainer.OnTargetKilled(target); }
    [Rva(0x744800)] public bool _VerifyAbilityDamageMiss(ref Modifier modifier, bool force) { if(force || (int)modifier.attackType==4 || modifier.source==null)return false;var projectile=BattleController.instance.context.m_projectile.value;if(projectile!=null)return projectile.damageMissFlag;var ability=BattleController.instance.context.m_ability.value;return ability!=null && ability.damageMissFlag; }
    [Rva(0x73db90)] public virtual void OnTakeDamage(ref Modifier modifier, bool force) { if(isDisappeared){modifier.Cancel(Modifier.CancelReason.NONE);return;}if(!force && IsUnhurtableWithModifier(modifier))modifier.Cancel(Modifier.CancelReason.UNHURTABLE);if(_VerifyAbilityDamageMiss(ref modifier,force))modifier.Cancel(Modifier.CancelReason.HIT_FAILED);m_spController.OnTakeDamage(ref modifier);buffContainer.OnTakeDamage(ref modifier);BattleController.instance.gameMode.OnFinalizeEntityDamage(this,ref modifier);EmitEvent((Event)12,modifier); }
    [Rva(0x73e150)] public virtual void OnTakeHeal(ref Modifier modifier, bool force) { throw new NoImpl(0x73e150); }
    [Rva(0x73dfa0)] public virtual void OnTakeEPDamage(ref Modifier modifier, bool force) { throw new NoImpl(0x73dfa0); }
    [Rva(0x73e6f0)] public virtual void OnTriggerPalsy() { }
    [Rva(0x7386c0)] public static bool IfReasonIsDeath(FinishReason reason) { return reason == FinishReason.HP_ZERO || reason == FinishReason.FALLDOWN || reason == FinishReason.DEADLIKE_WITHDRAW || reason == FinishReason.HP_ZERO_WITH_NO_SOURCE; }
    [Rva(0x738750)] public static bool IfReasonIsHpZero(FinishReason reason) { return reason == FinishReason.HP_ZERO || reason == FinishReason.HP_ZERO_WITH_NO_SOURCE; }
    [Rva(0x735f40)] public void EmitEvent(Event ev) { m_eventPool.Emit(ev,null); }
    [Rva(0x735e70)] public void EmitEvent(Event ev, object arg) { m_eventPool.Emit(ev,arg); }
    [Rva(0x735da0)] public void EmitEvent(Event ev, object[] args) { throw new NoImpl(0x735da0); }
    [Rva(0x734f20)] public int CompareTo(Entity other) { return instanceUid.CompareTo(other.instanceUid); }
    [Rva(0x73e760)] public void PlayDialogAnim(AnimBundle animBundle) { throw new NoImpl(0x73e760); }
    [Rva(0x739420)] public virtual bool IsInHitRange(HitRangeOption option) { option.targetEntity=this;return m_hitRangeManager.IsInHitRange(option); }
    [Rva(0x739540)] public bool IsInTileHitRange(HitRangeOption option, bool checkTargetEligibility) { option.targetEntity=this;return m_hitRangeManager.IsInTileHitRange(option,checkTargetEligibility); }
    [Rva(0x7397c0)] public bool IsTargetInHitRange(HitRangeOption option) { return m_hitRangeManager.IsTargetIn(option); }
    [Rva(0x73ec00)] public void RegisterHitRangeProvider(IHitRangeProvider provider)
    {
        m_hitRangeManager.Register(provider.providerId, provider);
    }
    [Rva(0x742a40)] public void UnregisterHitRangeProvider(string id) { m_hitRangeManager.Unregister(id); }
    [Rva(0x742300)] public bool TryGetHatredOffset(out FP offset) { if(m_hatredOffsetManager==null){offset=FP.Zero;return false;}return m_hatredOffsetManager.TryAggregate(out offset); }
    [Rva(0x73eac0)] public void RegisterHatredOffsetProvider(IHatredOffsetProvider provider) { throw new NoImpl(0x73eac0); }
    [Rva(0x7429a0)] public void UnregisterHatredOffsetProvider(string id) { throw new NoImpl(0x7429a0); }
    [Rva(0x733fe0)] public virtual bool CanDoAbilitySpellOn(Ability ability, out Ability.FinishReason reason) { reason=0;return true; }
    static Entity() { } // .cctor 0x744a80: static data is imported from original memory
    [Rva(0x742710)] public void __ctor_b__505_0(int newStateId, int oldStateId) { EmitEvent(Event.ON_STATE_CHANGE,newStateId); }

    public partial class SpController
    {
        public SpType m_spType;
        public Entity m_owner;
        public float[] m_increments;
        public PrecisePeriodicTimer m_spRecoverTimer;

        public bool isFull
        {
            [Rva(0x766c80)] get { return m_owner.sp>=(FP)m_owner.maxSp; }
        }
        public bool isTimerValid
        {
            [Rva(0x766d40)] get { throw new NoImpl(0x766d40); }
        }
        public SpType spType
        {
            [Rva(0x767560)] get { return m_spType; }
        }
        public FP progressToFull
        {
            [Rva(0x766f50)] get { throw new NoImpl(0x766f50); }
        }
        public FP progressToReady
        {
            [Rva(0x767270)] get { throw new NoImpl(0x767270); }
        }
        public FP progressToNext
        {
            [Rva(0x7670e0)] get { throw new NoImpl(0x7670e0); }
        }
        public FP progressLayer
        {
            [Rva(0x766db0)] get { throw new NoImpl(0x766db0); }
        }
        public int spCost
        {
            [Rva(0x7674e0)] get { throw new NoImpl(0x7674e0); }
        }
        public bool spCostZero
        {
            [Rva(0x767440)] get { throw new NoImpl(0x767440); }
        }
        [Rva(0x7660b0)] public void MarkInvalid() { m_spRecoverTimer.MarkInvalid(); }
        [Rva(0x7664f0)] public void Reset(Entity owner, SpData data)
        { throw new NoImpl(0x7664f0); }
        [Rva(0x766480)] public void ResetSpTimer() { m_spRecoverTimer.Reset(true); }
        [Rva(0x766680)] public void UpdateSpData(SpData data, bool onlyUpdateSpCost) { throw new NoImpl(0x766680); }
        [Rva(0x766220)] public void OnTakeDamage(ref Modifier modifier) { if(((int)m_spType&4)!=0 && !modifier.isCancelled && !modifier.ignoreForSp)_RecoverMp((FP)m_increments[2],false); }
        [Rva(0x766120)] public void OnOutputAttackOrHeal(Ability ability) { if(((int)m_spType&2)!=0)_RecoverMp((FP)m_increments[1],false); }
        [Rva(0x766800)] public void UpdateSpRecoveryPerSec(FP newValue, FP oldValue) { if(!m_spRecoverTimer.isValid){m_spRecoverTimer.Reset((FP)1f/newValue,true);return;}OnTick((FP)0);if(!m_owner.canRecoverSp){m_spRecoverTimer.MarkInvalid();return;}m_spRecoverTimer.ResetButKeepPastTime((FP)1f/newValue); }
        [Rva(0x766350)] public void OnTick(FP deltaTime) { if(((int)m_spType & 1)==0 || !m_spRecoverTimer.isValid || m_owner.spRecoverStopped || isFull)return; int n=m_spRecoverTimer.UpdateMultiple(deltaTime); if(n<1)return; m_spRecoverTimer.NextMultiple(n); _RecoverMp((FP)n,false); }
        [Rva(0x766ab0)] public void _RecoverMp(FP value, bool force) { if(!force && m_owner.spRecoverStopped)return;m_owner.sp=m_owner.sp+value; }
        [Rva(0x766bb0)] public SpController() { m_increments=new float[4];m_spRecoverTimer=new PrecisePeriodicTimer(); }
    }

    public partial class EPController : Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>
    {
        public ElementType recoveryType;
        public Entity m_owner;
        public bool m_isInBreakRecovery;
        public List<Buff> m_epBreakElementBuffs;
        public FP m_epRecoverTotal;
        public FP m_epRecoverElapsed;

        public bool isInBreakRecovery
        {
            [Rva(0x75e210)] get { return m_isInBreakRecovery; }
            [Rva(0x75e270)] set { if(m_isInBreakRecovery==value)return; if(m_isInBreakRecovery)m_owner.buffContainer.OnBeforeEPBreakFinish(); m_isInBreakRecovery=value; if(value){m_owner.attributes.AddModifier(this);m_owner.eventPool.Emit(Event.ON_EP_BREAK_START,recoveryType);m_owner.buffContainer.OnEPBreakStart();}else{m_owner.attributes.RemoveModifier(this);m_owner.eventPool.Emit(Event.ON_EP_BREAK_FINISH,recoveryType);m_owner.buffContainer.OnEPBreakFinish();m_epBreakElementBuffs.Clear();} }
        }
        public long attributeMask
        {
            [Rva(0x75e1b0)] get { return 0; }
        }
        public long abnormalFlagMask
        {
            [Rva(0x75e0d0)] get { return 1L<<0x15; }
        }
        public long abnormalImmuneMask
        {
            [Rva(0x75e150)] get { return 0; }
        }
        public long abnormalAntiMask
        {
            [Rva(0x75dfb0)] get { return 0; }
        }
        public long abnormalComboMask
        {
            [Rva(0x75e070)] get { return 0; }
        }
        public long abnormalComboImmuneMask
        {
            [Rva(0x75e010)] get { return 0; }
        }
        [Rva(0x75d710)] public void Reset(Entity owner) { m_owner=owner; recoveryType=ElementType.NONE; isInBreakRecovery=false; m_epBreakElementBuffs.Clear(); m_epRecoverTotal=0; m_epRecoverElapsed=0; }
        [Rva(0x75d1a0)] public void OnFinish() { isInBreakRecovery=false; m_epBreakElementBuffs.Clear(); m_epRecoverTotal=0; m_epRecoverElapsed=0; }
        [Rva(0x75d280)] public void OnTick(FP deltaTime) { if(!m_isInBreakRecovery || m_epRecoverTotal<=(FP)0)return; m_epRecoverElapsed=m_epRecoverElapsed+deltaTime*m_owner.epBreakRecoverSpeed; if(m_epRecoverElapsed>=m_epRecoverTotal){m_owner.SetAllEpInternal(m_owner.maxEp,true); m_epRecoverTotal=0;m_epRecoverElapsed=0;isInBreakRecovery=false;}else m_owner.SetAllEpInternal(m_owner.maxEp*(m_epRecoverElapsed/m_epRecoverTotal),true); }
        [Rva(0x75d4d0)] public void ReduceEpBreakCooldownDuration(FP deltaSeconds) { throw new NoImpl(0x75d4d0); }
        [Rva(0x75db30)] public void _RefreshEpRecoverAfterCooldownReduced() { throw new NoImpl(0x75db30); }
        [Rva(0x75d810)] public void _CreateBrokenBuff(EPBreakBuffData data, float epBreakDuration) { m_epBreakElementBuffs.Clear();if(data.elementBuffs==null||data.elementBuffs.Count==0)return;var bb=new Blackboard();bb.Assign("ep_break_duration",epBreakDuration);for(int i=0;i<data.elementBuffs.Count;i++){var buff=m_owner.AddBuffById(data.elementBuffs[i],null,null,bb);if(buff!=null)m_epBreakElementBuffs.Add(buff);} }
        [Rva(0x75dd60)] public void _StartEPRecovery(float recoverTime) { m_epRecoverTotal=(FP)recoverTime;m_epRecoverElapsed=(FP)0;isInBreakRecovery=true;m_owner.SetAllEpInternal((FP)0,true);if(m_epRecoverTotal<=(FP)0){m_owner.SetAllEpInternal(m_owner.maxEp,true);m_epRecoverTotal=(FP)0;isInBreakRecovery=false;} }
        [Rva(0x75ce70)] public void OnElementBreak(ElementType curEPDamageType) { if(curEPDamageType==0||isInBreakRecovery||!EPBreakBuffDB.instance.GetBreakData(curEPDamageType,out var data))return;float dur=_GetEpBreakDuration(data);recoveryType=curEPDamageType;m_owner.buffContainer.OnBeforeEPBreakStart();_CreateBrokenBuff(data,dur);_StartEPRecovery(dur);var c=BattleController.instance.context.m_source.Peek() as Character;if(c!=null)BattleController.instance.logger.LogEpBreakModifier(c,curEPDamageType); }
        [Rva(0x75da10)] public float _GetEpBreakDuration(EPBreakBuffData data) { return m_owner is Character&&m_owner.side==SideType.ALLY?data.elementBreakDuration:data.enemyElementBreakDuration; }
        [Rva(0x75cd90)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0x75cd90); }
        [Rva(0x75def0)] public EPController() { m_epBreakElementBuffs=new List<Buff>(4); }
    }

    public partial class ShieldUIController
    {
        public Entity m_owner;
        public FP m_shieldToShow;

        public FP shieldToShow
        {
            [Rva(0x765b10)] get { return m_shieldToShow; }
        }
        [Rva(0x765a00)] public void Reset(Entity owner) { m_owner=owner; m_shieldToShow=FP.Zero; }
        [Rva(0x7658c0)] public void CalculateShieldData() { throw new NoImpl(0x7658c0); }
        [Rva(0x765ab0)] public ShieldUIController() { }

        public partial struct ShieldData
        {
            public DamageTypeMask shieldMask;
            public FP value;

        }
    }

    public partial class BuffEffectHolder
    {
        public int refCounter;
        public ObjectPtr<Torappu.Battle.Effects.Effect> effect;

        [Rva(0x75b260)] public BuffEffectHolder(Torappu.Battle.Effects.Effect effect) { this.effect=effect;refCounter=0; }
        [Rva(0x75b1f0)] public void Reset(Torappu.Battle.Effects.Effect effect) { throw new NoImpl(0x75b1f0); }
        protected BuffEffectHolder() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class AnimBundle
    {
        public string animKey;
        public string loopIdleAnimKey;
        public SharedConsts.Direction direction;
        public float speed;
        public bool noIdleWhenFinish;

        [Rva(0x52acc0)] public AnimBundle() { }
    }

    public abstract partial class FriendComponent : MonoBehaviour
    {
        [Rva(0x75f440)] public void AttachAbilityToEntity(Entity entity, Ability ability) { entity._InternalOnly_AttachAbility(ability); }
        [Rva(0x75f470)] public void DetachAbilityFromEntity(Entity entity, Ability ability) { entity._InternalOnly_DetachAbility(ability); }
        [Rva(0x52c1c0)] public FriendComponent() { }
    }

    public enum Event
    {
        ON_BORN = 0,
        ON_DEATH = 1,
        ON_FINISH = 2,
        ON_LOCATE = 3,
        ON_STATE_CHANGE = 4,
        ON_USE_SKILL = 5,
        ON_SKILL_START = 6,
        ON_SKILL_FINISH = 7,
        ON_BEFORE_APPLYING_MODIFIER = 8,
        ON_APPLYING_MODIFIER = 9,
        ON_APPLIED_MODIFIER = 10,
        ON_OUTPUT_MODIFIER = 11,
        ON_TAKE_DAMAGE = 12,
        ON_TAKE_HEAL = 13,
        ON_OUTPUT_DAMAGE = 14,
        ON_EVADE_DAMAGE = 15,
        ON_BUFF_START = 16,
        ON_BUFF_FINISH = 17,
        ON_BUFF_TRIGGER = 18,
        ON_ATTACK_EVENT = 19,
        ON_ATTACK_FINISHED_EVENT = 20,
        ON_ABILITY_ANIM_END_EVENT = 21,
        ON_SHOW_DEBUG_LOG = 22,
        ON_APPEAR_OR_DISAPPEAR = 23,
        ON_BLOCKEE_CHANGED = 24,
        ON_STUNNED = 25,
        ON_FROZEN = 26,
        ON_ATTACK_CHECKPOINT = 27,
        ON_REBORN_AFTER_FAKE_DEATH = 28,
        ON_AFTER_REBORN = 29,
        ON_BEFORE_APPEAR_OR_DISAPPEAR = 30,
        ON_MAP_LAYER_CHANGED = 31,
        ON_FRICTION_UPDATED = 32,
        ON_LEVITATE = 33,
        ON_ABNORMALFLAG_DIRTY = 34,
        ON_SHOW_MESSAGE = 35,
        ON_HUD_CREATED = 36,
        ON_ACTIVATE_EFFECT_EVENT = 37,
        ON_DEACTIVATE_EFFECT_EVENT = 38,
        ON_PLAY_DIALOG_ANIM = 39,
        ON_CREATE_PROJECTILE = 40,
        ON_PROJECTILE_REACHED = 41,
        ON_EP_BREAK_START = 42,
        ON_EP_BREAK_FINISH = 43,
        ON_ENTITY_GET_CLICKED = 44,
        ON_TOGGLE_SKILL_START = 45,
        ON_COLLIDE_WITH_HIGHLAND = 46,
        ON_SIDE_SWITCH = 47,
        ON_DOZE_CHANGED = 48,
        ON_ENEMY_ROOT_TILE_CHANGED = 49,
        E_NUM = 50,
    }

    public enum FinishReason
    {
        NONE = 0,
        REACH_EXIT = 1,
        HP_ZERO = 2,
        FALLDOWN = 3,
        WITHDRAW = 4,
        DEADLIKE_WITHDRAW = 5,
        SILENT_WITHDRAW = 6,
        OTHER = 7,
        HP_ZERO_WITH_NO_SOURCE = 8,
        REPLACED = 9,
        RESPAWN_SELF = 10,
        MOVE_LIKE_RESPAWN_SELF = 11,
        MOVE_LIKE_RESPAWN_EXTERNAL = 12,
    }

    public enum MountPointType
    {
        FOOT = 0,
        HIT = 1,
        MUZZLE = 2,
        HEAD = 3,
        UI = 4,
        SPECIAL_0 = 5,
        SPECIAL_1 = 6,
        GROUND = 7,
        SPECIAL_2 = 8,
        SPECIAL_3 = 9,
        SPECIAL_4 = 10,
        SPECIAL_5 = 11,
        SPECIAL_6 = 12,
        SPECIAL_7 = 13,
        SPECIAL_8 = 14,
        SPECIAL_9 = 15,
        SPECIAL_10 = 16,
        SPECIAL_11 = 17,
        SPECIAL_12 = 18,
        SPECIAL_13 = 19,
        SPECIAL_14 = 20,
        SPECIAL_15 = 21,
        SPECIAL_16 = 22,
        SPECIAL_17 = 23,
        SPECIAL_18 = 24,
        SPECIAL_19 = 25,
        SPECIAL_20 = 26,
        SPECIAL_21 = 27,
        SPECIAL_22 = 28,
        SPECIAL_23 = 29,
    }

    public partial class MountPointGroup
    {
        public LoopType loopType;
        public MountPointType[] mountPoints;
        public int m_index;

        [Rva(0x7654b0)] public MountPointType GetNextMountPoint() { int n=mountPoints==null?0:mountPoints.Length; if(n==0)return (MountPointType)0; if(n==1)return mountPoints[0]; if(loopType==LoopType.RANDOM){m_index=BattleController.randomImp.Range(0,n);return mountPoints[m_index];} if(loopType!=LoopType.LOOP)return mountPoints[0]; var p=mountPoints[m_index]; m_index=(m_index+1)%n; return p; }
        [Rva(0x52acc0)] public MountPointGroup() { }

        public enum LoopType
        {
            RANDOM = 0,
            LOOP = 1,
        }
    }

    public partial interface IHitRangeProvider
    {
        string providerId { get; }
        bool IsInHitRange(HitRangeOption option);
        bool IsTargetIn(HitRangeOption option);
    }

    public partial interface ITileHitRangeProvider : IHitRangeProvider
    {
        bool IsInTileHitRange(HitRangeOption option);
    }

    public partial class HitRangeManager
    {
        public Dictionary<string, IHitRangeProvider> m_providers;
        public Dictionary<string, ITileHitRangeProvider> m_tileHitRangeProviders;

        [Rva(0x7603f0)] public void Reset() { m_providers.Clear();m_tileHitRangeProviders?.Clear(); }
        [Rva(0x760220)] public void Register(string id, IHitRangeProvider provider) { if(m_providers.TryGetValue(id,out var previous)){if(previous!=null)return; m_providers[id]=provider;}else m_providers.Add(id,provider); if(provider is ITileHitRangeProvider tiles){m_tileHitRangeProviders??=new();m_tileHitRangeProviders[id]=tiles;} }
        [Rva(0x760490)] public void Unregister(string id) { m_providers.Remove(id);m_tileHitRangeProviders?.Remove(id); }
        [Rva(0x75fc90)] public bool IsInTileHitRange(HitRangeOption option, bool checkTargetEligibility) { if(m_tileHitRangeProviders==null)return true;foreach(var pair in m_tileHitRangeProviders){if(checkTargetEligibility)throw new NoImpl(0x75fc90);if(!pair.Value.IsInTileHitRange(option))return false;}return true; }
        [Rva(0x75ff40)] public bool IsTargetIn(HitRangeOption option) { if(s_softLock)DLog.LogError("HitRangeManager.IsTargetIn is locked. Make sure no recursive calling in it.");s_softLock=true;foreach(var pair in m_providers){if(pair.Value==null)continue;if(!pair.Value.IsTargetIn(option)){s_softLock=false;return false;}}s_softLock=false;return true; }
        [Rva(0x75f9b0)] public bool IsInHitRange(HitRangeOption option) { if(s_softLock)DLog.LogError("HitRangeManager.IsTargetIn is locked. Make sure no recursive calling in it.");s_softLock=true;foreach(var pair in m_providers){if(pair.Value==null)continue;if(!pair.Value.IsInHitRange(option)){s_softLock=false;return false;}}s_softLock=false;return true; }
        [Rva(0x760550)] public HitRangeManager() { m_providers=new Dictionary<string,IHitRangeProvider>(); }
    }

    public partial struct HitRangeOption
    {
        public GridPosition pos;
        public ObjectPtr<Entity> sourceEntity;
        public ObjectPtr<Entity> targetEntity;
        public ObjectPtr<Tile> targetTile;
        public SideType sourceSide;
        public ActionPurposeMask purposeMask;

    }

    public partial interface IHatredOffsetProvider
    {
        string providerId { get; }
        bool TryGetHatredOffset(out FP offset);
    }

    public partial class HatredOffsetManager
    {
        public Dictionary<string, IHatredOffsetProvider> m_providers;

        [Rva(0x75f5d0)] public void Reset() { throw new NoImpl(0x75f5d0); }
        [Rva(0x75f4a0)] public void Register(string id, IHatredOffsetProvider provider) { throw new NoImpl(0x75f4a0); }
        [Rva(0x75f860)] public void Unregister(string id) { throw new NoImpl(0x75f860); }
        [Rva(0x75f650)] public bool TryAggregate(out FP offset) { throw new NoImpl(0x75f650); }
        [Rva(0x75f8f0)] public HatredOffsetManager() { throw new NoImpl(0x75f8f0); }
    }
}
