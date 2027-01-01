using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Enemy : Unit, IMovable, ILocatable, IBlocker, IPathCostProfileProvider
{
    public const int UPDATE_POS_TICK = 5;
    public const float MAX_VALID_MOVE_DIST_SAMPLE = 4f;
    public const float BLOCKING_TWEEN_DURATION = 0.200000003f;
    public const float TAUNT_LEVEL_HATRED_GAP = 100000000f;
    public const float MIN_BLINK_DISTANCE = 0.00999999978f;
    public Vector2 m_lastMoveDirVec;
    public Dictionary<PathCostProfile, int> m_pathCostProfileRefCounts;
    public PathCostProfile m_pathCostProfile;
    public static List<EnemySkill> s_sharedList;
    public static Vector2 LOG_RUNTIME_SNAPSHOT_PERIOD_RANGE;
    public SideTypeIndex _sideTypeIndex;
    public Range _locateRange;
    public bool _disableRenderLocateRange;
    public bool _isFixedRotation;
    public BodyDirectionPolicy _bodyDirectionPolicy;
    public bool _useMoveDirAsFaceDir;
    public bool _scaleMoveBySpeed;
    public Vector2 _scaleMoveAnimationRange;
    public bool _showSpAsBulletMode;
    public List<int> _hideBulletSpModes;
    public bool _alwaysShowHp;
    public bool _alwaysHideHp;
    public bool _keepMoveAnimScale;
    public bool _useSpecificDeadAnim;
    public bool _useSpecificReachExitAnim;
    public bool _disableBornTweenColor;
    public float _height;
    public float _groundBoundHeightZOffset;
    public bool _useSpineLikeHeightUpdate;
    public float _spineLikeHeightUpdateRatio;
    public float _delayToBorn;
    public bool _onlyDelayToBornOnTileStart;
    public bool _audioSignalUseId;
    public string _startEffect;
    public string _deadEffect;
    public int _blockVolume;
    public SpecialBlockCondition _specialBlockCondition;
    public bool _dontSetEnemyFaceByCursorWhenBorn;
    public bool _idleWhenBorn;
    public bool _canNotExit;
    public bool _hideShadowOnReset;
    public bool _allowFalldownWhenReborn;
    public bool _alwaysCheckCurrentPoint;
    public bool _ignoreBlockMode;
    public SideType _specificBlockMask;
    public int m_defaultModeIndex;
    public float m_totalMoveDist;
    public FP m_totalMoveDistSampleAtTime;
    public FP m_updatePosTickerElapsedTime;
    public int m_totalMoveDistInvalidSampleCount;
    public bool m_blinkHideUIFlag;
    public bool m_fogHideUIFlag;
    public bool m_forceHideUIFlag;
    public bool m_showSpUIFlag;
    public bool m_alwaysShowHpFlag;
    public Tile m_currentTile;
    public Tile m_oldTile;
    public DirectionCursor m_cursor;
    public Route m_cachedRoute;
    public int m_cachedCursorIndex;
    public Torappu.Battle.Abilities.BaseTraceTargetAbility m_traceTargetAbility;
    public TracePositionCursor m_traceTargetCursor;
    public MoveController m_moveController;
    public ObjectPtr<Entity> m_blocker;
    public PeriodicTicker m_updatePosTicker;
    public HeightController m_heightCtrl;
    public SpineAnimator m_spineAnimator;
    public SpecialBlockCondition m_changealeSpecialBlockCondition;
    public bool m_disableAppearTweenColor;
    public Transform m_heightSpineLikeControlTransform;
    public FearController m_fearController;
    public AttractController m_attractController;
    public GroundBoundController m_groundBoundController;
    public ITweenHandler m_blockTween;
    public DG.Tweening.Tween m_tweenToRecycle;
    public Vector2 m_blockPosition;
    public Vector2 m_contDirAfterEnd;
    public Vector2 m_posInLastFrame;
    public bool m_canNotExit;
    public Collider2D m_nonTriggerCollider;
    public Collider2D m_mainTriggerCollider;
    public FP m_mainTriggerColliderRadius;
    public ListSet<ObjectPtr<BObject>> m_pullSources;
    public ListSet<ObjectPtr<BObject>> m_disabledPullSources;
    public List<ObjectPtr<Projectile>> m_managedProjectiles;
    public EnemySkill[] m_allSkills;
    public RebornData m_rebornData;
    public bool m_isInvalidKilled;
    public bool m_isOverrideKillCnt;
    public int m_overrideKillCnt;
    public int m_originBlockVolume;
    public int m_blockVolumeAddition;
    public bool m_disableSwitchFaceByMove;
    public FP m_createdTime;
    public GridPosition m_routeEndPosition;
    public GridPosition m_routeSpawnPosition;
    public float m_delayToRecycle;
    public List<int> m_ExtraLogIds;
    public uint m_hostUid;
    public List<EnemySkill> m_skills;
    public PeriodicTimer m_runtimeSnapshotTimer;
    public List<Tile> m_currentSubTiles;
    public Ability m_attackAbilityCasted;
    public Ability m_combatAbilityCasted;
    public FP m_combatNextEscapeTime;
    public const float DEFAULT_FRICTION_FACTOR = 1f;
    public float m_frictionFactor;
    public float m_frictionFactorAdditional;
    public BlockManager m_blockManager;

    public SharedConsts.Direction lastMoveDirection
    {
        [Rva(0xaf8e80)] get { throw new NoImpl(0xaf8e80); }
    }
    public Vector2 lastMoveDirVec
    {
        [Rva(0xaf8df0)] get { return m_lastMoveDirVec; }
        [Rva(0xafbbd0)] set { m_lastMoveDirVec = value; }
    }
    public PathCostProfile pathCostProfile
    {
        [Rva(0xafa0b0)] get { return m_pathCostProfile; }
    }
    public SpecialBlockCondition specialBlockCondition
    {
        [Rva(0xafa620)] get { return m_changealeSpecialBlockCondition ?? _specialBlockCondition; }
    }
    public Transform extraSpineControl
    {
        [Rva(0xaf7370)] get { if(m_heightSpineLikeControlTransform==null){var go=new GameObject("ExtraHeightControl");go.transform.SetParent(transform,false);if(graphicTransform!=null)graphicTransform.SetParent(go.transform,false);go.transform.SetAsFirstSibling();m_heightSpineLikeControlTransform=go.transform;}return m_heightSpineLikeControlTransform; }
    }
    public bool disableAppearTweenColor
    {
        [Rva(0xaf6ca0)] get { return m_disableAppearTweenColor; }
        [Rva(0xafb850)] set { m_disableAppearTweenColor = value; }
    }
    public override SourceApplyWay allApplyWay
    {
        [Rva(0xaf5a80)] get { return data.applyWay; }
    }
    public FearController fearController
    {
        [Rva(0xaf7590)] get { return m_fearController; }
    }
    public AttractController attractController
    {
        [Rva(0xaf5d00)] get { return m_attractController; }
    }
    public GroundBoundController groundBoundController
    {
        [Rva(0xaf7830)] get { return m_groundBoundController; }
    }
    public float groundBoundHeightZOffset
    {
        [Rva(0xaf78b0)] get { return _groundBoundHeightZOffset; }
    }
    public override FP ColliderRadius
    {
        [Rva(0xaf5900)] get { return m_mainTriggerColliderRadius; }
    }
    public virtual bool canNotExit
    {
        [Rva(0xaf6420)] get { return m_canNotExit; }
    }
    public virtual bool onlyCollideWhenUnbalance
    {
        [Rva(0xaf9cb0)] get { return true; }
    }
    public IList<EnemySkill> activeSkills
    {
        [Rva(0xaf5a00)] get { return m_skills; }
    }
    public BodyDirectionPolicy bodyDirectionPolicy
    {
        [Rva(0xaf6320)] get { return _bodyDirectionPolicy; }
    }
    public bool useMoveDirAsFaceDir
    {
        [Rva(0xafb060)] get { return _useMoveDirAsFaceDir; }
    }
    public Ability attackAbilityCasted
    {
        [Rva(0xaf5c00)] get { return m_attackAbilityCasted; }
    }
    public Ability combatAbilityCasted
    {
        [Rva(0xaf64a0)] get { return m_combatAbilityCasted; }
        [Rva(0xafb5e0)] set { m_combatAbilityCasted = value; }
    }
    public uint hostUid
    {
        [Rva(0xaf7d20)] get { return m_hostUid; }
        [Rva(0xafbb20)] set { { if (options.isSummon) m_hostUid = value; } }
    }
    public Collider2D nonTriggerCollider
    {
        [Rva(0xaf9aa0)] get { return m_nonTriggerCollider; }
    }
    public MoveController moveController
    {
        [Rva(0xaf95a0)] get { return m_moveController; }
    }
    public float distToExit
    {
        [Rva(0xaf7130)] get { return moveCursor==null?0f:moveCursor.distToExit; }
    }
    public float distToExitPrecise
    {
        [Rva(0xaf7020)] get { throw new NoImpl(0xaf7020); }
    }
    public bool uiHideFlag
    {
        [Rva(0xafae80)] get { throw new NoImpl(0xafae80); }
    }
    public bool hideHp
    {
        [Rva(0xaf7c80)] get { throw new NoImpl(0xaf7c80); }
    }
    public bool showSpUIFlag
    {
        [Rva(0xafa520)] get { return m_showSpUIFlag; }
    }
    public bool alwaysShowHpFlag
    {
        [Rva(0xaf5b10)] get { return m_alwaysShowHpFlag; }
        [Rva(0xafb2e0)] set { m_alwaysShowHpFlag = value; }
    }
    public bool fogHideUIFlag
    {
        [Rva(0xaf7610)] get { return m_fogHideUIFlag; }
        [Rva(0xafba00)] set { m_fogHideUIFlag = value; }
    }
    public bool forceHideUIFlag
    {
        [Rva(0xaf7720)] get { return m_forceHideUIFlag; }
        [Rva(0xafba90)] set { m_forceHideUIFlag = value; }
    }
    public float spineHeight
    {
        [Rva(0xafa6b0)] get { throw new NoImpl(0xafa6b0); }
    }
    public float originHeight
    {
        [Rva(0xaf9ef0)] get { return _height; }
    }
    public bool disableUIHud { get; set; }
    public virtual bool disableUIUnitHud
    {
        [Rva(0xaf6f60)] get { return disableUIHud; }
    }
    public override Torappu.Battle.UI.HudPluginMask hudPluginMask
    {
        [Rva(0xaf7e70)] get { throw new NoImpl(0xaf7e70); }
    }
    public override FP hatred
    {
        [Rva(0xaf79e0)] get { var cur=moveCursor;float dist=cur==null?0f:cur.distToExit;FP v=TSMath.Clamp((FP)(-dist),(FP)(-1e8f),(FP)1e8f)+(FP)(tauntLevel*1e8f);return TryGetHatredOffset(out var offset)?v+offset:v; }
    }
    public float totalMoveDist
    {
        [Rva(0xafaa80)] get { return m_totalMoveDist; }
    }
    public FP TotalMoveDistSampleAtTime
    {
        [Rva(0xaf5980)] get { return m_totalMoveDistSampleAtTime; }
    }
    public int totalMoveDistInvalidSampleCount
    {
        [Rva(0xafaa00)] get { return m_totalMoveDistInvalidSampleCount; }
    }
    public Entity blocker
    {
        [Rva(0xaf6260)] get { var b = m_blocker.Lock(); return b != null && b.alive ? b : null; }
    }
    public override List<ObjectPtr<Projectile>> managedProjectiles
    {
        [Rva(0xaf91b0)] get { return m_managedProjectiles; }
    }
    public override Tile rootTile
    {
        [Rva(0xafa320)] get { return m_currentTile; }
    }
    public override Tile oldTile
    {
        [Rva(0xaf9c30)] get { return m_oldTile; }
    }
    public GridPosition routeSpawnPosition
    {
        [Rva(0xafa3a0)] get { return m_routeSpawnPosition; }
    }
    public List<Tile> rootSubTiles
    {
        [Rva(0xafa2a0)] get { return m_currentSubTiles; }
    }
    public int lifePointReduce { get; set; }
    public float defaultRangeRadius { get; set; }
    public virtual int massLevel
    {
        [Rva(0xaf9230)] get { return FP.Round(attributes.GetValue(AttributeType.MASS_LEVEL)).AsInt(); }
    }
    public override FP maxEp
    {
        [Rva(0xaf9360)] get { var baseValue = attributes.GetValue(AttributeType.MAX_EP); int extra = data == null ? 0 : Consts.ENEMY_EXTRA_EP[(int)data.levelType]; return baseValue + (FP)extra; }
    }
    public MotionMode essentialMotionMode
    {
        [Rva(0xaf72d0)] get { throw new NoImpl(0xaf72d0); }
    }
    public string[] enemyTags
    {
        [Rva(0xaf7240)] get { return data == null ? null : data.enemyTags; }
    }
    public LevelData.EnemyData data { get; set; }
    public virtual bool isUnbalanced
    {
        [Rva(0xaf8c90)] get { return stateMachine.currentStateId == (int)States.State.UNBALANCE; }
    }
    public override bool isInAttackState
    {
        [Rva(0xaf8540)] get { return stateMachine.currentStateId==(int)States.State.ATTACK; }
    }
    public override bool isInCombatState
    {
        [Rva(0xaf86f0)] get { return stateMachine.currentStateId==(int)States.State.COMBAT; }
    }
    public override bool isInRebornState
    {
        [Rva(0xaf8a30)] get { return m_stateMachine.currentStateId==8; }
    }
    public FP rebornTargetHpRatio
    {
        [Rva(0xafa1a0)] get { throw new NoImpl(0xafa1a0); }
    }
    public bool isInMoveState
    {
        [Rva(0xaf89a0)] get { return m_stateMachine.currentStateId==1; }
    }
    public bool isInBlinkState
    {
        [Rva(0xaf85d0)] get { return m_stateMachine.currentStateId == (int)States.State.BLINK; }
    }
    public bool isInBornState
    {
        [Rva(0xaf8660)] get { return m_stateMachine.currentStateId==6; }
    }
    public override bool isInDyingState
    {
        [Rva(0xaf8870)] get { return false; }
    }
    public bool isBoss
    {
        [Rva(0xaf8340)] get { return data!=null && (int)data.levelType==2; }
    }
    public virtual bool isGiantBoss
    {
        [Rva(0xaf84d0)] get { return false; }
    }
    public virtual bool isEnemyLikeNeutral
    {
        [Rva(0xaf83e0)] get { return false; }
    }
    public IDrawableRange locateRange
    {
        [Rva(0xaf90a0)] get { return _locateRange; }
    }
    public bool disableRenderLocateRange
    {
        [Rva(0xaf6de0)] get { return _disableRenderLocateRange; }
    }
    public int blockVolume
    {
        [Rva(0xaf6150)] get { return m_blockVolumeAddition + m_originBlockVolume; }
    }
    public int blockVolumeAddition
    {
        [Rva(0xaf60d0)] get { return m_blockVolumeAddition; }
        [Rva(0xafb410)] set { throw new NoImpl(0xafb410); }
    }
    public bool showSpAsBulletMode
    {
        [Rva(0xafa4a0)] get { return _showSpAsBulletMode; }
    }
    public bool disableBulletSp
    {
        [Rva(0xaf6d20)] get { throw new NoImpl(0xaf6d20); }
    }
    public override UnitMode defaultMode
    {
        [Rva(0xaf6990)] get { return _modes[m_defaultModeIndex]; }
    }
    public override bool hasCombat
    {
        [Rva(0xaf7930)] get { return base.hasCombat && !attributes.GetAbnormalFlag(AbnormalFlag.DISABLE_COMBAT); }
    }
    public bool combatable
    {
        [Rva(0xaf65a0)] get { return !attributes.GetAbnormalFlag(AbnormalFlag.DISARMED_COMBAT); }
    }
    public override bool isInCombat
    {
        [Rva(0xaf8780)] get { return blocker != null || blockManager.blockEnemyCnt > 0; }
    }
    public override bool isMovingBySelf
    {
        [Rva(0xaf8b40)] get { { return !isDisappeared && stateMachine.currentStateId == 1 && !stateMachine.blackboard.isHanging; } }
    }
    public override bool needUpdateRootHeight
    {
        [Rva(0xaf9a00)] get { return (int)changeableMotionMode != 1 && !isInBlinkState && !isDisappeared; }
    }
    public Vector2 footMapPosition
    {
        [Rva(0xaf7690)] get { return MapUtil.WorldToMapPos(footMountPoint.m_transform.position); }
    }
    public Vector2 offsetMapPosition
    {
        [Rva(0xaf9b20)] get { var c = moveCursor; if (c == null) { var p = transform.localPosition; return new Vector2(p.x, p.y); } return c.GetLocatorPosition(); }
    }
    public Vector2 stableBlockPosition
    {
        [Rva(0xafa740)] get { if(blocker!=null && m_blockTween!=null && m_blockTween.IsActive())return m_blockPosition;var p=transform.localPosition;return new Vector2(p.x,p.y); }
    }
    public Options options { get; set; }
    public bool isInvalidKilled
    {
        [Rva(0xaf8ac0)] get { return m_isInvalidKilled; }
    }
    public bool isOverrideKillCnt
    {
        [Rva(0xaf8c10)] get { return m_isOverrideKillCnt; }
    }
    public int overrideKillCnt
    {
        [Rva(0xafa030)] get { return m_overrideKillCnt; }
    }
    public HierachyStateMachine<States.State, Enemy, States.Blackboard> stateMachine
    {
        [Rva(0xafa910)] get { return m_stateMachine as HierachyStateMachine<States.State,Enemy,States.Blackboard>; }
    }
    public override bool isFixedRotation
    {
        [Rva(0xaf8450)] get { return _isFixedRotation; }
    }
    public override int initState
    {
        [Rva(0xaf82c0)] get { return 6; }
    }
    public override float delayToRecycle
    {
        [Rva(0xaf6c20)] get { return m_delayToRecycle; }
    }
    public virtual SideTypeIndex sideTypeIndex
    {
        [Rva(0xafa5a0)] get { return _sideTypeIndex; }
    }
    public float delayToBorn
    {
        [Rva(0xaf6ab0)] get { if (!_onlyDelayToBornOnTileStart) return _delayToBorn; if (Map.instance.TryGetTile(gridPosition,out var tile) && (string.Equals(tile.tileKey,"tile_start") || string.Equals(tile.tileKey,"tile_flystart"))) return 0f; return _delayToBorn; }
    }
    public override FP createdTime
    {
        [Rva(0xaf6640)] get { return m_createdTime; }
    }
    public bool isInEnemySide
    {
        [Rva(0xaf88e0)] get { throw new NoImpl(0xaf88e0); }
    }
    public float mass
    {
        [Rva(0xaf92d0)] get { return rigidbody2D.mass; }
    }
    public virtual Vector2 velocity
    {
        [Rva(0xafb250)] get { throw new NoImpl(0xafb250); }
        [Rva(0xafbf10)] set { throw new NoImpl(0xafbf10); }
    }
    public Rigidbody2D rigidbody2D { get; set; }
    public AttackWrapper attackWrapper { get; set; }
    public CombatWrapper combatWrapper { get; set; }
    public Ability lastAttackOrCombatAbility
    {
        [Rva(0xaf8d20)] get { return isInCombat?combatWrapper?.lastAbility:attackWrapper?.lastAbility; }
    }
    public Ability mainCombatAbility
    {
        [Rva(0xaf9120)] get { return combatWrapper?.mainCombat; }
    }
    public EnemySkill lastSkill
    {
        [Rva(0xaf8f50)] get { throw new NoImpl(0xaf8f50); }
    }
    public string deadEffect
    {
        [Rva(0xaf67c0)] get { if(currentMode != null && !string.IsNullOrEmpty(currentMode._overrideDeadEffect)) return currentMode._overrideDeadEffect; return string.IsNullOrEmpty(_deadEffect) ? "common_enemy_die_01" : _deadEffect; }
    }
    public string startEffect
    {
        [Rva(0xafa890)] get { return _startEffect; }
    }
    public float moveSpdTotalScale
    {
        [Rva(0xaf98f0)] get { throw new NoImpl(0xaf98f0); }
    }
    public TracePositionCursor traceTargetCursor
    {
        [Rva(0xafab80)] get { throw new NoImpl(0xafab80); }
    }
    public virtual DirectionCursor cursor
    {
        [Rva(0xaf66c0)] get { return m_cursor; }
    }
    public virtual DirectionCursor moveCursor
    {
        [Rva(0xaf9620)] get { if (alive && usingTraceCursor) { if (m_traceTargetCursor == null) m_traceTargetCursor = new TracePositionCursor(m_cursor.route,m_cursor.snapshot,Vector2.zero,this,false,false,false); return m_traceTargetCursor; } return cursor; }
    }
    public Torappu.Battle.Abilities.BaseTraceTargetAbility traceTargetAbility
    {
        [Rva(0xafab00)] get { return m_traceTargetAbility; }
        [Rva(0xafbe70)] set { m_traceTargetAbility = value; }
    }
    public virtual bool usingTraceCursor
    {
        [Rva(0xafb0e0)] get { if (traceTargetAbility != null && traceTargetAbility.enableTrace) return traceTargetAbility.usingTraceCursor; return m_traceTargetCursor != null && (m_traceTargetCursor.alwaysUsing || !m_traceTargetCursor.isMarkReached); }
    }
    public virtual Entity traceTarget
    {
        [Rva(0xafad70)] get { return traceTargetAbility==null?null:traceTargetAbility.traceTarget; }
    }
    public float frictionFactor
    {
        [Rva(0xaf77a0)] get { float f=m_frictionFactorAdditional+m_frictionFactor;return f>0f?f:0f; }
    }
    public virtual int preloadCnt
    {
        [Rva(0xafa120)] get { return 10; }
    }
    public bool disableSwitchFaceByMove
    {
        [Rva(0xaf6e60)] get { return m_disableSwitchFaceByMove; }
        [Rva(0xafb8e0)] set { m_disableSwitchFaceByMove = value; }
    }
    public bool scaleMoveBySpeed
    {
        [Rva(0xafa420)] get { return _scaleMoveBySpeed; }
    }
    public virtual bool updateHpColor
    {
        [Rva(0xafaff0)] get { return false; }
    }
    public virtual Color hpColor
    {
        [Rva(0xaf7da0)] get { throw new NoImpl(0xaf7da0); }
    }
    public Route originRoute
    {
        [Rva(0xaf9f70)] get { { return m_cachedRoute ?? cursor?.route; } }
    }
    public int originCursorIndex
    {
        [Rva(0xaf9df0)] get { { return cursor == null ? -1 : m_cachedCursorIndex >= 0 ? m_cachedCursorIndex : cursor.cursorIndex; } }
    }
    public Entity asEntity
    {
        [Rva(0xaf5b90)] get { throw new NoImpl(0xaf5b90); }
    }
    public BlockManager blockManager
    {
        [Rva(0xaf5eb0)] get { return m_blockManager; }
    }
    public MotionMode blockMode
    {
        [Rva(0xaf5f30)] get { throw new NoImpl(0xaf5f30); }
    }
    public bool ignoreBlockMode
    {
        [Rva(0xaf8240)] get { return _ignoreBlockMode; }
    }
    public virtual float blockRadiusSquare
    {
        [Rva(0xaf5fb0)] get { throw new NoImpl(0xaf5fb0); }
    }
    public virtual float minBlockDistToTarget
    {
        [Rva(0xaf9520)] get { return 0.5f; }
    }
    public Torappu.Battle.TPhysic2D.TCircle blockCircle
    {
        [Rva(0xaf5d80)] get { throw new NoImpl(0xaf5d80); }
    }
    public IList<Enemy> blockedEnemies
    {
        [Rva(0xaf61d0)] get { return m_blockManager.exposedRawList; }
    }
    public FP defaultBlockRadiusScale
    {
        [Rva(0xaf68f0)] get { throw new NoImpl(0xaf68f0); }
    }
    public bool canBlockEnemies
    {
        [Rva(0xaf63a0)] get { return _specificBlockMask != 0; }
    }
    public SideType blockSideMask
    {
        [Rva(0xaf6050)] get { return _specificBlockMask; }
    }
    [Rva(0xae3ca0)] public void AddPathCostProfile(PathCostProfile profile) { throw new NoImpl(0xae3ca0); }
    [Rva(0xaee450)] public void RemovePathCostProfile(PathCostProfile profile) { throw new NoImpl(0xaee450); }
    [Rva(0xaf29d0)] public void _ClearPathCostProfile() { throw new NoImpl(0xaf29d0); }
    [Rva(0xaef150)] public void SetSpecialBlockCondition(SpecialBlockCondition.Type type, SpecialBlockCondition.BuffKeyPair[] buffKeyPairs, string[] filterTags) { throw new NoImpl(0xaef150); }
    [Rva(0xaeeb70)] public void SetEnemyCombatWrapperInterrupted() { combatWrapper.isCombatInterrupted=true; }
    [Rva(0xae7c60)] public override void GatherHudPluginTypes(List<string> pluginNames) { throw new NoImpl(0xae7c60); }
    [Rva(0xae6720)] public void DontCountAsFinished() { throw new NoImpl(0xae6720); }
    [Rva(0xae9420)] public void MarkUnharmful() { throw new NoImpl(0xae9420); }
    [Rva(0xae67f0)] public void DontLogInEnemyStatsWhenFinished() { throw new NoImpl(0xae67f0); }
    [Rva(0xaeed70)] public void SetExtraMeta(object extraMeta) { throw new NoImpl(0xaeed70); }
    [Rva(0xaf1000)] public void UpdateFrictionFactor(float value) { m_frictionFactor = value; }
    [Rva(0xaee710)] public void RestoreFrictionFactor() { throw new NoImpl(0xaee710); }
    [Rva(0xaf4f80)] public void _UpdateFrictionFactorAdditional(float value) { m_frictionFactorAdditional = value; }
    [Rva(0xaee600)] public bool RestoreCachedRoute() { throw new NoImpl(0xaee600); }
    [Rva(0xaf0820)] public bool TryReassignRouteAndCacheOrigin(Route route) { throw new NoImpl(0xaf0820); }
    [Rva(0xae8900)] public void InterruptLastAbilityIfNot(bool resetCooldown, Ability ability) { { var c = combatWrapper.lastAbility; if (c != null && (ability == null || c != ability)) { c.InterruptIfNot(); if (resetCooldown) c.ResetCooldown(false); } var a = attackWrapper.lastAbility; if (a != null && (ability == null || a != ability)) { a.InterruptIfNot(); if (resetCooldown) a.ResetCooldown(false); } } }
    [Rva(0xaef370)] public virtual void Spawn(LevelData.EnemyData data, EnemyHandBookData handbookData, Scheduler.SchedulerSnapshot snapshot, Route route, Options options) { this.options = options; mapLayer = snapshot.mapLayer; Init(data, handbookData, snapshot, route); if (route.motionMode != data.motion) ChangePathMotionMode(data.motion); Born(); }
    [Rva(0xae51c0)] public override void Born() { if(originTile != null && originTile.gridPosition != GridPosition.ZERO && originTile.isHidden){_UpdateCurrentTile(true);return;} base.Born(); }
    [Rva(0xae81c0)] public override float GetModeRangeRadius(UnitMode mode) { return defaultRangeRadius; }
    [Rva(0xae7f10)] public override Torappu.Battle.Abilities.AbstractBasicAttack GetCurrentAttackOrCombatAbility() { throw new NoImpl(0xae7f10); }
    [Rva(0xaece60)] public override void PlayAudioSignal(string ev, bool ignorePredefined) { string key="enemy"; if((string.Equals(ev,"ON_UNIT_BORN") && (_audioSignalUseId || !string.IsNullOrEmpty(_startEffect))) || (string.Equals(ev,"ON_UNIT_DEAD")&&(_audioSignalUseId || !string.IsNullOrEmpty(_deadEffect)))){if(data!=null)key=data.key;}BattleController.PlayAudioAtPos(ev,key,worldPosition,this); }
    [Rva(0xaf0500)] public override bool TryHookAudio(string signal, string subSignal, out string newSignal, out string newSubsignal) { if (animator != null) return animator.TryHookAudio(signal, subSignal, out newSignal, out newSubsignal); newSignal = null; newSubsignal = null; return false; }
    [Rva(0xae5c90)] public override bool CheckHasFilterTag(string enemyTag) { return enemyTags!=null && System.Array.IndexOf(enemyTags,enemyTag)>=0; }
    [Rva(0xaefa30)] public bool TriggerEnemySkill(Ability ability, Entity target, EnemySkill skill, bool assignCombatAbility) { if(attackWrapper!=null&&isInAttackState&&skill.CheckFamilyMask((Ability.FamilyGroup)0)){attackWrapper.AssignAbility(ability,target,skill);return attackWrapper.Cast(out m_attackAbilityCasted,null,true);}if(combatWrapper!=null&&isInCombatState&&skill.CheckFamilyMask((Ability.FamilyGroup)1)){if(assignCombatAbility)combatWrapper.AssignAbility(ability);return combatWrapper.CastWithAssignedSkill(ability,target,skill);}if(attackWrapper!=null&&skill.CheckFamilyMask((Ability.FamilyGroup)0)&&stateMachine.currentState!=null&&stateMachine.currentState.CheckSwitchOut((int)States.State.ATTACK)){attackWrapper.AssignAbility(ability,target,skill);stateMachine.SwitchState(States.State.ATTACK);return true;}return false; }
    [Rva(0xae5b80)] public bool CheckEnemySkillAffecting() { throw new NoImpl(0xae5b80); }
    [Rva(0xae6e10)] public override Entity FetchHost() { throw new NoImpl(0xae6e10); }
    [Rva(0xae5aa0)] public bool CheckBlockable(IBlocker blocker) {
        return !m_blocker.isValid && blocker.CheckInBlockRange(this, 0f) && CheckBlockableWithoutCheckRange(blocker);
    }
    [Rva(0xae58b0)] public bool CheckBlockableWithoutCheckRange(IBlocker blocker) {
        if (!alive || !hasCombat || isBlockFree || !_CheckMotionModeBlockable(blocker))
            return false;
        return specialBlockCondition == null || specialBlockCondition.CheckBlockable(blocker.asEntity, this);
    }
    [Rva(0xaf25a0)] public bool _CheckMotionModeBlockable(IBlocker blocker) { return blocker.ignoreBlockMode || changeableMotionMode==blocker.blockMode; }
    [Rva(0xaf27d0)] public bool _CheckSpecialBlockCondition(IBlocker blocker) { throw new NoImpl(0xaf27d0); }
    [Rva(0xaedf40)] public bool RegisterBlocker(IBlocker blocker, Vector2 offset) { if(m_blocker.isValid || !blocker.CheckInBlockRange(this,0f) || !CheckBlockableWithoutCheckRange(blocker))return false;m_blocker=blocker.asEntity;EmitEvent(Event.ON_BLOCKEE_CHANGED);buffContainer.OnOwnerBlockeeChanged();var p=blocker.mapPosition;_MoveToBlockPosition(new Vector2(p.x+offset.x,p.y+offset.y));return true; }
    [Rva(0xaf0e10)] public void UnregisterBlocker(IBlocker blocker) { if(m_blocker==(ObjectPtr<Entity>)blocker.asEntity){m_blocker=(Entity)null;EmitEvent(Event.ON_BLOCKEE_CHANGED);buffContainer.OnOwnerBlockeeChanged();} }
    [Rva(0xae9eb0)] public void OnBlockVolumeChanged() { throw new NoImpl(0xae9eb0); }
    [Rva(0xae9070)] public virtual void KnockBack(Vector2 direction, float force, bool changeFaceByDirection) { throw new NoImpl(0xae9070); }
    [Rva(0xae63b0)] public void DisableCurrentStillPull() { throw new NoImpl(0xae63b0); }
    [Rva(0xae3f10)] public virtual bool BeginPull(BObject source, Vector2 direction, float force) { if(!alive||isUnbalanceImmune)return false;m_pullSources.Add(source);rigidbody2D.AddForce(-direction*force,ForceMode2D.Force);stateMachine.blackboard.UpdateUnbalanceProtectTime();stateMachine.SwitchState(States.State.UNBALANCE);if(source is Projectile p&&p.source!=null)p.source.buffContainer.OnMakeEnemyUnbalanced(this);else if(source is Entity e&&e!=null)e.buffContainer.OnMakeEnemyUnbalanced(this);return true; }
    [Rva(0xaef590)] public bool StillPull(BObject source, Vector2 direction, float force) { if(!alive||isUnbalanceImmune||!isUnbalanced)return false;if(source!=null&&m_disabledPullSources.Contains(source))return false;rigidbody2D.AddForce(-direction*force,ForceMode2D.Force);return true; }
    [Rva(0xaefd40)] public bool TryEarlyStopPull(BObject source) { _RemoveInvalidPullSources();if(m_pullSources.count!=1||m_pullSources[0]!=(ObjectPtr<BObject>)source)return false;rigidbody2D.velocity=Vector2.zero;return true; }
    [Rva(0xae68c0)] public virtual void EndPull(BObject source) { m_pullSources.Remove(source);m_disabledPullSources.Remove(source);if(m_pullSources.isEmpty && isUnbalanced)stateMachine.Tick((FP)0);if(source is Projectile p && p.source!=null)p.source.buffContainer.OnEndPulling(this); }
    [Rva(0xae6c60)] public virtual bool FallDown(Tile tile, MotionMode mode) { if(!_allowFalldownWhenReborn&&!alive||!aliveOrReborn||changeableMotionMode!=mode||tile!=m_currentTile)return false;buffContainer.OnBeforeFallDown();stateMachine.SwitchState(States.State.FALLDOWN);FinishMe((FinishReason)3);return true; }
    [Rva(0xaeb400)] public override void OnMotionModeChanged(MotionMode oldMode, MotionMode newMode) { base.OnMotionModeChanged(oldMode, newMode); var tile = rootTile; if (tile != null) tile.OnEnemyMotionModeChanged(this, oldMode, newMode); }
    [Rva(0xae5f20)] public bool CheckReadyToFallDown() { throw new NoImpl(0xae5f20); }
    [Rva(0xaed090)] public void PlayMoveAnim() { if(!ContainsAnimation("Move",false)){PlayAnimation("Idle",(float)animSlowDown);return;} if(_keepMoveAnimScale){PlayAnimation("Move",(float)animSlowDown);return;} float speed = _scaleMoveBySpeed ? moveSpeed : (float)(attributes.GetValue(AttributeType.MOVE_SPEED)/attributes.GetRawValue(AttributeType.MOVE_SPEED)); float ratio=(float)animSlowDown*speed; float dx=_scaleMoveAnimationRange.x-Vector2.zero.x,dy=_scaleMoveAnimationRange.y-Vector2.zero.y; if(9.9999994e-11f <= dy*dy+dx*dx) ratio=MathUtil.Clamp(ratio,_scaleMoveAnimationRange.x,_scaleMoveAnimationRange.y); PlayAnimation("Move",ratio); }
    [Rva(0xaf4420)] public void _RemoveInvalidPullSources() { for(int i=m_pullSources.count-1;i>=0;--i)if(!m_pullSources[i].isValid)m_pullSources.RemoveAt(i);for(int i=m_disabledPullSources.count-1;i>=0;--i)if(!m_disabledPullSources[i].isValid)m_disabledPullSources.RemoveAt(i); }
    [Rva(0xaef280)] public bool SetStruggling(bool struggling) { throw new NoImpl(0xaef280); }
    [Rva(0xaeeae0)] public void SetCanNotExit(bool canNotExit) { m_canNotExit = canNotExit; }
    [Rva(0xae47f0)] public bool Blink(float distance, float hideTime, bool blinkUseAnimTime, bool withoutSwitchToBlinkState, bool skipDisappearCheckpoint) { throw new NoImpl(0xae47f0); }
    [Rva(0xae43f0)] public bool BlinkWithDirection(Vector2 pos, Vector2 direction, float hideTime, bool blinkUseAnimTime) { throw new NoImpl(0xae43f0); }
    [Rva(0xae4d40)] public bool Blink(GridPosition grid, bool switchState) { throw new NoImpl(0xae4d40); }
    [Rva(0xaee870)] public void SetBodyColor(Color newColor) { throw new NoImpl(0xaee870); }
    [Rva(0xae78f0)] public void ForceSetPositionByWorldCoords(Vector2 targetPos) { throw new NoImpl(0xae78f0); }
    [Rva(0xae4630)] public void BlinkWithoutSwitchToBlinkState(float distance, bool skipDisappearCheckpoint) { throw new NoImpl(0xae4630); }
    [Rva(0xae4260)] public void BlinkToGridPositionWithoutSwitchToBlinkState(GridPosition grid) { throw new NoImpl(0xae4260); }
    [Rva(0xaf0240)] public bool TryGetDistanceToNextCheckpoint(out float distance) { throw new NoImpl(0xaf0240); }
    [Rva(0xaf0160)] public bool TryGetDistanceToMapPosInCheckpointsAhead(GridPosition gridPos, out float distance) { throw new NoImpl(0xaf0160); }
    [Rva(0xae62a0)] public void ClearTraceIfExist() { throw new NoImpl(0xae62a0); }
    [Rva(0xaed9e0)] public void ReassignRoute(Route route, int cursorIndex) { throw new NoImpl(0xaed9e0); }
    [Rva(0xaed810)] public void ReassignRouteEndPointOnly(bool reverToDefault, GridPosition endGridPos) { throw new NoImpl(0xaed810); }
    [Rva(0xaede00)] public void ReconstructRoute(GridPosition endGridPos, RouteData.CheckpointData[] checkPointDataArray) { throw new NoImpl(0xaede00); }
    [Rva(0xaedab0)] public void ReconstructRouteWithTargetGridMove(GridPosition targetPosition, Vector2 offset) { throw new NoImpl(0xaedab0); }
    [Rva(0xaef890)] public void TransportInternal(Vector2 dir, Route route, int cursorIndex, Vector2 targetPos) { throw new NoImpl(0xaef890); }
    [Rva(0xaf03b0)] public bool TryGetNextAppearCheckpoint(out int nextAppearCp, out Vector2 mapPos) { throw new NoImpl(0xaf03b0); }
    [Rva(0xaef790)] public void SwitchToDeadState() { throw new NoImpl(0xaef790); }
    [Rva(0xae9340)] public void LogRuntimeSnapshotIfNot() { if (m_runtimeSnapshotTimer.isValid) BattleController.instance.logger.LogEnemyRuntimeSnapshot(this); m_runtimeSnapshotTimer.m_remainingTime = -1; m_runtimeSnapshotTimer.m_periodTime = -1; }
    [Rva(0xaed4e0)] public override void PopulateSnapshotToHashBuilder(HashCodeBuilder builder) { throw new NoImpl(0xaed4e0); }
    [Rva(0xaed5a0)] public override void PopulateSnapshotToStrBuilder(System.Text.StringBuilder builder) { throw new NoImpl(0xaed5a0); }
    [Rva(0xae7a80)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xae7a80); }
    [Rva(0xae83b0)] public virtual void Init(LevelData.EnemyData data, EnemyHandBookData handbookData, Scheduler.SchedulerSnapshot snapshot, Route route) {
        m_createdTime = BattleController.fixedPlayTime;
        var sideMask = (SideType)Misc.IndexConvertToBinaryMask((int)sideTypeIndex);
        PreInit(sideMask, PlayerSide.DEFAULT);
        _AssignData(data, handbookData);
        var offset = route.GetSpawnOffset();
        m_routeSpawnPosition = route.m_data.startPosition; m_routeEndPosition = route.m_data.endPosition; // The second statement was missing from the reference
        var attributesData = data.attributes;
        var motion = route.motionMode;
        var spawn = route.GetSpawnPosition();
        float height = _height;
        var sp = data.spData == null ? SpData.GetDefault() : SpData.CreateFrom(data.spData, null);
        base.Init(attributesData, sideMask, PlayerSide.DEFAULT, motion, offset + spawn, height, sp);
        m_cursor = new DirectionCursor(route, snapshot, -offset, this, false, false, false, _alwaysCheckCurrentPoint);
        m_traceTargetCursor = null;
        if (Torappu.Config.DynamicConfig.instance.enableDelayUpdateTileForEnemy)
        {
            Map.instance.TryGetTile(gridPosition, out m_currentTile);
            if (m_currentTile != null)
                _UpdatePlayerSideAndMapLayer();
        }
        else
            _UpdateCurrentTile(false);
    }
    [Rva(0xae5530)] public override void ChangePathMotionMode(MotionMode mode) { base.ChangePathMotionMode(mode);var data=m_cursor?.route?.m_data;if(data==null)return;var rd=new RouteData();rd.motionMode=mode;rd.startPosition=gridPosition;rd.endPosition=data.endPosition;rd.spawnOffset=Vector2.zero;rd.checkpoints=data.checkpoints;rd.visitEveryCheckPoint=true;var route=BattleController.instance.scheduler.GenerateRuntimeRoute(rd);int idx=m_cursor.cursorIndex;m_cursor=new DirectionCursor(route,m_cursor.snapshot,Vector2.zero,this,false,false,false,false);m_cursor.AssignHostRouteProgress(idx); }
    [Rva(0xaeb980)] public override void OnReset() { base.OnReset();m_createdTime=(FP)0;if(m_moveController!=null)m_moveController.Reset(this);m_blocker=(Entity)null;m_currentTile=null;m_oldTile=null;m_blockTween=null;m_blockPosition=Vector2.zero;m_contDirAfterEnd=Vector2.zero;m_pullSources.Clear();m_disabledPullSources.Clear();m_managedProjectiles.Clear();m_lastMoveDirVec=Vector2.zero;m_currentSubTiles.Clear();m_blockVolumeAddition=0;m_disableSwitchFaceByMove=false;m_blinkHideUIFlag=false;m_alwaysShowHpFlag=_alwaysShowHp;m_heightCtrl.Reset(this);m_fearController.m_owner=this;m_attractController.m_owner=this;m_groundBoundController.Reset(this);m_blockManager.Reset();m_fogHideUIFlag=false;m_forceHideUIFlag=false;m_showSpUIFlag=false;disableUIHud=false;m_isInvalidKilled=false;m_delayToRecycle=1f;m_changealeSpecialBlockCondition=null;m_hostUid=0;m_runtimeSnapshotTimer.MarkInvalid();m_cachedRoute=null;m_cachedCursorIndex=-1;if(attackWrapper!=null)attackWrapper.Reset();if(combatWrapper!=null)combatWrapper.Reset();if(_hideShadowOnReset)EnableShadow(false);m_canNotExit=_canNotExit; }
    [Rva(0xaea0a0)] public override void OnBorn()
    {
        base.OnBorn();
        OnLocate();
        m_moveController.OnStart();
        if (!_dontSetEnemyFaceByCursorWhenBorn) FaceTo(moveCursor.GetNextDirection(), true, false);
        if (data != null && data.isBoss) BattleController.instance.OnBossEnter(this);
        m_totalMoveDist = 0f;
        m_totalMoveDistSampleAtTime = FP.Zero;
        m_updatePosTickerElapsedTime = FP.Zero;
        m_totalMoveDistInvalidSampleCount = 0;
        m_posInLastFrame = mapPosition;
        m_updatePosTicker.Reset(true);
        m_traceTargetAbility = TryFindFirstAttachedAbility<Abilities.BaseTraceTargetAbility>(string.Empty);
        using (LevelScript.EventParams.Allocate(out var args))
        {
            args.SetSender(id);
            args.SetReceiver(id);
            args.SetValue("enemy_ptr", new EnemyPtr(this));
            BattleController.instance.levelScriptEventManager.RaiseLevelEvent("EnemyPtrTest", args);
        }
        BattleController.instance.logger.OnEnemyBorn(data);
    }
    [Rva(0xae82b0)] public void InitFaceTo() { { if (!_dontSetEnemyFaceByCursorWhenBorn) FaceTo(moveCursor.GetNextDirection(), true, false); } }
    [Rva(0xaeb590)] public override void OnReborn(RebornData data) { m_rebornData=data;m_totalMoveDist=0f;m_totalMoveDistSampleAtTime=FP.Zero;m_updatePosTickerElapsedTime=FP.Zero;m_totalMoveDistInvalidSampleCount=0;DoFakeDeath(data);stateMachine.SwitchState(States.State.REBORN); }
    [Rva(0xaee790)] public override void SetBodyAndFaceDirection(Vector2 direction, bool force) { SetBodyDirectionWithPolicy(direction,force);FaceTo(direction,force,false); }
    [Rva(0xaf06c0)] public override bool TryIgnoreEffect(string originEffectKey) { return animator != null && animator.TryIgnoreEffect(originEffectKey); }
    [Rva(0xaea7d0)] public override void OnFaceChanged(Vector2 newDir, Vector2 oldDir, bool force, bool isIdle) { if (!isStunned) { base.OnFaceChanged(newDir, oldDir, force, isIdle); SetBodyDirectionWithPolicy(newDir, force); } }
    [Rva(0xaee970)] public void SetBodyDirectionWithPolicy(Vector2 dir, bool force) { if (bodyDirectionPolicy == BodyDirectionPolicy.DEFAULT_FOUR_WAYS) SetBodyDirection(dir,force); else if (bodyDirectionPolicy == BodyDirectionPolicy.LEFT_OR_RIGHT) SetBodyDirection(faceLOrR,force); }
    [Rva(0xaea610)] public override void OnDisappearChanged(bool newValue) { if(newValue)stateMachine.SwitchState(States.State.DISAPPEAR);else FaceTo(_CalculateFaceDirection(moveCursor.GetNextDirection()),true,false);eventPool.Emit((Event)0x17,newValue); }
    [Rva(0xaebf70)] public override void OnSwitchMode(UnitMode next, UnitMode last, bool restartFSM) { base.OnSwitchMode(next,last,restartFSM); for (int i=0; i < m_skills.Count; ++i) { var s=m_skills[i]; if (s.isRoot) continue; if (s.parentMode == next) s.Attach(); else if (s.parentMode == last) s.Detach(); } }
    [Rva(0xaeae40)] public override void OnHpZero(bool noSource, bool skipReborn) {
        if (stateMachine.currentStateId == (int)States.State.REBORN && !BattleController.instance.isCooperateMode)
            return;
        if (stateMachine.currentStateId == (int)States.State.REBORN && BattleController.instance.isCooperateMode)
        {
            var mode = BattleController.instance.gameMode as GameMode.GameModeFactory.CooperateGameMode;
            if (mode == null || !mode.skipRestStage)
                return;
        }
        base.OnHpZero(noSource, skipReborn);
    }
    [Rva(0xae9750)] public override void OnAttributeDirty(AttributeType attributeType, FP oldValue) {
        base.OnAttributeDirty(attributeType, oldValue);
        if (attributeType == AttributeType.BLOCK_CNT)
        {
            m_blockManager.UpdateBlockees(this);
            buffContainer.OnBlockCntChanged();
            if (blockCnt == 0)
                ReleaseBlock();
            return;
        }
        if ((attributeType == AttributeType.MOVE_SPEED || attributeType == AttributeType.SLOW_DOWN) &&
            stateMachine.currentStateId == (int)States.State.MOVE && stateMachine.currentState is States.MoveState move)
            move.UpdateMoveAnimation();
    }
    [Rva(0xae6330)] public override StateMachine ConstructStateMachine() { throw new NoImpl(0xae6330); }
    [Rva(0xae7020)] public override void FinishMe(FinishReason reason) { if((int)reason==2 || (int)reason==8)stateMachine.SwitchState(States.State.DEAD);LogRuntimeSnapshotIfNot();if(!options.noLogInEnemyStatsWhenFinished)BattleController.instance.logger.OnEnemyFinish(data,options,reason);if(IfReasonIsDeath(reason)){var src=context.m_source.Peek() as Character;var projectile=context.m_projectile.Peek();var ability=context.m_ability.Peek();var db=ExtraBattleLogDB.instance;var ids=m_ExtraLogIds;string srcId=src!=null?src.realId:string.Empty;string mode=src!=null?HGString.Int2Str(src.currentModeIndex):string.Empty;var enemyId=id;var tags=enemyTags==null || enemyTags.Length==0?new List<string>():new List<string>(enemyTags);string way=HGString.Enum2Str(data.applyWay);string proj=projectile!=null?projectile.originalKey:string.Empty;string name=ability!=null?ability.extraDataId:string.Empty;string level=string.IsNullOrEmpty(HGString.Enum2Str(data.levelType))?string.Empty:HGString.Enum2Str(data.levelType);db.FetchLoggerIds(ids,ExtraLogType.DEATHDETAIL,srcId,mode,enemyId,tags,way,proj,name,level);BattleController.instance.logger.LogExtraBattleInfoAddCount(ExtraLogType.DEATHDETAIL,m_ExtraLogIds);}base.FinishMe(reason);BattleController.instance.OnEnemyFinished(this,reason); }
    [Rva(0xae6490)] public override void DoFakeDeath(RebornData rebornData) { ReleaseBlock();base.DoFakeDeath(rebornData); }
    [Rva(0xae6590)] public override void DoReborn(RebornData data) { base.DoReborn(data);for(int i=0;i<m_skills.Count;i++)m_skills[i].Init();stateMachine.Start(0);BattleController.instance.OnEnemyRebornAfterFakeDeath(this); }
    [Rva(0xaf3b00)] public virtual Vector2 _MoveByRoute(float deltaTime, out bool isHanging) { return _MoveByCursor(moveCursor, deltaTime, out isHanging); }
    [Rva(0xaf3ce0)] public virtual Vector2 _MoveInFearArea(float deltaTime, out bool isHanging) { return _MoveByCursor(m_fearController.m_fearCursor ?? moveCursor,deltaTime,out isHanging); }
    [Rva(0xaf3be0)] public virtual Vector2 _MoveInAttractArea(float deltaTime, out bool isHanging) { return _MoveByCursor(m_attractController.m_attractCursor ?? moveCursor, deltaTime, out isHanging); }
    [Rva(0xaf4170)] public void _MoveToFixedDirection(Vector2 direction, FP deltaTime) { throw new NoImpl(0xaf4170); }
    [Rva(0xaf33d0)] public Vector2 _MoveByCursor(DirectionCursor cursor, float deltaTime, out bool isHanging) {
        if (isActuallyGroundBound)
        {
            isHanging = true;
            return Vector2.zero;
        }
        var grid = gridPosition;
        Vector2 direction, remaining;
        if (!Map.instance.CheckGridValid(grid))
        {
            direction = Map.instance.GetDirectionToGoBackFromInvalidPos(grid);
            var current = mapPosition;
            SetPosition(direction * moveSpeed * deltaTime + current);
            isHanging = MathUtil.IsZero(direction);
            remaining = Vector2.one;
        }
        else if (cursor.PredictReached(moveSpeed * deltaTime, out direction, out var nextPos))
        {
            remaining = nextPos - mapPosition;
            SetPosition(nextPos);
            DeterministicUtil.ProcessVectorByDeterministic(ref remaining);
            isHanging = MathUtil.IsZero(direction) || MathUtil.IsZero(remaining);
        }
        else
        {
            remaining = nextPos - mapPosition;
            direction = cursor.GetNextDirection();
            var delta = m_moveController.CalculateMoveDelta(direction, deltaTime, out isHanging);
            var dest = GridPosition.FromVectorPosition(delta + mapPosition);
            if (grid != dest && !Map.instance.CheckPassable(pathMotionMode, dest))
            {
                Vector2 center = dest.asLocalPosition;
                var normal = (center - mapPosition).normalized;
                float dot = delta.x * normal.x + delta.y * normal.y;
                delta -= (dot + dot) * normal;
            }
            SetPosition(mapPosition + delta);
            direction = MathUtil.NormalizeDirectionSafely(direction, 1e-05f);
        }
        if (!m_disableSwitchFaceByMove && !MathUtil.IsZero(direction) && remaining.sqrMagnitude > 0.0625f)
            FaceTo(_CalculateFaceDirection(direction), false, false);
        m_lastMoveDirVec = direction;
        return direction;
    }
    [Rva(0xaee300)] public void ReleaseFromBlocker() { if (m_blocker.isValid && m_blocker.Lock().AsValidIBlocker(out var b)) b.blockManager.RemoveBlockee(b,this); if (m_blockTween != null) m_blockTween.Kill(false); }
    [Rva(0xaf4600)] public void _ResetPhysicsStatus() { rigidbody2D.velocity=Vector2.zero;rigidbody2D.Sleep();if(BattleController.isDeterministic)rigidbody2D.WakeUp();if(m_nonTriggerCollider!=null && onlyCollideWhenUnbalance)m_nonTriggerCollider.enabled=false;m_pullSources.Clear();m_disabledPullSources.Clear();m_frictionFactor=1f;stateMachine.blackboard.m_unbalanceProtectDueTime=(FP)0; }
    [Rva(0xaf4320)] public void _ReactivateMainTriggerCollider() { if(m_mainTriggerCollider==null||!m_mainTriggerCollider.enabled)return;m_mainTriggerCollider.enabled=false;m_mainTriggerCollider.enabled=true; }
    [Rva(0xaf48b0)] public bool _SearchAttackTarget() { return canUseAtkOrCbt && attackWrapper.SearchTarget(); }
    [Rva(0xaf2f40)] public void _InitCurrentTile() { throw new NoImpl(0xaf2f40); }
    [Rva(0xaf5010)] public void _UpdatePlayerSideAndMapLayer() { mapLayer = m_currentTile.mapLayer; playerSide = BattleController.instance.gameMode.GetPlayerSideOnMap(this,m_currentTile); }
    [Rva(0xaf23f0)] public bool _CheckEnemyCanExit() { throw new NoImpl(0xaf23f0); }
    [Rva(0xaf0f70)] public void UpdateCurrentTile(bool force) { { _UpdateCurrentTile(force); } }
    [Rva(0xaf0300)] public EnemySkill TryGetFirstAttachedSkill(string skillName) { throw new NoImpl(0xaf0300); }
    [Rva(0xaf4960)] public void _UpdateCurrentTile(bool force) { var tile=Map.instance.GetTile(gridPosition); if(!force && !(tile != m_currentTile)) return; if(m_currentTile != null) m_currentTile.RemoveEnemy(this); var old=m_currentTile; m_currentTile=tile; if(m_currentTile != null){m_currentTile.AddEnemy(this);if(m_currentTile != null){var layer=mapLayer;_UpdatePlayerSideAndMapLayer();if(layer!=mapLayer)EmitEvent(Event.ON_MAP_LAYER_CHANGED);OnRootTileChanged(m_currentTile,old);if(m_currentTile!=null)m_frictionFactorAdditional=m_currentTile.additionalFriction;}} if(_locateRange==null)return; foreach(var t in m_currentSubTiles) if(t!=null)t.RemoveEnemy(this);m_currentSubTiles.Clear();var tiles=_locateRange.FindTiles(Vector2.zero,null); if(tiles==null)return;for(int i=0;i<tiles.Count;++i){var t=tiles[i];if(t!=null && t!=m_currentTile){t.AddEnemy(this);m_currentSubTiles.Add(t);}} }
    [Rva(0xaf2a70)] public bool _CursorNeedCheckReached(CursorType cursor) { throw new NoImpl(0xaf2a70); }
    [Rva(0xaeeeb0)] public void SetHeightDirectly(float height, bool isDirectly) { SetHeight(height,false);if(isDirectly)m_heightCtrl.SetEnemyHeight(height);if(m_spineAnimator!=null)m_spineAnimator.UpdateBaseline(); }
    [Rva(0xaf2e10)] public float _GetRootTileDeltaHeight() { return rootTile != null ? rootTile.GetDynamicPositionDelta().z : 0f; }
    [Rva(0xaef090)] public override void SetHeight(float height, bool isInit) { throw new NoImpl(0xaef090); }
    [Rva(0xaeec00)] public void SetEnemyHeightOffset(float offset, bool instant, bool isSet) { throw new NoImpl(0xaeec00); }
    [Rva(0xae3d90)] public void AdjustEnemyHeightByInitial(float offset, bool instant) { throw new NoImpl(0xae3d90); }
    [Rva(0xaef000)] public void SetHeightImmediatelyChange() { throw new NoImpl(0xaef000); }
    [Rva(0xaeecd0)] public void SetEnemyLevitateOffset(float offset) { throw new NoImpl(0xaeecd0); }
    [Rva(0xae8c50)] public bool IsHanging() { throw new NoImpl(0xae8c50); }
    [Rva(0xae8dd0)] public override bool IsStayStill() { if(isInMoveState && (!stateMachine.isRunning || !(stateMachine.currentState is States.MoveState m) || !m.isHanging))return false;return !isInBlinkState && !isUnbalanced && m_stateMachine.currentStateId!=(int)States.State.BORN && !isInRebornState; }
    [Rva(0xaebe80)] public virtual void OnRootTileChanged(Tile newTile, Tile oldTile) { m_oldTile = oldTile; EmitEvent(Event.ON_ENEMY_ROOT_TILE_CHANGED, newTile); buffContainer.OnOwnerRootTileChanged(newTile); }
    [Rva(0xaed410)] public virtual void PlayUnbalanceAnimation() { PlayAnimation("Default",false,1f,false); }
    [Rva(0xae94f0)] public void ModifySpUIFlag(bool isShow) { m_showSpUIFlag = isShow; }
    [Rva(0xaf1090)] public void UpdateMoveAnimation() { throw new NoImpl(0xaf1090); }
    [Rva(0xaf3de0)] public void _MoveToBlockPosition(Vector2 mapPos) {
        m_blockPosition = mapPos;
        if (BattleController.isDeterministic)
        {
            m_blockTween = BattleController.StartBattleTween(mapPosition, __MoveToBlockPosition_b__491_0, mapPos, (FP)0.2f)
                .OnStop(__MoveToBlockPosition_b__491_1).Play();
            return;
        }
        var tween = DG.Tweening.DOTween.To(__MoveToBlockPosition_b__491_2, __MoveToBlockPosition_b__491_3, mapPos, 0.2f);
        var target = DG.Tweening.TweenSettingsExtensions.SetTarget(tween, this);
        var onKill = DG.Tweening.TweenSettingsExtensions.OnKill(target, __MoveToBlockPosition_b__491_4);
        m_blockTween = DOTweenWrapper.Wrap(BattleUtil.Deprecated_PlayTweenInBattle(onKill));
    }
    [Rva(0xae6b80)] public void FaceToCalculateDirection(Vector2 moveDir) { throw new NoImpl(0xae6b80); }
    [Rva(0xaed740)] public void ReachExit() { throw new NoImpl(0xaed740); }
    [Rva(0xae7800)] public override void FinishWithReachExit(bool switchState) { throw new NoImpl(0xae7800); }
    [Rva(0xaf2140)] public Vector2 _CalculateFaceDirection(Vector2 moveDir) { if (_useMoveDirAsFaceDir) return moveDir; if (MapUtil.CheckAlmostVertical(moveDir) && !BattleController.isDeterministic) moveDir = CameraController.instance.WorldToViewportDirectionV2(transform.position, moveDir); if (!MapUtil.CheckAlmostVertical(moveDir)) return moveDir; var turn = moveCursor.GetNextTurn(moveDir); if (!MathUtil.IsZero(turn)) moveDir = turn; return moveDir; }
    [Rva(0xaf28b0)] public bool _CheckUseIdForAudioSignal(string ev) { throw new NoImpl(0xaf28b0); }
    [Rva(0xaf1170)] public void _AssignData(LevelData.EnemyData data, EnemyHandBookData handbookData) { throw new NoImpl(0xaf1170); }
    [Rva(0xaf17d0)] public void _AssignSkill(IList<LevelData.EnemyData.ESkillData> skillsData) {
        var byKey = new Dictionary<string, LevelData.EnemyData.ESkillData>();
        if (skillsData != null)
        {
            for (int i = 0; i < skillsData.Count; ++i)
                if (!string.IsNullOrEmpty(skillsData[i].prefabKey))
                    byKey[skillsData[i].prefabKey.ToLower()] = skillsData[i];
        }
        m_skills.Clear();
        for (int i = 0; i < m_allSkills.Length; ++i)
        {
            if (byKey.TryGetValue(m_allSkills[i].skillKey.ToLower(), out var skillData))
            {
                m_allSkills[i].AssignData(skillData, this);
                m_skills.Add(m_allSkills[i]);
            }
            else
                m_allSkills[i].isEnabled = false;
        }
        __c.__9__498_0 ??= new Comparison<EnemySkill>(__c.__9.__AssignSkill_b__498_0);
        LegacySortUtil.LegacySort(m_skills, __c.__9__498_0);
    }
    [Rva(0xaf1d20)] public void _AssignTalent(Blackboard talentBlackboard) { for(int i=0;i<talents.Length;++i){var b=new Blackboard(); if(talentBlackboard!=null){if(string.IsNullOrEmpty(talents[i].talentKey)){b.Assign(talentBlackboard);}else{b.AssignByPrefix(talentBlackboard,string.Format("{0}.",talents[i].talentKey));b.AssignValueStrByPrefix(talentBlackboard,string.Format("{0}.",talents[i].talentKey));}} if(b.TryGetBool("enemy_talent_disabled",out bool disabled)&&disabled){talents[i].MarkInvalid();GameObjectUtil.SetActiveIfNecessary(talents[i].gameObject,false);}else{var td=new TalentData();td.blackboard=b;td.rangeId=b.GetStringOrDefault("range_id",null,false);talents[i].AssignData(td,this,UnitDataFlowConfig.Delta.NULL);}} }
    [Rva(0xaf2c30)] public int _GetDefaultModeIndex() { int chosen=0,count=0;for(int i=0;i<talents.Length;++i){var talent=talents[i];if(talent.isValidRootTalent && talent.defaultModeIndex>=0 && talent.defaultModeIndex<_modes.Length){chosen=talent.defaultModeIndex;++count;}} if(count>1)DLog.LogError("There should be at most **ONE** talent which specified defaultModeIndex, but actually are: "+count.ToString());return chosen; }
    [Rva(0xae7cf0)] public override Blackboard GetAttackBlackboard(UnitMode mode) { Blackboard result = null; for (int i=0; i<talents.Length; ++i) { if (!talents[i].CheckRootOrValidModeTalent(mode)) continue; var next=talents[i].GenerateAttackBlackboard(mode); if (result == null) result=next; else result.Assign(next); } return result; }
    [Rva(0xaefed0)] public bool TryFindFirstEnabledEnemySkill(string skillKey, out EnemySkill skillFound, bool checkActivate) { for(int i=0;i<CollectionExtensions.SafeCount(m_skills);i++){var s=m_skills[i];if(checkActivate&&!s.gameObject.activeInHierarchy)continue;if(s.skillKey==skillKey){skillFound=s;return true;}}skillFound=null;return false; }
    [Rva(0xae98f0)] public override void OnAwake() { base.OnAwake(); if (_animator != null && m_spineAnimator == null) m_spineAnimator = _animator as SpineAnimator; _InitPhysics(); m_allSkills = GetComponentsInChildren<EnemySkill>(true); for (int i=0; i<_modes.Length; ++i) { var skills = _modes[i].GetComponentsInChildren<EnemySkill>(true); for (int j=0; j<skills.Length; ++j) skills[j].SetParentMode(_modes[i]); } m_moveController = GetComponent<MoveController>(); attackWrapper = new AttackWrapper(this); combatWrapper = new CombatWrapper(this); }
    [Rva(0xaeafd0)] public override void OnInit(float initHeight) { base.OnInit(initHeight);m_heightCtrl.OnInit(initHeight);m_fearController.OnInit();m_attractController.OnInit();m_groundBoundController.OnInit();for(int i=0;i<m_skills.Count;++i){m_skills[i].Init();if(m_skills[i].isRoot)m_skills[i].Attach();}for(int i=0;i<talents.Length;++i){var t=talents[i];if(t.CheckRootOrValidModeTalent(currentMode))t.Attach(this);else talents[i].gameObject.SetActive(false);}if(BattleController.instance.gameMode.enableEnemyRuntimeSnapshot)m_runtimeSnapshotTimer.Reset((FP)RandomUtil.Range(LOG_RUNTIME_SNAPSHOT_PERIOD_RANGE.x,LOG_RUNTIME_SNAPSHOT_PERIOD_RANGE.y),true); }
    [Rva(0xaea8e0)] public override void OnFinish(FinishReason reason) {
        base.OnFinish(reason);
        using (LevelScript.EventParams.Allocate(out var args))
        {
            args.SetSender(id);
            args.SetReceiver(id);
            BattleController.instance.levelScriptEventManager.RaiseLevelEvent(GameLevelEvent.ON_ANY_ENEMY_DIE, args);
        }
        Tile exitTile = null;
        if (m_currentTile != null)
        {
            exitTile = m_currentTile;
            exitTile.RemoveEnemy(this);
        }
        if (_locateRange != null)
        {
            foreach (var tile in m_currentSubTiles)
                if (tile != null)
                    tile.RemoveEnemy(this);
            m_currentSubTiles.Clear();
        }
        ReleaseBlock();
        if (reason == FinishReason.REACH_EXIT && !options.unharmful)
            BattleController.instance.OnEnemyReachedExit(this, exitTile);
        int count = Torappu.CollectionExtensions.SafeCount(m_skills);
        for (int i = 0; i < count; ++i)
        {
            var skill = m_skills[i];
            if (skill != null)
                skill.Detach();
        }
        m_currentTile = null;
    }
    [Rva(0xaeb790)] public override void OnRecycle() { base.OnRecycle(); if (m_tweenToRecycle != null && DG.Tweening.TweenExtensions.IsActive(m_tweenToRecycle)) DG.Tweening.TweenExtensions.Kill(m_tweenToRecycle,false); m_tweenToRecycle = null; m_routeSpawnPosition = GridPosition.NEGATIVE_ONE; m_pathCostProfileRefCounts.Clear(); m_pathCostProfile = PathCostProfile.None; m_groundBoundController.OnRecycle(); if (BattleController.hasInstance) BattleController.instance.OnEnemyRecycled(this); }
    [Rva(0xaec3e0)] public override void OnTick(FP fixedDeltaTime) {
        base.OnTick(fixedDeltaTime);
        m_heightCtrl.OnTick(fixedDeltaTime);
        if (!alive)
        {
            OnTickAfterDead(fixedDeltaTime);
            return;
        }
        if (isBlockFree)
            ReleaseFromBlocker();
        if (canBlockEnemies && (isBlockFree || isStunned || isUnbalanced || isLevitate))
            m_blockManager.ClearAllBlockees(this);
        if (canBlockEnemies)
        {
            m_blockManager.Tick(fixedDeltaTime);
            m_blockManager.SearchBlockee(this, false);
        }
        moveCursor.OnTick(fixedDeltaTime, !isFeared && !isAttracted);
        if (cursor.CheckReached())
        {
            if (rootTile == null)
                DLog.LogError(string.Concat("Invalid case found for enemy: ", id, ", tile is null."));
            else if (!canNotExit && BattleController.instance.CheckEnemyCanExit(this))
            {
                stateMachine.SwitchState(States.State.REACH_EXIT);
                FinishMe(FinishReason.REACH_EXIT);
                return;
            }
        }
        var fear = m_fearController;
        bool feared = isFeared;
        if (!feared)
            { }
        fear.OnTick(fixedDeltaTime, feared);
        m_attractController.OnTick(fixedDeltaTime, !isFeared && isAttracted);
        m_moveController.OnTick(fixedDeltaTime);
        _UpdateCurrentTile(false);
        m_updatePosTickerElapsedTime += fixedDeltaTime;
        if (m_updatePosTicker.Tick())
        {
            m_updatePosTicker.Next();
            var pos = mapPosition;
            float distance = (pos - m_posInLastFrame).magnitude;
            m_totalMoveDist = distance + m_totalMoveDist;
            m_totalMoveDistSampleAtTime += m_updatePosTickerElapsedTime;
            m_updatePosTickerElapsedTime = FP.Zero;
            if (distance > 4f)
                ++m_totalMoveDistInvalidSampleCount;
            m_posInLastFrame = pos;
        }
        int count = m_skills.Count;
        for (int i = 0; i < count; ++i)
        {
            var skill = m_skills[i];
            if (skill.isEnabled)
                skill.Tick(fixedDeltaTime);
        }
        if (m_runtimeSnapshotTimer.isValid && m_runtimeSnapshotTimer.Update(fixedDeltaTime))
            LogRuntimeSnapshotIfNot();
    }
    [Rva(0xae61e0)] public static void ClearStaticVariables() { throw new NoImpl(0xae61e0); }
    [Rva(0xaec140)] public void OnTickAfterDead(FP fixedDeltaTime) { if (finishReason != FinishReason.REACH_EXIT || MathUtil.IsZero(m_contDirAfterEnd)) return; var delta = m_moveController.CalculateMoveDelta(m_contDirAfterEnd, (float)fixedDeltaTime, out _); var p = mapPosition; SetPosition(new Vector2(delta.x + p.x, delta.y + p.y)); FaceTo(_CalculateFaceDirection(m_contDirAfterEnd),false,false); }
    [Rva(0xae9cf0)] public void OnBeforeAttack(Ability ability, bool isCombat) { int n=talents==null?0:talents.Length;for(int i=0;i<n;++i)if(talents[i].CheckRootOrValidModeTalent(currentMode))talents[i].OnBeforeAttack(ability,isCombat);buffContainer.OnBeforeAttack(); }
    [Rva(0xae9580)] public void OnAfterAttack(Ability ability, bool isCombat, Ability.FinishReason reason) { int n=talents==null?0:talents.Length;for(int i=0;i<n;++i)if(talents[i].CheckRootOrValidModeTalent(currentMode))talents[i].OnAfterAttack(ability,isCombat,reason);buffContainer.OnAfterAttack(ability); }
    [Rva(0xaecd20)] public override void OnTriggerPalsy() { base.OnTriggerPalsy();if(!isPalsying)return;if(combatAbilityCasted!=null)combatAbilityCasted.DoFinish(Ability.FinishReason.PALSY,false);stateMachine.SwitchState(States.State.PALSY); }
    [Rva(0xae5330)] public override bool CanDoAbilitySpellOn(Ability ability, out Ability.FinishReason reason) { if(ability!=null && !ability.ignorePalsyInterrupt && Misc.IndexBelongToBinaryMask((int)ability.familyGroup,3) && isPalsy){reason=Ability.FinishReason.PALSY;return false;}reason=Ability.FinishReason.NORMAL_EXIT;return true; }
    [Rva(0xae6080)] public bool CheckTargetInAttackRange(Entity entity) { throw new NoImpl(0xae6080); }
    [Rva(0xaf3040)] public void _InitPhysics() {
        rigidbody2D = GetComponent<Rigidbody2D>();
        m_nonTriggerCollider = null;
        m_mainTriggerCollider = rigidbody2D.GetComponent<Collider2D>();
        if (m_mainTriggerCollider != null && m_mainTriggerCollider is CircleCollider2D circle && circle != null)
            m_mainTriggerColliderRadius = (FP)circle.radius;
        var results = GlobalTemp.COLLIDERS_ARRAY;
        int count = rigidbody2D.GetAttachedColliders(results);
        for (int i = 0; i < count; i++)
        {
            if (results[i].isTrigger)
                continue;
            m_nonTriggerCollider = results[i];
            break;
        }
        _ResetPhysicsStatus();
    }
    [Rva(0xaf0ad0)] public bool TryUpdateEnemySkillSelector(string skillKey, bool checkActivate, string blackboardKey, FP value) { throw new NoImpl(0xaf0ad0); }
    [Rva(0xaf2b40)] public SpData _GenerateSpData(LevelData.EnemyData data) { throw new NoImpl(0xaf2b40); }
    [Rva(0xae5490)] public override void ChangeMotionMode(MotionMode mode) { base.ChangeMotionMode(mode);ReleaseFromBlocker();if(canBlockEnemies)m_blockManager.ClearAllBlockees(this); }
    [Rva(0xaee580)] public override void ResetMotionMode() { { base.ResetMotionMode(); ReleaseBlock(); } }
    [Rva(0xae7e70)] public override string GetBakeMuzzleDataPath() { return data == null ? null : ResourceRouter.GetBakeMuzzleDataPath(BakeMuzzleType.ENEMY,id,null); }
    [Rva(0xaf0090)] public bool TryGetCombatTargetBlockee(out Enemy blockee) { blockee = null; if (!canBlockEnemies) return false; var mgr = m_blockManager; for (int i=0; i < mgr.m_blockedEnemyMgr.m_blockedEnemies.Count; ++i) { var e=mgr.m_blockedEnemyMgr.m_blockedEnemies[i]; if (e.alive && !e.isInvincible) { blockee=e; return true; } } return false; }
    [Rva(0xaee250)] public void ReleaseBlock() { ReleaseFromBlocker();if(canBlockEnemies)m_blockManager.ClearAllBlockees(this); }
    [Rva(0xae5d60)] public virtual bool CheckInBlockRange(Entity target, float shrink) { throw new NoImpl(0xae5d60); }
    [Rva(0xaea000)] public void OnBlockeeChanged() { throw new NoImpl(0xaea000); }
    [Rva(0xae5110)] public Vector2 BlockeeOffsetPosSet(Vector2 offset, Enemy enemy) { throw new NoImpl(0xae5110); }
    [Rva(0xae3e50)] public override bool AsValidIBlocker(out IBlocker iBlocker) { throw new NoImpl(0xae3e50); }
    [Rva(0xaf52f0)] public Enemy() { throw new NoImpl(0xaf52f0); }
    static Enemy() { } // .cctor 0xaf5240: static data is imported from original memory
    [Rva(0xaf0dd0)] public void __MoveToBlockPosition_b__491_0(Vector2 pos) { _AssignLocalPosInternal(new Vector3(pos.x,pos.y,transform.localPosition.z)); }
    [Rva(0xaf0de0)] public void __MoveToBlockPosition_b__491_1() { m_blockTween = null; }
    [Rva(0xaf0e00)] public Vector2 __MoveToBlockPosition_b__491_2() { var p=transform.localPosition;return new Vector2(p.x,p.y); }
    [Rva(0xaf0dd0)] public void __MoveToBlockPosition_b__491_3(Vector2 val) { _AssignLocalPosInternal(new Vector3(val.x,val.y,transform.localPosition.z)); }
    [Rva(0xaf0de0)] public void __MoveToBlockPosition_b__491_4() { m_blockTween = null; }

    public partial struct Options
    {
        public bool unharmful;
        public bool alwaysCountAsKilled;
        public bool dontCountAsFinished;
        public bool disableBornTweenColor;
        public uint spawnedCnt;
        public bool isSummon;
        public string hiddenGroupKey;
        public object actionExtraMeta;
        public LevelData.WaveData.FragmentData.ActionData actionData;
        public bool noLogInEnemyStatsWhenFinished;
        public Scheduler sourceScheduler;

    }

    public enum BodyDirectionPolicy
    {
        DEFAULT_FOUR_WAYS = 0,
        LEFT_OR_RIGHT = 1,
    }

    public enum CursorType
    {
        MOVE_CURSOR = 0,
        FEAR_CURSOR = 1,
        ATTRACT_CURSOR = 2,
    }

    public static partial class States
    {
        [Rva(0xb15cf0)] public static StateMachine ConstructStateMachine(Enemy owner) { throw new NoImpl(0xb15cf0); }

        public enum State
        {
            DEFAULT = 0,
            MOVE = 1,
            ATTACK = 2,
            COMBAT = 3,
            STUN = 4,
            DEAD = 5,
            BORN = 6,
            REACH_EXIT = 7,
            REBORN = 8,
            UNBALANCE = 9,
            FALLDOWN = 10,
            DISAPPEAR = 11,
            BLINK = 12,
            FROZEN = 13,
            LEVITATE = 14,
            DIALOG = 15,
            PALSY = 16,
            TERMINAL = -1,
        }

        public partial class Blackboard : StateMachine.IBlackboard
        {
            public bool isHanging;
            public bool isStruggling;
            public FP m_unbalanceProtectDueTime;
            public float m_blinkDistance;
            public float m_blinkHideTime;
            public bool m_blinkUseAnimTime;
            public bool m_blinkPosDirectly;
            public float m_blinkRow;
            public float m_blinkCol;
            public Vector2 m_blinkPos;

            public Enemy owner { get; set; }
            public FP unbalanceProtectDueTime
            {
                [Rva(0x523c50)] get { return m_unbalanceProtectDueTime; }
            }
            public float blinkDistance
            {
                [Rva(0x9818b0)] get { return m_blinkDistance; }
                [Rva(0xb024f0)] set { m_blinkDistance = value; }
            }
            public float blinkHideTime
            {
                [Rva(0xb02490)] get { return m_blinkHideTime; }
                [Rva(0xb02500)] set { m_blinkHideTime = value; }
            }
            public bool blinkUseAnimTime
            {
                [Rva(0x726c30)] get { return m_blinkUseAnimTime; }
                [Rva(0xb02540)] set { m_blinkUseAnimTime = value; }
            }
            public bool blinkPosDirectly
            {
                [Rva(0xb024a0)] get { return m_blinkPosDirectly; }
                [Rva(0xb02510)] set { m_blinkPosDirectly = value; }
            }
            public float blinkRow
            {
                [Rva(0xb024d0)] get { return m_blinkRow; }
                [Rva(0xb02530)] set { m_blinkRow = value; }
            }
            public float blinkCol
            {
                [Rva(0x5398d0)] get { return m_blinkCol; }
                [Rva(0xb024e0)] set { m_blinkCol = value; }
            }
            public Vector2 blinkPos
            {
                [Rva(0xb024b0)] get { return m_blinkPos; }
                [Rva(0xb02520)] set { m_blinkPos = value; }
            }
            [Rva(0xb02450)] public Blackboard(Enemy owner) { this.owner = owner; }
            [Rva(0xb022c0)] public void OnReset() { m_unbalanceProtectDueTime = (FP)0; m_blinkDistance = 0f; m_blinkHideTime = 0f; m_blinkPos = Vector2.zero; m_blinkUseAnimTime = false; isHanging = false; isStruggling = false; }
            [Rva(0x527f60)] public void OnTick(FP deltaTime) { }
            [Rva(0x527f60)] public void OnStop() { }
            [Rva(0xb023b0)] public void UpdateUnbalanceProtectTime() { m_unbalanceProtectDueTime=BattleController.fixedPlayTime+(FP)0.1f; }
            [Rva(0xb02360)] public void ResetUnbalanceProtectTime() { m_unbalanceProtectDueTime = FP.Zero; }
            protected Blackboard() { } // Placeholder: for subclasses and for loading snapshots
        }

        public partial class EnemyStateMachine : HierachyStateMachine<State, Enemy, Blackboard>
        {
            [Rva(0xb0b290)] public EnemyStateMachine(Enemy enemy, Blackboard blackboard) { throw new NoImpl(0xb0b290); }
            [Rva(0xb0b1b0)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); if (BattleController.isDeterministic) data._AssignLocalPosInternal(data.transform.localPosition); }
            protected EnemyStateMachine() { } // Placeholder: for subclasses and for loading snapshots
        }

        public abstract partial class BasicState : HierachyStateMachine<State, Enemy, Blackboard>.StateNode
        {
            [Rva(0xb02250)] public BasicState() { throw new NoImpl(0xb02250); }
        }

        public partial class BornState : BasicState
        {
            public const float BORN_ANIMATION_TIME = 1f;
            public FP m_remainingTime;
            public ObjectPtr<Torappu.Battle.Effects.Effect> m_effect;

            [Rva(0xb02dc0)] public override void OnEnter(int lastState) { _PlayAnimation(); m_remainingTime = MathUtil.GT(data.delayToBorn, 0f) ? (FP)data.delayToBorn : (FP)0; }
            [Rva(0xb02f20)] public override void OnExit(int newState) {
                if (m_effect.isValid)
                    m_effect.Lock().FinishMe(false);
                if (Torappu.Config.DynamicConfig.instance.enableDelayUpdateTileForEnemy && data.alive)
                    data._UpdateCurrentTile(true);
            }
            [Rva(0xb030a0)] public override void OnTick(FP deltaTime) { m_remainingTime = m_remainingTime - deltaTime; if (m_remainingTime <= (FP)0) SwitchState(State.DEFAULT); }
            [Rva(0xb03310)] public void _PlayAnimation() {
                if (MathUtil.GT(data.delayToBorn, 0f) && data.GetAnimationTime("Born", out float time, out float speed))
                {
                    float ratio = time / data.delayToBorn;
                    data.PlayAnimation("Born", true, ratio, false);
                    var effect = data.startEffect;
                    if (!string.IsNullOrEmpty(effect))
                        m_effect = BattleController.instance.CreateEffect(effect, data, data, ratio * speed);
                }
                if (!data._disableBornTweenColor && !data.options.disableBornTweenColor)
                {
                    var color = data.defaultBodyColor;
                    color.a = 0f;
                    data.animator.color = color;
                    __c.__9__6_0 ??= new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__6_0);
                    var tween = DG.Tweening.DOTween.To(__c.__9__6_0, __PlayAnimation_b__6_1, 1f, 1f);
                    var target = DG.Tweening.TweenSettingsExtensions.SetTarget(tween, data);
                    BattleUtil.Deprecated_PlayTweenInBattle(DG.Tweening.TweenSettingsExtensions.OnComplete(target, __PlayAnimation_b__6_2));
                    return;
                }
                data.animator.color = data.defaultBodyColor;
            }
            [Rva(0xb03a00)] public void _SetBodyColor(Color color) { if (data.finishReason == Entity.FinishReason.REACH_EXIT) return; data.animator.color = color; }
            [Rva(0xb03b40)] public BornState() { throw new NoImpl(0xb03b40); }
            [Rva(0xb03190)] public void __PlayAnimation_b__6_1(float val) { var c = data.GetBodyColor(); c.r *= val; c.g *= val; c.b *= val; c.a = data.GetBodyColor().a; _SetBodyColor(c); }
            [Rva(0xb032a0)] public void __PlayAnimation_b__6_2() { _SetBodyColor(data.GetBodyColor()); }

            public sealed partial class __c
            {
                public static __c __9;
                public static DG.Tweening.Core.DOGetter<float> __9__6_0;

                static __c() { } // .cctor 0xb18120: static data is imported from original memory
                [Rva(0x52acc0)] public __c() { }
                [Rva(0x55cce0)] public float __PlayAnimation_b__6_0() { return 0f; }
            }
        }

        public partial class MoveState : BasicState
        {
            public bool isHanging
            {
                [Rva(0xb127c0)] get { if (blackboard.isHanging) return true; var e = data; return e.isGroundBound && (!e.isLevitate || e.m_levitatePresentSeq < e.m_groundBoundPresentSeq); }
                [Rva(0xb12870)] set { if (blackboard.isHanging == value) return; blackboard.isHanging = value; if (isHanging && !blackboard.isStruggling) { data.PlayAnimation("Idle",(float)data.animSlowDown); return; } data.PlayMoveAnim(); }
            }
            [Rva(0xb11e30)] public override void OnEnter(int lastState) { if(data._idleWhenBorn && lastState==(int)State.BORN){isHanging=true;data.PlayAnimation("Idle",(float)data.animSlowDown);return;}if(lastState!=(int)State.BORN && isHanging){data.PlayAnimation("Idle",(float)data.animSlowDown);return;}data.PlayMoveAnim();isHanging=false; }
            [Rva(0xb12050)] public override void OnExit(int newState) { }
            [Rva(0xb120e0)] public override void OnTick(FP deltaTime) { if (data.isDialogTarget) { SwitchState(State.DIALOG); return; } if (data.isActuallyLevitate) { SwitchState(State.LEVITATE); return; } if (data.isStunned) { SwitchState(State.STUN); return; } if (data.isFrozen) { SwitchState(State.FROZEN); return; } if (data.isPalsying) { SwitchState(State.PALSY); return; } if (data.blocker != null || data.TryGetCombatTargetBlockee(out _)) { SwitchState(State.COMBAT); return; } if (data._SearchAttackTarget()) { SwitchState(State.ATTACK); return; } bool hanging; if (data.isFeared) { data.fearController.UpdateFearCursor(false); data._MoveInFearArea((float)deltaTime,out hanging); } else if (data.isAttracted) { data.attractController.UpdateAttractCursor(false); data._MoveInAttractArea((float)deltaTime,out hanging); } else data._MoveByRoute((float)deltaTime,out hanging); isHanging = hanging; }
            [Rva(0xb125a0)] public void UpdateMoveAnimation() { if(isHanging && !blackboard.isStruggling){data.PlayAnimation("Idle",(float)data.animSlowDown);return;}data.PlayMoveAnim(); }
            [Rva(0xb12710)] public MoveState() { throw new NoImpl(0xb12710); }
        }

        public partial class DeadState : BasicState
        {
            public DG.Tweening.Tween m_tween;

            [Rva(0xb05c90)] public override void OnEnter(int lastState) { data.ReleaseBlock();if(data.GetAnimationTime("Die",out var age)){data.PlayAnimation("Die",true,data._useSpecificDeadAnim?1f:age/data.delayToRecycle,false);if(data._useSpecificDeadAnim)data.m_delayToRecycle=age;}_PlayAnimation(); }
            [Rva(0xb05ec0)] public override void OnExit(int newState) { data.m_tweenToRecycle=m_tween; m_tween=null; }
            [Rva(0xb05c20)] public override bool CheckSwitchOut(int nextState) { return false; }
            [Rva(0xb05fa0)] public void _PlayAnimation() {
                var closure = new __c__DisplayClass4_0 { __4__this = this };
                BattleController.instance.CreateEffect(data.deadEffect, data, data, 1f);
                if (data._useSpecificDeadAnim)
                    return;
                float duration = data.delayToRecycle;
                closure.baseColor = data.animator.color;
                var sequence = DG.Tweening.DOTween.Sequence();
                __c.__9__4_0 ??= new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_0);
                __c.__9__4_1 ??= new DG.Tweening.Core.DOSetter<float>(__c.__9.__PlayAnimation_b__4_1);
                sequence = DG.Tweening.TweenSettingsExtensions.Append(sequence,
                    DG.Tweening.DOTween.To(__c.__9__4_0, __c.__9__4_1, 1f, duration / 3f));
                __c.__9__4_2 ??= new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_2);
                sequence = DG.Tweening.TweenSettingsExtensions.Append(sequence,
                    DG.Tweening.DOTween.To(__c.__9__4_2, new DG.Tweening.Core.DOSetter<float>(closure.__PlayAnimation_b__3), 0f, duration / 3f));
                __c.__9__4_4 ??= new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_4);
                sequence = DG.Tweening.TweenSettingsExtensions.Append(sequence,
                    DG.Tweening.DOTween.To(__c.__9__4_4, new DG.Tweening.Core.DOSetter<float>(closure.__PlayAnimation_b__5), 0f, duration / 3f));
                m_tween = BattleUtil.Deprecated_PlayTweenInBattle(DG.Tweening.TweenSettingsExtensions.SetTarget(sequence, this));
            }
            [Rva(0xb066e0)] public DeadState() { throw new NoImpl(0xb066e0); }

            public sealed partial class __c__DisplayClass4_0
            {
                public DeadState __4__this;
                public Color baseColor;

                [Rva(0x52acc0)] public __c__DisplayClass4_0() { }
                [Rva(0xb177d0)] public void __PlayAnimation_b__3(float val) { __4__this.data.animator.color=new Color(baseColor.r*val,baseColor.g*val,baseColor.b*val,baseColor.a); }
                [Rva(0xb17900)] public void __PlayAnimation_b__5(float val) { __4__this.data.animator.color=new Color(0f,0f,0f,val*baseColor.a); }
            }

            public sealed partial class __c
            {
                public static __c __9;
                public static DG.Tweening.Core.DOGetter<float> __9__4_0;
                public static DG.Tweening.Core.DOSetter<float> __9__4_1;
                public static DG.Tweening.Core.DOGetter<float> __9__4_2;
                public static DG.Tweening.Core.DOGetter<float> __9__4_4;

                static __c() { } // .cctor 0xb181a0: static data is imported from original memory
                [Rva(0x52acc0)] public __c() { }
                [Rva(0x55cce0)] public float __PlayAnimation_b__4_0() { return 0f; }
                [Rva(0x527f60)] public void __PlayAnimation_b__4_1(float val) { }
                [Rva(0xaffaa0)] public float __PlayAnimation_b__4_2() { return 1f; }
                [Rva(0xaffaa0)] public float __PlayAnimation_b__4_4() { return 1f; }
            }
        }

        public partial class ReachExitState : BasicState
        {
            public DG.Tweening.Tween m_tween;

            [Rva(0xb13360)] public override void OnEnter(int lastState) {
                data.ReleaseBlock();
                _PlayAnimation();
            }
            [Rva(0xb13400)] public override void OnExit(int newState) { data.m_tweenToRecycle = m_tween; m_tween = null; }
            [Rva(0xb132f0)] public override bool CheckSwitchOut(int nextState) { return false; }
            [Rva(0xb134e0)] public void _PlayAnimation() {
                var closure = new __c__DisplayClass4_0 { __4__this = this };
                data.m_contDirAfterEnd = data.cursor.GetContDirectionAfterEnd();
                if (data._useSpecificReachExitAnim && data.GetAnimationTime("ReachExit", out float time))
                {
                    data.PlayAnimation("ReachExit", true, 1.1f, false);
                    data.m_delayToRecycle = time * 1.8f;
                }
                else if (MathUtil.IsZero(data.m_contDirAfterEnd))
                    data.PlayAnimation("Idle", false, 1f, false);
                else
                    data.PlayMoveAnim();
                float delay = data.delayToRecycle;
                closure.baseColor = data.animator.color;
                object target;
                if (!data._useSpecificReachExitAnim)
                {
                    var sequence = DG.Tweening.DOTween.Sequence();
                    __c.__9__4_0 ??= new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_0);
                    sequence = DG.Tweening.TweenSettingsExtensions.Append(sequence,
                        DG.Tweening.DOTween.To(__c.__9__4_0, closure.__PlayAnimation_b__1, 0f, delay / 3f));
                    __c.__9__4_2 ??= new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_2);
                    sequence = DG.Tweening.TweenSettingsExtensions.Append(sequence,
                        DG.Tweening.DOTween.To(__c.__9__4_2, closure.__PlayAnimation_b__3, 0f, delay / 3f));
                    target = data;
                    m_tween = BattleUtil.Deprecated_PlayTweenInBattle(DG.Tweening.TweenSettingsExtensions.SetTarget(sequence, target));
                }
                else
                {
                    var sequence = DG.Tweening.DOTween.Sequence();
                    __c.__9__4_4 ??= new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_4);
                    __c.__9__4_5 ??= new DG.Tweening.Core.DOSetter<float>(__c.__9.__PlayAnimation_b__4_5);
                    sequence = DG.Tweening.TweenSettingsExtensions.Append(sequence,
                        DG.Tweening.DOTween.To(__c.__9__4_4, __c.__9__4_5, 1f, delay / 3f));
                    __c.__9__4_6 ??= new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_6);
                    sequence = DG.Tweening.TweenSettingsExtensions.Append(sequence,
                        DG.Tweening.DOTween.To(__c.__9__4_6, closure.__PlayAnimation_b__7, 0.4f, delay * 0.25f));
                    __c.__9__4_8 ??= new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_8);
                    sequence = DG.Tweening.TweenSettingsExtensions.Append(sequence,
                        DG.Tweening.DOTween.To(__c.__9__4_8, closure.__PlayAnimation_b__9, 0f, delay / 5f));
                    target = this;
                    m_tween = BattleUtil.Deprecated_PlayTweenInBattle(DG.Tweening.TweenSettingsExtensions.SetTarget(sequence, target));
                }
            }
            [Rva(0xb140d0)] public ReachExitState() { throw new NoImpl(0xb140d0); }

            public sealed partial class __c__DisplayClass4_0
            {
                public Color baseColor;
                public ReachExitState __4__this;

                [Rva(0x52acc0)] public __c__DisplayClass4_0() { }
                [Rva(0xb175b0)] public void __PlayAnimation_b__1(float val) { __4__this.data.animator.color = new Color(baseColor.r * val, baseColor.g * val, baseColor.b * val, baseColor.a); }
                [Rva(0xb176e0)] public void __PlayAnimation_b__3(float val) { __4__this.data.animator.color = new Color(0f,0f,0f,val * baseColor.a); }
                [Rva(0xb179f0)] public void __PlayAnimation_b__7(float val) { __4__this.data.animator.color = new Color(baseColor.r * val, baseColor.g * val, baseColor.b * val, baseColor.a); }
                [Rva(0xb17b20)] public void __PlayAnimation_b__9(float val) { __4__this.data.animator.color = new Color(baseColor.r * 0.3f, baseColor.g * 0.3f, baseColor.b * 0.3f, val * baseColor.a); }
            }

            public sealed partial class __c
            {
                public static __c __9;
                public static DG.Tweening.Core.DOGetter<float> __9__4_0;
                public static DG.Tweening.Core.DOGetter<float> __9__4_2;
                public static DG.Tweening.Core.DOGetter<float> __9__4_4;
                public static DG.Tweening.Core.DOSetter<float> __9__4_5;
                public static DG.Tweening.Core.DOGetter<float> __9__4_6;
                public static DG.Tweening.Core.DOGetter<float> __9__4_8;

                static __c() { } // .cctor 0xb18020: static data is imported from original memory
                [Rva(0x52acc0)] public __c() { }
                [Rva(0xaffaa0)] public float __PlayAnimation_b__4_0() { return 1f; }
                [Rva(0xaffaa0)] public float __PlayAnimation_b__4_2() { return 1f; }
                [Rva(0x55cce0)] public float __PlayAnimation_b__4_4() { return 0f; }
                [Rva(0x527f60)] public void __PlayAnimation_b__4_5(float val) { }
                [Rva(0xaffaa0)] public float __PlayAnimation_b__4_6() { return 1f; }
                [Rva(0xaffaa0)] public float __PlayAnimation_b__4_8() { return 1f; }
            }
        }

        public partial class CombatState : BasicState
        {
            [Rva(0xb03c20)] public override void OnEnter(int lastState) {
                if (data.combatWrapper.GetTarget() == null)
                {
                    SwitchState(State.MOVE);
                    return;
                }
                data.PlayAnimation("Idle", false, 1f, false);
                if (data.combatWrapper.PickCombatAbility())
                    data.combatWrapper.NextCombatOrExit(true);
                else
                    data.combatAbilityCasted = null;
            }
            [Rva(0xb03f50)] public override void OnTick(FP deltaTime) { if(data.isActuallyLevitate){SwitchState(State.LEVITATE);return;}if(data.isStunned){SwitchState(State.STUN);return;}if(data.isFrozen){SwitchState(State.FROZEN);return;}if(data.isPalsying){SwitchState(State.PALSY);return;}if(data.combatAbilityCasted!=null && data.combatAbilityCasted.isCasting)return;var target=data.combatWrapper.GetTarget();if(target==null && BattleController.fixedPlayTime>=data.m_combatNextEscapeTime){SwitchState(State.MOVE);return;}if(data.combatWrapper.PickCombatAbility())data.combatWrapper.NextCombatOrExit(false); }
            [Rva(0xb03e30)] public override void OnExit(int newState) { if(data.combatAbilityCasted!=null)data.combatAbilityCasted.InterruptIfNot(); }
            [Rva(0xb042e0)] public CombatState() { throw new NoImpl(0xb042e0); }
        }

        public partial class StunState : BasicState
        {
            [Rva(0xb16d10)] public override void OnEnter(int lastState) { if(data.ContainsAnimation("Stun",false)){data.PlayAnimation("Stun",false,1f,false);return;}data.animator.Stop(); }
            [Rva(0xb16ea0)] public override void OnTick(FP deltaTime) {
                if (data.isActuallyLevitate)
                    SwitchState(State.LEVITATE);
                else if (!data.isStunned)
                {
                    if (data.isFrozen)
                        SwitchState(State.FROZEN);
                    else if (data.isPalsying)
                        SwitchState(State.PALSY);
                    else
                        SwitchState(State.DEFAULT);
                }
            }
            [Rva(0xb16c50)] public override bool CheckSwitchOut(int nextState) { return !data.isStunned || ((uint)nextState<=14u && ((0x4320u >> nextState) & 1u)!=0) || nextState==10; }
            [Rva(0xb17030)] public StunState() { throw new NoImpl(0xb17030); }
        }

        public partial class UnbalanceState : BasicState, Attributes.IAttributesModifier, Attributes.IAttributesDataProvider<AttributeType>, IPhysicObject
        {
            public HashSet<GridPosition> m_mapValidGrids;

            public long attributeMask
            {
                [Rva(0xb1a7a0)] get { return 0; }
            }
            public long abnormalFlagMask
            {
                [Rva(0xb1a6e0)] get { return 8; }
            }
            public long abnormalImmuneMask
            {
                [Rva(0xb1a740)] get { return 0; }
            }
            public long abnormalAntiMask
            {
                [Rva(0xb1a5c0)] get { return 0; }
            }
            public long abnormalComboMask
            {
                [Rva(0xb1a680)] get { return 0; }
            }
            public long abnormalComboImmuneMask
            {
                [Rva(0xb1a620)] get { return 0; }
            }
            [Rva(0xb18f20)] public bool GetValue(AttributeType attribute, out FP addition, out FP multiplier, out FP finalAddition, out FP finalScaler) { throw new NoImpl(0xb18f20); }
            [Rva(0xb190d0)] public override void OnEnter(int lastState) { data.ReleaseBlock();data.attributes.AddModifier(this);BattleController.instance.OnPhysicObjectInit(this);if(data.m_nonTriggerCollider!=null)data.m_nonTriggerCollider.enabled=true;data.PlayUnbalanceAnimation();blackboard.m_unbalanceProtectDueTime=BattleController.fixedPlayTime+(FP)0.1f;data.buffContainer.OnEnterUnbalancedState();var mode=BattleController.instance.gameMode;if(mode!=null)m_mapValidGrids=mode.FetchValidMapGrids(data.mapLayer); }
            [Rva(0xb19560)] public override void OnExit(int newState) { if(_CheckCollideWithHighLand(data,0.005f))data.buffContainer.OnCollideWithHighLand();data._ResetPhysicsStatus();data.attributes.RemoveModifier(this);data.buffContainer.OnBeforeExitUnbalancedState();BattleController.instance.OnPhysicObjectRecycle(this); }
            [Rva(0xb19860)] public override void OnTick(FP deltaTime) { if(data.isActuallyLevitate)SwitchState(State.LEVITATE);if(data.isUnbalanceImmune)goto leave;if(!_UpdateFriction((float)deltaTime)){data._RemoveInvalidPullSources();if(data.m_pullSources.count<=0){if(data.isActuallyLevitate){SwitchState(State.LEVITATE);return;}goto leave;}}if(_CheckCollideWithHighLand(data,0.005f))data.buffContainer.OnCollideWithHighLand();if(_CheckCollideWithHighLand(data,0.01f))data.eventPool.Emit(Entity.Event.ON_COLLIDE_WITH_HIGHLAND,null);if(m_mapValidGrids!=null && m_mapValidGrids.Count!=0 && !m_mapValidGrids.Contains(data.gridPosition))SwitchState(State.DEFAULT);return;leave:if(data.isStunned){SwitchState(State.STUN);return;}if(data.isFrozen){SwitchState(State.FROZEN);return;}SwitchState(State.DEFAULT); }
            [Rva(0xb19ca0)] public bool _CheckCollideWithHighLand(Enemy enemy, float scopeOffset) {
                if (enemy.pathMotionMode != MotionMode.WALK || data.m_nonTriggerCollider == null)
                    return false;
                var size = data.m_nonTriggerCollider.bounds.size;
                var offset = data.m_nonTriggerCollider.offset;
                var map = Map.instance;
                var pos = enemy.mapPosition;
                var grid = GridPosition.FromVectorPosition(pos);
                float x = offset.x + pos.x, y = offset.y + pos.y;
                for (int i = 0; i < GridPosition.GRID_EIGHT_WAYS.Length; ++i)
                {
                    var dir = GridPosition.GRID_EIGHT_WAYS[i];
                    var cell = grid + dir;
                    if (!map.CheckGridValid(cell) || map.GetTile(cell).heightType != TileData.HeightType.HIGHLAND)
                        continue;
                    float dx = Math.Abs(dir.col) * (Math.Abs(cell.col - x) - (size.x * 0.5f + scopeOffset) - 0.5f);
                    float dy = Math.Abs(dir.row) * (Math.Abs(cell.row - y) - (size.y * 0.5f + scopeOffset) - 0.5f);
                    if ((dir.manhattan == 1 && (dx < 0f || dy < 0f)) || (dx < 0f && dy < 0f))
                        return true;
                }
                return false;
            }
            [Rva(0xb1a160)] public bool _UpdateFriction(float deltaTime) { var rigid=data.rigidbody2D;float n=data.rigidbody2D.velocity.magnitude - data.frictionFactor * Consts.GRAVITY * data.mass * 0.5f * deltaTime;float v=n>=0f?n:0f;rigid.velocity=rigid.velocity.normalized*v;data.EmitEvent(Entity.Event.ON_FRICTION_UPDATED,data);return !(v<=0.1f) || BattleController.fixedPlayTime<blackboard.m_unbalanceProtectDueTime; }
            [Rva(0xb1a450)] public bool _UpdatePullSources() { throw new NoImpl(0xb1a450); }
            [Rva(0xb19740)] public void OnPhysicObjectInit() { throw new NoImpl(0xb19740); }
            [Rva(0xb19000)] public void OnAfterPhysicSimulate(float deltaTimeAsFloat) { data.SetPosition(data.mapPosition); }
            [Rva(0xb197d0)] public void OnPhysicObjectRecycle() { throw new NoImpl(0xb197d0); }
            [Rva(0xb1a510)] public UnbalanceState() { throw new NoImpl(0xb1a510); }
        }
    }

    public partial class AttackWrapper
    {
        public Enemy m_enemy;
        public Entity m_curTarget;
        public EnemySkill m_curSkill;
        public Ability m_curAbility;
        public Ability m_lastAbility;
        public EnemySkill m_lastSkill;

        public bool isValid
        {
            [Rva(0xb01500)] get { throw new NoImpl(0xb01500); }
        }
        public Ability mainAttack
        {
            [Rva(0xb01640)] get { return m_enemy.attack; }
        }
        public TargetTrigger mainTrigger
        {
            [Rva(0xb016d0)] get { return m_enemy.attackTrigger; }
        }
        public List<EnemySkill> skills
        {
            [Rva(0xb01760)] get { throw new NoImpl(0xb01760); }
        }
        public Ability lastAbility
        {
            [Rva(0xb01580)] get { return m_lastAbility; }
        }
        public EnemySkill lastSkill
        {
            [Rva(0xb015e0)] get { return m_lastSkill; }
        }
        [Rva(0xb00a60)] public void Reset() { m_lastAbility = null; m_lastSkill = null; }
        [Rva(0xb01480)] public AttackWrapper(Enemy enemy) { m_enemy=enemy; }
        [Rva(0xb00ae0)] public bool SearchTarget() { if (!m_enemy.hasAttack || !m_enemy.canUseAtkOrCbt || !mainAttack.isReady) return false; bool main = mainTrigger.Search(false); EnemySkill first = null; for (int i = 0; i < m_enemy.m_skills.Count; ++i) { var s = m_enemy.m_skills[i]; if (s.CheckFamilyMask(Ability.FamilyGroup.ATTACK) && s.CheckTrigger(main,false)) { first = s; break; } } if (first == null) { m_curSkill = null; m_curTarget = main ? mainTrigger.target : null; m_curAbility = main ? mainAttack : null; return main; } s_sharedList.Clear(); s_sharedList.Add(first); for (int i=0; i < m_enemy.m_skills.Count; ++i) { var s = m_enemy.m_skills[i]; if(first.priority == s.priority && s != first && s.CheckTrigger(main,true)) s_sharedList.Add(s); } m_curSkill = BattleController.randomImp.Uniform(s_sharedList); m_curAbility = m_curSkill.ability; m_curTarget = (m_curSkill.trigger != null ? m_curSkill.trigger : mainTrigger).target; return true; }
        [Rva(0xb006c0)] public bool Cast(out Ability ability, Ability.FinishCallbackDelegate finishCb, bool firstAttack) { if(m_curAbility==null||m_curTarget==null&&!m_curAbility.allowNoTarget){ability=null;return false;}ability=m_curAbility;ability.onCastFinish=_OnCastFinish;var target=m_curTarget;var skill=m_curSkill;m_curAbility=null;m_curTarget=null;m_curSkill=null;m_enemy.OnBeforeAttack(ability,false);if(!(skill!=null&&skill.CastToTarget(target,mainAttack,finishCb,firstAttack))&&!(skill==null&&ability.CastToTarget(target,finishCb,firstAttack))){ability.onCastFinish=null;m_curSkill=null;return false;}m_lastAbility=ability;m_lastSkill=skill;if(ability!=mainAttack&&mainAttack!=null)mainAttack.ResetCooldown(true);return true; }
        [Rva(0xb01330)] public void _OnCastFinish(Ability ability, Ability.FinishReason reason, bool resetCd) { if(ability!=mainAttack&&mainAttack!=null)mainAttack.UpdateCooldownWhenFinish(reason,resetCd);ability.onCastFinish=null; }
        [Rva(0xb00600)] public void AssignAbility(Ability ability, Entity target, EnemySkill skill) { m_curAbility=ability;m_curTarget=target;m_curSkill=skill; }
        [Rva(0xb011e0)] public EnemySkill TryGetFirstAttachedSkill(string skillName) { throw new NoImpl(0xb011e0); }
        protected AttackWrapper() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class CombatWrapper
    {
        public Enemy m_enemy;
        public Ability m_pickedAbility;
        public EnemySkill m_pickedSkill;
        public bool m_combatAbilityPicked;
        public bool m_isCombatInterrupted;
        public Ability m_lastAbility;
        public EnemySkill m_lastSkill;

        public bool isValid
        {
            [Rva(0xb05940)] get { return m_enemy.hasCombat && m_enemy.canUseAtkOrCbt; }
        }
        public bool isCombatInterrupted
        {
            [Rva(0xb058e0)] get { return m_isCombatInterrupted; }
            [Rva(0xb05bb0)] set { m_isCombatInterrupted = value; }
        }
        public List<EnemySkill> skills
        {
            [Rva(0xb05b40)] get { return m_enemy.m_skills; }
        }
        public Ability mainCombat
        {
            [Rva(0xb05ab0)] get { return m_enemy.combat; }
        }
        public Ability lastAbility
        {
            [Rva(0xb059f0)] get { return m_lastAbility; }
        }
        public EnemySkill lastSkill
        {
            [Rva(0xb05a50)] get { return m_lastSkill; }
        }
        [Rva(0xb04b10)] public bool PickCombatAbility() { if(!isValid || !m_enemy.combat.isReady)return false;m_combatAbilityPicked=_PickAbility(out m_pickedAbility,out m_pickedSkill);return m_combatAbilityPicked; }
        [Rva(0xb04c70)] public void Reset() { m_lastAbility = null; m_lastSkill = null; m_pickedAbility = null; m_pickedSkill = null; m_combatAbilityPicked = false; m_isCombatInterrupted = false; }
        [Rva(0xb05860)] public CombatWrapper(Enemy enemy) { m_enemy=enemy; }
        [Rva(0xb04880)] public Entity GetTarget() { var b=m_enemy.blocker;if(b!=null)return b;return m_enemy.blockManager.TryGetCombatTarget(out var ret)?ret:null; }
        [Rva(0xb04990)] public void NextCombatOrExit(bool firstAttack) { if(GetTarget()!=null && StartCombat(firstAttack))return; if(BattleController.fixedPlayTime >= m_enemy.m_combatNextEscapeTime)m_enemy.stateMachine.SwitchState(States.State.MOVE); }
        [Rva(0xb04d10)] public bool StartCombat(bool firstAttack) { m_isCombatInterrupted=false;var target=GetTarget();Ability.FinishCallbackDelegate cb=CombatFinishCallback;if(m_combatAbilityPicked){m_enemy.m_combatAbilityCasted=m_pickedAbility;return _DoCast(m_pickedAbility,target,m_pickedSkill,cb,firstAttack);}if(!_PickAbility(out m_enemy.m_combatAbilityCasted,out var skill))return false;return _DoCast(m_enemy.m_combatAbilityCasted,target,skill,cb,firstAttack); }
        [Rva(0xb04640)] public void CombatFinishCallback(Ability ability, Ability.FinishReason reason, bool resetCd) { if(reason==Ability.FinishReason.INTERRUPTED && !m_enemy.combatable && m_isCombatInterrupted){isCombatInterrupted=false;m_enemy.PlayAnimation("Idle",true,1f,false);}m_enemy.m_combatNextEscapeTime=BattleController.fixedPlayTime+ability.escapeTime;m_enemy.OnAfterAttack(ability,true,reason);if(reason!=Ability.FinishReason.INTERRUPTED && PickCombatAbility())NextCombatOrExit(false); }
        [Rva(0xb04410)] public bool CastToTarget(Entity target, out Ability ability, Ability.FinishCallbackDelegate finishCb, bool firstAttack) { throw new NoImpl(0xb04410); }
        [Rva(0xb04390)] public void AssignAbility(Ability ability) { m_enemy.combatAbilityCasted=ability; }
        [Rva(0xb04540)] public bool CastWithAssignedSkill(Ability ability, Entity target, EnemySkill skill) { return _DoCast(ability,target,skill,CombatFinishCallback,false); }
        [Rva(0xb04f20)] public bool _DoCast(Ability ability, Entity target, EnemySkill skill, Ability.FinishCallbackDelegate finishCb, bool firstAttack) { ability.onCastFinish=_OnCastFinish;m_enemy.OnBeforeAttack(ability,true);if(skill!=null ? !skill.CastToTarget(target,mainCombat,finishCb,firstAttack) : !ability.CastToTarget(target,finishCb,firstAttack)){ability.onCastFinish=null;return false;}m_lastAbility=ability;m_lastSkill=skill;if(ability!=mainCombat && mainCombat!=null)mainCombat.ResetCooldown(true);return true; }
        [Rva(0xb051d0)] public bool _EarlyPickAbility() { throw new NoImpl(0xb051d0); }
        [Rva(0xb053c0)] public bool _PickAbility(out Ability ability, out EnemySkill skill) { if(!isValid){skill=null;ability=null;return false;}s_sharedList.Clear();int priority=int.MinValue;for(int i=0;i<m_enemy.m_skills.Count;++i){if(priority!=int.MinValue && skills[i].priority!=priority)break;if(skills[i].CheckFamilyMask(Ability.FamilyGroup.COMBAT)&&skills[i].CheckTrigger(true,false)){s_sharedList.Add(skills[i]);priority=skills[i].priority;}}if(s_sharedList==null || s_sharedList.Count<1){skill=null;ability=m_enemy.combatable?mainCombat:null;return m_enemy.combatable;}skill=BattleController.randomImp.Uniform(s_sharedList);ability=skill.ability;return true; }
        [Rva(0xb05240)] public void _OnCastFinish(Ability ability, Ability.FinishReason reason, bool resetCd) { m_combatAbilityPicked=false; m_pickedAbility=null; m_pickedSkill=null; if(ability!=mainCombat && mainCombat!=null)mainCombat.UpdateCooldownWhenFinish(reason,resetCd); ability.onCastFinish=null; }
        protected CombatWrapper() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class FearController
    {
        public const float MAX_FEAR_MOVE_DISTANCE = 5f;
        public Enemy m_owner;
        public ListDict<Buff, List<Tile>> m_fearBuffDict;
        public DirectionCursor m_fearCursor;
        public Route m_fearRoute;

        public DirectionCursor fearCursor
        {
            [Rva(0x523c40)] get { return m_fearCursor; }
        }
        public ListDict<Buff, List<Tile>> fearBuffDict
        {
            [Rva(0x523c50)] get { return m_fearBuffDict; }
        }
        [Rva(0x5308d0)] public void Reset(Enemy owner) { throw new NoImpl(0x5308d0); }
        [Rva(0xb0be90)] public void OnInit() { if (m_fearBuffDict == null) m_fearBuffDict = new ListDict<Buff,List<Tile>>(); else m_fearBuffDict.Clear(); m_fearCursor = null; m_fearRoute = null; }
        [Rva(0xb01960)] public void OnTick(FP deltaTime, bool checkReached) { if (m_fearCursor != null) m_fearCursor.OnTick(deltaTime, checkReached); }
        [Rva(0xb0bda0)] public void AddFearTargetTiles(Buff buff, List<Tile> targetTiles) {
            if (m_fearBuffDict.ContainsKey(buff))
            {
                m_fearBuffDict[buff].AddRange(targetTiles);
                return;
            }
            m_fearBuffDict[buff] = targetTiles;
            UpdateFearCursor(true);
        }
        [Rva(0xb0bf70)] public void RemoveFearTargetTiles(Buff buff) { if(m_fearBuffDict.ContainsKey(buff)){var last=System.Linq.Enumerable.Last(m_fearBuffDict);m_fearBuffDict.Remove(buff);if(buff==last.Key)UpdateFearCursor(true);} }
        [Rva(0xb0c030)] public void UpdateFearCursor(bool force) {
            if (!Map.instance.CheckGridValid(m_owner.gridPosition))
                return;
            while (m_fearBuffDict.Count > 0)
            {
                var currentBuff = Torappu.CollectionExtensions.Last(m_fearBuffDict).Key;
                if (currentBuff == null || !currentBuff.isValid)
                {
                    DotNetExtensionMethods.Pop(m_fearBuffDict);
                    continue;
                }
                if (!force && m_fearCursor != null && m_fearCursor.cursorIndex < m_fearCursor.route.checkpointCnt)
                    return;
                var routeData = _InitializeFearRouteData();
                if (_TryGetFearRouteReachable(routeData, currentBuff))
                {
                    var position = m_owner.gridPosition;
                    routeData.checkpoints[0].position = position;
                    routeData.endPosition = position;
                    _UpdateFearRoute(routeData);
                }
                var route = m_fearRoute;
                if (m_fearCursor != null)
                    m_fearCursor.OnRouteChanged(route);
                else
                    m_fearCursor = new DirectionCursor(route, m_owner.cursor.snapshot, Vector2.zero, m_owner, false, false, false, false);
                return;
            }
        }
        [Rva(0xb0c340)] public RouteData _InitializeFearRouteData() {
            var end = m_owner.gridPosition;
            return new RouteData
            {
                motionMode = m_owner.cursor.route.motionMode,
                startPosition = m_owner.gridPosition,
                endPosition = end,
                spawnOffset = Vector2.zero,
                visitEveryCheckPoint = true,
                checkpoints = new[]
                {
                    new RouteData.CheckpointData
                    {
                        position = end,
                        type = CheckpointType.MOVE,
                        reachOffset = Map.instance.random.RandomVector2(Vector2.one * 0.25f)
                    }
                }
            };
        }
        [Rva(0xb0c6e0)] public bool _TryGetFearRouteReachable(RouteData routeData, Buff currentBuff) {
            while (true)
            {
                var list = m_fearBuffDict[currentBuff];
                if (list == null || list.Count == 0)
                    return true;
                int index = BattleController.randomImp.Range(0, m_fearBuffDict[currentBuff].Count);
                var position = m_fearBuffDict[currentBuff][index].gridPosition;
                routeData.endPosition = position;
                routeData.checkpoints[0].position = position;
                _UpdateFearRoute(routeData);
                if (m_fearRoute.CheckReachable(true, BattleOptions.REACHABLE_CHECK_IGNORE_START_TILE) &&
                    m_fearRoute.GetDistToFinal() <= 5f)
                    return false;
                m_fearBuffDict[currentBuff].RemoveAt(index);
            }
        }
        [Rva(0xb0ca40)] public void _UpdateFearRoute(RouteData routeData) { if(m_fearRoute==null)m_fearRoute=BattleController.instance.scheduler.GenerateRuntimeRoute(routeData);else m_fearRoute.ReconstructRoute(routeData); }
        [Rva(0x52acc0)] public FearController() { }
    }

    public partial class AttractController
    {
        public Enemy m_owner;
        public ListDict<ObjectPtr<Buff>, Tile> m_attractBuffDict;
        public DirectionCursor m_attractCursor;
        public Route m_attractRoute;

        public DirectionCursor attractCursor
        {
            [Rva(0x523c40)] get { return m_attractCursor; }
        }
        [Rva(0x5308d0)] public void Reset(Enemy owner) { throw new NoImpl(0x5308d0); }
        [Rva(0xb01880)] public void OnInit() { if (m_attractBuffDict == null) m_attractBuffDict = new ListDict<ObjectPtr<Buff>,Tile>(); else m_attractBuffDict.Clear(); m_attractCursor = null; m_attractRoute = null; }
        [Rva(0xb01960)] public void OnTick(FP deltaTime, bool checkReached) { if (m_attractCursor != null) m_attractCursor.OnTick(deltaTime, checkReached); }
        [Rva(0xb017d0)] public void AddTileAttract(Buff buff, Tile tile) { m_attractBuffDict[buff] = tile; UpdateAttractCursor(true); }
        [Rva(0xb01a90)] public void UpdateAttractCursor(bool force) { if (!Map.instance.CheckGridValid(m_owner.gridPosition))
                return;
            while (m_attractBuffDict.Count >= 1)
            {
                var ptr = CollectionExtensions.Last(m_attractBuffDict).Key;
                if (ptr != null && ptr.isValid)
                {
                    if (!force && m_attractCursor != null && m_attractCursor.cursorIndex < m_attractCursor.route.checkpointCnt)
                        return;
                    var route = _InitializeAttractRouteData();
                    if (_TryGetAttractRouteReachable(route, ptr.Lock()))
                    { // The name is reversed: returns true only when it cannot get there, and then it stays in place
                        var pos = m_owner.gridPosition;
                        route.checkpoints[0].position = pos;
                        route.endPosition = pos;
                        _UpdateAttractRoute(route);
                    }
                    if (m_attractCursor != null)
                        m_attractCursor.OnRouteChanged(m_attractRoute);
                    else
                        m_attractCursor = new DirectionCursor(m_attractRoute, m_owner.cursor.snapshot, Vector2.zero, m_owner, false, false, false, false);
                    return;
                }
                m_attractBuffDict.RemoveAt(m_attractBuffDict.Count - 1);
                force = true;
            } }
        [Rva(0xb01980)] public bool TryGetAttractRouteReachable(Tile tile) { if (!Map.instance.CheckGridValid(m_owner.gridPosition)) return false;
            var route = _InitializeAttractRouteData();
            route.endPosition = tile.gridPosition;
            route.checkpoints[0].position = tile.gridPosition;
            _UpdateAttractRoute(route);
            return m_attractRoute.CheckReachable(true, true); }
        [Rva(0xb01e60)] public RouteData _InitializeAttractRouteData() { var pos = m_owner.gridPosition;
            var data = new RouteData();
            data.motionMode = m_owner.cursor.route.motionMode;
            data.startPosition = m_owner.gridPosition;
            data.endPosition = pos;
            data.spawnOffset = Vector2.zero;
            data.visitEveryCheckPoint = true;
            data.checkpoints = new[] { new RouteData.CheckpointData { type = 0, position = pos } };
            return data; }
        [Rva(0xb02050)] public bool _TryGetAttractRouteReachable(RouteData routeData, Buff currentBuff) { var tile = m_attractBuffDict[currentBuff];
            if (tile == null)
                return true;
            var pos = tile.gridPosition;
            routeData.endPosition = pos;
            routeData.checkpoints[0].position = pos;
            _UpdateAttractRoute(routeData);
            return !m_attractRoute.CheckReachable(true, true); }
        [Rva(0xb021b0)] public void _UpdateAttractRoute(RouteData routeData) { if (m_attractRoute != null) m_attractRoute.ReconstructRoute(routeData); else m_attractRoute = BattleController.instance.scheduler.GenerateRuntimeRoute(routeData); }
        [Rva(0x52acc0)] public AttractController() { }
    }

    public partial class SpecialBlockCondition
    {
        public Type _type;
        public BuffKeyPair[] _buffKeyPairs;
        public string[] _filterTags;

        public bool filterBuffKeyPairs
        {
            [Rva(0xb15cc0)] get { throw new NoImpl(0xb15cc0); }
        }
        public bool filterTags
        {
            [Rva(0xb15ce0)] get { throw new NoImpl(0xb15ce0); }
        }
        [Rva(0xb15c80)] public void SetCondition(Type type, BuffKeyPair[] buffKeyPairs, string[] filterTags) { throw new NoImpl(0xb15c80); }
        [Rva(0xb15880)] public bool CheckBlockable(Entity blocker, Entity blockee) { switch(_type){case Type.BUFF_KEY_PAIR_OR:if(!blockee || !blocker || _buffKeyPairs==null || _buffKeyPairs.Length==0)return true;bool matched=false;foreach(var p in _buffKeyPairs){bool noA=string.IsNullOrEmpty(p.blockerBuffKey),noB=string.IsNullOrEmpty(p.blockeeBuffKey);if(noA && noB)return true;bool thisPair=(noA || blocker.ContainsBuff(p.blockerBuffKey)) && (noB || blockee.ContainsBuff(p.blockeeBuffKey));matched|=thisPair;}return matched;case Type.BUFF_KEY_MATCH_AND:if(blockee && blocker && _buffKeyPairs!=null)foreach(var p in _buffKeyPairs)if(blocker.ContainsBuff(p.blockerBuffKey)!=blockee.ContainsBuff(p.blockeeBuffKey))return false;return true;case Type.FILTER_TAGS:if(blockee && blocker && _filterTags!=null)foreach(var t in _filterTags)if(blocker.CheckHasFilterTag(t))return true;return false;default:return true;} }
        [Rva(0x52acc0)] public SpecialBlockCondition() { }

        public enum Type
        {
            NONE = 0,
            BUFF_KEY_PAIR_OR = 1,
            BUFF_KEY_MATCH_AND = 2,
            FILTER_TAGS = 3,
        }

        public partial struct BuffKeyPair
        {
            public string blockerBuffKey;
            public string blockeeBuffKey;

        }
    }

    public partial class HeightController
    {
        public static float DELTA_OFFSET;
        public Enemy m_owner;
        public float m_curHeight;
        public float m_lastRootTileHeight;
        public float m_targetHeight;
        public float m_levitateHeight;
        public float m_rootTileHeightOffset;
        public bool m_changeHeightImmediately;
        public bool m_initSpineLikeHeight;

        public float curHeight
        {
            [Rva(0xb10ff0)] get { return m_curHeight; }
        }
        [Rva(0xb10190)] public void OnInit(float initHeight) { m_targetHeight = -initHeight; if (m_owner != null && m_owner._useSpineLikeHeightUpdate) m_changeHeightImmediately = true; m_initSpineLikeHeight = false; }
        [Rva(0xb10470)] public void Reset(Enemy owner) { m_owner = owner; m_initSpineLikeHeight = false; }
        [Rva(0xb10610)] public void SetEnemyHeight(float height) { m_targetHeight=-height; }
        [Rva(0xb10510)] public void SetEnemyHeightOffset(float offset, bool instant, bool isSet) { if(!isSet)offset=m_targetHeight-offset;m_targetHeight=offset;if(!instant)return;m_curHeight=offset;m_owner.SetHeightDirectly(-offset,false);m_lastRootTileHeight=m_owner._GetRootTileDeltaHeight(); }
        [Rva(0xb10090)] public void AdjustEnemyHeightByInitial(float offset, bool instant) { float h=-m_owner._height-offset;m_targetHeight=h;if(!instant)return;m_curHeight=h;m_owner.SetHeightDirectly(-h,false);m_lastRootTileHeight=m_owner._GetRootTileDeltaHeight(); }
        [Rva(0xb107c0)] public void SetHeightImmediatelyChange() { throw new NoImpl(0xb107c0); }
        [Rva(0xb106a0)] public void SetEnemyLevitateOffset(float offset) { throw new NoImpl(0xb106a0); }
        [Rva(0xb102f0)] public void OnTick(FP deltaTime) { float dst = m_owner.m_groundBoundController.GetBaseHeight(m_owner.isActuallyLevitate ? m_levitateHeight : m_targetHeight); float root = m_owner.needUpdateRootHeight || m_owner.isActuallyGroundBound ? m_owner._GetRootTileDeltaHeight() : 0f; _UpdateSpineHeightControl(-m_curHeight, m_changeHeightImmediately); _UpdateHeight(dst - root); }
        [Rva(0xb10830)] public void _UpdateHeight(float destHeight) { bool atTarget = MathUtil.Equals(-m_owner.height, destHeight); float oldRoot = m_lastRootTileHeight; float newRoot = m_owner._GetRootTileDeltaHeight(); bool firstSpine = (m_owner._useSpineLikeHeightUpdate || m_owner.isActuallyGroundBound) && !m_initSpineLikeHeight; if (firstSpine) m_initSpineLikeHeight = true; if (firstSpine || oldRoot != newRoot || !atTarget) { m_curHeight = -m_owner.height; if (m_changeHeightImmediately || MathF.Abs(m_curHeight-destHeight) <= DELTA_OFFSET) m_changeHeightImmediately = false; else destHeight = MathUtil.LT(m_curHeight,destHeight) ? m_curHeight + DELTA_OFFSET : m_curHeight - DELTA_OFFSET; m_curHeight = destHeight; m_owner.SetHeightDirectly(-destHeight, false); } else m_changeHeightImmediately = false; m_lastRootTileHeight = m_owner._GetRootTileDeltaHeight(); }
        [Rva(0xb10ae0)] public void _UpdateSpineHeightControl(float height, bool changeImmediately) {
            if (!m_owner._useSpineLikeHeightUpdate || m_owner.extraSpineControl == null)
                return;
            var target = Vector3.zero;
            if (m_owner.changeableMotionMode == MotionMode.FLY)
            {
                float angle = m_owner.graphicTransform.localEulerAngles.x * 0.017453292f;
                float offset = m_owner._GetRootTileDeltaHeight() * m_owner._spineLikeHeightUpdateRatio;
                float distance = m_owner._height - offset;
                target = DeterministicUtil.TruncateLocalPos(new Vector3(0f,
                    UnityEngine._Crt.Cosf(angle) * distance + 0f,
                    UnityEngine._Crt.Sinf(angle) * distance - offset + height));
            }
            if ((m_owner.extraSpineControl.localPosition - target).sqrMagnitude < 9.9999994e-11f)
                return;
            var control = m_owner.extraSpineControl;
            if (changeImmediately)
                control.localPosition = target;
            else
            {
                var delta = target - control.localPosition;
                control.localPosition = DELTA_OFFSET * delta + m_owner.extraSpineControl.localPosition;
            }
        }
        [Rva(0xb10f70)] public HeightController() { }
        static HeightController() { } // .cctor 0xb10f30: static data is imported from original memory
    }

    public sealed partial class __c
    {
        public static __c __9;
        public static Comparison<EnemySkill> __9__498_0;

        static __c() { } // .cctor 0xb182a0: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0xb170e0)] public int __AssignSkill_b__498_0(EnemySkill lhs, EnemySkill rhs) { return rhs.priority.CompareTo(lhs.priority); }
    }
}
