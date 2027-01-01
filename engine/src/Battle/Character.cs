using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Character : Unit, IBuildable, ILocatable, IBlocker
{
    public static Vector2 LOG_SNAPSHOT_PERIOD_RANGE;
    public static FP TAUNT_LEVEL_HATRED_GAP;
    public static FP HATRED_VALUE_PER_FRAME_GAP;
    public const int DEFAULT_REMAINING_CHARACTER_CNT_VOLUME = 1;
    public Transform _skinHolder;
    public MotionMode _motionMode;
    public MotionMode _blockMode;
    public bool _ignoreBlockMode;
    public bool _isFixedRotation;
    public bool _occupiedRemainingCharacterCnt;
    public bool _useRealBornTimeFromAnim;
    public BuildCondition _buildCondition;
    public Ability _traitAbility;
    public float _withdrawCostRecoverRatio;
    public float _maxWithdrawCostRatioOfRawCost;
    public Transform _directionTransform;
    public Transform _directionIndicator;
    public string _startEffect;
    public string _deadEffect;
    public bool _playStartVocal;
    public bool _showDeadTweenColor;
    public bool _useSpecificDeadAnim;
    public bool _onlyPlayStartEffectOnce;
    public bool _dontMoveCameraWhenFocus;
    public bool _disableCharInfoPanel;
    public bool _disableRotateWhenDead;
    public bool _disableSetDirectionWhenDummy;
    public bool _clearProjectileWhenDead;
    public UseIdForAudioSignalMask _useIdForAudioSignalMask;
    public bool _skipBornAudioOnMoveLikeRespawnSelf;
    public bool _preprocessData;
    public bool _disableClickCharacterInfo;
    public bool _skillUiFollowHeadPint;
    public bool m_isBuiltPredefined;
    public bool m_spawnMannually;
    public bool m_freelySpawnedFromDeck;
    public bool m_deployCostPostDeltaHandled;
    public bool m_dontOccupyDeployCnt;
    public AdvancedBuildableMask m_additionalBuildableMask;
    public string m_defaultRangeId;
    public int m_defaultModeIndex;
    public FP m_hatred;
    public FP m_createdTime;
    public FP m_deadTime;
    public string m_talentRange;
    public Tile m_rootTile;
    public PeriodicTimer m_snapshotTimer;
    public IReplacement m_replacement;
    public BasicSkill m_skill;
    public SkillData m_skillData;
    public RebornData m_rebornData;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_startEffect;
    public FP m_maxEsRatio;
    public ListDict<string, string> m_effectOverrideMap;
    public ListDict<GameObject, string> m_equipObjects;
    public UnitAnimator m_currentSkin;
    public IList<DeckBuff> m_deckBuffDatas;
    public IList<Blackboard> m_deckBuffBlackboard;
    public float m_delayToRecycle;
    public UnitDataFlowConfig m_dataFlowConfig;
    public BuildCondition m_buildCondition;
    public AdditionalBuildCondition m_additionalBuildCondition;
    public Ability m_traitAbility;
    public float m_withdrawCostRecoverRatio;
    public bool m_limitMaxWithdrawCostByDeployUse;
    public Deck.Card.AdvancedCardBuildState m_advancedBuildState;
    public int m_deployCostThisTime;
    public int m_originRemainingChrCntVolume;
    public float m_lastTileLocateHeight;
    public EnableStateWithKey<DisableClickCharacterInfoReasonMask> m_disableClickState;
    public EnableStateWithKey m_disableFaceToIdleDirection;
    public bool m_dynamicallyDisableClickCharacterInfo;
    public bool m_externWithdrawGainCostFlag;
    public float m_overrideBornTime;
    public BlockManager m_blockManager;
    public MotionMode m_changableBlockMode;
    public MotionMode m_oldBlockMode;
    public Collider2D m_mainTriggerCollider;
    public FP m_mainTriggerColliderRadius;

    public virtual SideType initSideType
    {
        [Rva(0xacba00)] get { return SideType.ALLY; }
    }
    public Transform skinHolder
    {
        [Rva(0xacd4a0)] get { return _skinHolder; }
    }
    public override Transform graphicHolderTransform
    {
        [Rva(0xacb300)] get { return _skinHolder; }
    }
    public override bool alive
    {
        [Rva(0xac9ba0)] get { return !isDummy && base.alive && !isInDyingState; }
    }
    public Deck.Card.AdvancedCardBuildState advancedBuildState
    {
        [Rva(0xac9a70)] get { return m_advancedBuildState; }
    }
    public override bool aliveOrDying
    {
        [Rva(0xac9ae0)] get { return !isDummy && (isInDyingState || alive); }
    }
    public bool disableClickCharacterInfo
    {
        [Rva(0xacb150)] get { throw new NoImpl(0xacb150); }
    }
    public override UnitMode defaultMode
    {
        [Rva(0xacae30)] get { return _modes[m_defaultModeIndex]; }
    }
    public int defaultModeIndex
    {
        [Rva(0xacadc0)] get { return m_defaultModeIndex; }
    }
    public uint cardUid { get; set; }
    public uint tokenOrHostUid
    {
        [Rva(0xacd760)] get { return data.tokenOrHostUniqueId; }
    }
    public string characterId
    {
        [Rva(0xaca9d0)] get { return data.id; }
    }
    public bool playStartVocal
    {
        [Rva(0xaccbf0)] get { return _playStartVocal; }
    }
    public override Tile rootTile
    {
        [Rva(0xaccf70)] get { return m_rootTile; }
    }
    public override Tile oldTile
    {
        [Rva(0xacc890)] get { return m_rootTile; }
    }
    public override UnitAnimator animator
    {
        [Rva(0xac9d70)] get { return m_currentSkin; }
    }
    public override bool isInCombat
    {
        [Rva(0xacbe20)] get { return m_blockManager.blockEnemyCnt>0; }
    }
    public override FP hatred
    {
        [Rva(0xacb5a0)] get { return m_hatred; }
    }
    public override FP maxEs
    {
        [Rva(0xacc610)] get { throw new NoImpl(0xacc610); }
    }
    public FP maxEsRatio
    {
        [Rva(0xacc590)] get { return m_maxEsRatio; }
    }
    public override string talentRange
    {
        [Rva(0xacd6e0)] get { return m_talentRange; }
    }
    public BuildCondition originBuildCondition
    {
        [Rva(0xacc910)] get { throw new NoImpl(0xacc910); }
    }
    public BuildCondition buildCondition
    {
        [Rva(0xaca5d0)] get { m_buildCondition = _buildCondition.Combine(m_additionalBuildCondition); return m_buildCondition; }
    }
    public AdditionalBuildCondition additionalBuildCondition
    {
        [Rva(0xac98d0)] get { throw new NoImpl(0xac98d0); }
    }
    public BuildableType additionalBuildType
    {
        [Rva(0xac9970)] get { return m_additionalBuildCondition.additionalBuildableType; }
    }
    public AdvancedBuildableMask addtionalMask
    {
        [Rva(0xac99f0)] get { return m_additionalBuildCondition.additionalAdvancedBuildableMask; }
    }
    public override Ability attack
    {
        [Rva(0xac9fc0)] get { if(m_replacement!=null)return m_replacement.ability;if(m_overrideAttack!=null)return m_overrideAttack;return m_currentMode._attack; }
    }
    public Ability rawAttackWithoutReplacement
    {
        [Rva(0xaccd90)] get { return m_overrideAttack!=null?m_overrideAttack:m_currentMode._attack; }
    }
    public override Ability combat
    {
        [Rva(0xacaa60)] get { if(m_replacement!=null)return m_replacement.ability;if(m_overrideCombat!=null)return m_overrideCombat;return m_currentMode._combat; }
    }
    public override bool hasCombat
    {
        [Rva(0xacb3c0)] get { return base.hasCombat && !attributes.GetAbnormalFlag(AbnormalFlag.DISABLE_COMBAT); }
    }
    public Ability rawCombatWithoutReplacement
    {
        [Rva(0xacce10)] get { return m_overrideCombat!=null?m_overrideCombat:m_currentMode._combat; }
    }
    public override TargetTrigger attackTrigger
    {
        [Rva(0xac9ed0)] get { if(m_replacement!=null && m_replacement.trigger!=null)return m_replacement.trigger;if(m_overrideTrigger!=null)return m_overrideTrigger;return m_currentMode._attackTrigger; }
    }
    public BasicSkill skill
    {
        [Rva(0xacd420)] get { return m_skill; }
    }
    public SkillData skillData
    {
        [Rva(0xacd320)] get { return m_skillData; }
    }
    public virtual bool hideTileOption
    {
        [Rva(0xacb620)] get { return false; }
    }
    public bool hasSkill
    {
        [Rva(0xacb4f0)] get { return (bool)m_skill; }
    }
    public bool showSkill
    {
        [Rva(0xacd170)] get { throw new NoImpl(0xacd170); }
    }
    public virtual bool showHpSlider
    {
        [Rva(0xacd090)] get { return true; }
    }
    public virtual bool showSpSlider
    {
        [Rva(0xacd2b0)] get { return true; }
    }
    public virtual bool showShield
    {
        [Rva(0xacd100)] get { return true; }
    }
    public virtual bool forceUseAllyHud
    {
        [Rva(0xacb290)] get { return false; }
    }
    public Ability traitAbility
    {
        [Rva(0xacd7f0)] get { return m_traitAbility; }
    }
    public bool dontMoveCameraWhenFocus
    {
        [Rva(0xacb210)] get { return _dontMoveCameraWhenFocus; }
    }
    public bool disableCharInfoPanel
    {
        [Rva(0xacb0d0)] get { return _disableCharInfoPanel; }
    }
    public Ability traitOrTraitAsTalentAbility
    {
        [Rva(0xacda50)] get { throw new NoImpl(0xacda50); }
    }
    public bool traitAsTalent
    {
        [Rva(0xacd870)] get { return data.trait!=null && !string.IsNullOrEmpty(data.trait.prefabKey); }
    }
    public override IDrawableRange rangeToShow
    {
        [Rva(0xaccc70)] get { if (base.rangeToShow == null) return skill != null ? skill.rangeToShow : null; return base.rangeToShow; }
    }
    public override string defaultRangeId
    {
        [Rva(0xacaed0)] get { return m_defaultRangeId; }
    }
    public bool isToken
    {
        [Rva(0xacc2e0)] get { return data.isToken; }
    }
    public bool originOccupiedRemainingCharacterCnt
    {
        [Rva(0xacca00)] get { throw new NoImpl(0xacca00); }
    }
    public virtual bool occupiedRemainingCharacterCnt
    {
        [Rva(0xacc7a0)] get { return _occupiedRemainingCharacterCnt && !m_isBuiltPredefined && !m_dontOccupyDeployCnt; }
    }
    public virtual int originRemainingCharacterCntVolume
    {
        [Rva(0xacca90)] get { return m_originRemainingChrCntVolume; }
        [Rva(0xacdea0)] set { m_originRemainingChrCntVolume = value; }
    }
    public virtual int remainingCharacterCntVolume
    {
        [Rva(0xacce90)] get { return occupiedRemainingCharacterCnt ? m_originRemainingChrCntVolume : 0; }
    }
    public bool overflowOccupiedCnt
    {
        [Rva(0xaccb10)] get { return BattleController.hasInstance && occupiedRemainingCharacterCnt && BattleController.instance.GetRemainingAvailableCharacterCnt(playerSide)<1; }
    }
    public virtual bool withdrawable
    {
        [Rva(0xacdc20)] get { return m_isBuiltPredefined == false; }
    }
    public bool isManuallySpawned
    {
        [Rva(0xacc0f0)] get { return m_spawnMannually; }
    }
    public bool isFreelySpawnedFromDeck
    {
        [Rva(0xacbbf0)] get { return m_freelySpawnedFromDeck; }
    }
    public bool manuallyWithdrawable
    {
        [Rva(0xacc490)] get { throw new NoImpl(0xacc490); }
    }
    public override bool isMine
    {
        [Rva(0xacc170)] get { return playerSide==PlayerSide.DEFAULT || playerSide==BattleController.instance.playerSide; }
    }
    public bool isBuiltPredefined
    {
        [Rva(0xacbaf0)] get { return m_isBuiltPredefined; }
    }
    public bool isPlayerCharacter
    {
        [Rva(0xacc220)] get { return !isBuiltPredefined && data != null && !data.isPredefined; }
    }
    public override Transform directionTransform
    {
        [Rva(0xacb050)] get { return _directionTransform; }
    }
    public IList<Enemy> blockedEnemies
    {
        [Rva(0xaca4b0)] get { return m_blockManager.m_blockedEnemyMgr.m_blockedEnemies; }
    }
    public bool canBlockEnemies
    {
        [Rva(0xaca8f0)] get { return true; }
    }
    public SideType blockSideMask
    {
        [Rva(0xaca430)] get { return SideType.ENEMY; }
    }
    public int blockedTotalVolumn
    {
        [Rva(0xaca540)] get { throw new NoImpl(0xaca540); }
    }
    public Transform directionIndicator
    {
        [Rva(0xacafd0)] get { return _directionIndicator; }
    }
    public virtual float blockRadiusSquare
    {
        [Rva(0xaca320)] get { if(m_blockManager!=null && m_blockManager.HookBlockRadius(this)) { var r=m_blockManager.GetBlockRadius(this);return r*r; }return (int)blockMode==1 ? 0.7999514f : 0.49999037f; }
    }
    public virtual Torappu.Battle.TPhysic2D.TCircle blockCircle
    {
        [Rva(0xaca060)] get { throw new NoImpl(0xaca060); }
    }
    public virtual float _blockRadius
    {
        [Rva(0xac97f0)] get { throw new NoImpl(0xac97f0); }
    }
    public virtual float minBlockDistToTarget
    {
        [Rva(0xacc720)] get { return 0.5f; }
    }
    public Blackboard traitBlackboard
    {
        [Rva(0xacd930)] get { return m_traitAbility!=null?m_traitAbility.blackboard:data.trait?.blackboard; }
    }
    public Entity asEntity
    {
        [Rva(0xac9df0)] get { return this; }
    }
    public BlockManager blockManager
    {
        [Rva(0xaca1b0)] get { return m_blockManager; }
    }
    public MotionMode blockMode
    {
        [Rva(0xaca230)] get { if(m_rootTile==null || (int)m_rootTile.charBlockMotionMode==0)return m_changableBlockMode;return m_rootTile.charBlockMotionMode; }
    }
    public bool ignoreBlockMode
    {
        [Rva(0xacb980)] get { return _ignoreBlockMode; }
    }
    public override bool isFixedRotation
    {
        [Rva(0xacbb70)] get { return _isFixedRotation; }
    }
    public override int initState
    {
        [Rva(0xacba70)] get { return 7; }
    }
    public override float delayToRecycle
    {
        [Rva(0xacaf50)] get { return m_delayToRecycle; }
    }
    public virtual bool allowWithdrawGainCost
    {
        [Rva(0xac9c60)] get { return !data.isToken && m_externWithdrawGainCostFlag; }
    }
    public HierachyStateMachine<States.State, Character, States.Blackboard> stateMachine
    {
        [Rva(0xacd5f0)] get { return m_stateMachine as HierachyStateMachine<States.State,Character,States.Blackboard>; }
    }
    public BattleCharacterData data { get; set; }
    public BattleCharacterData.SharedData sharedData
    {
        [Rva(0xaccff0)] get { return data==null ? null : data.shared; }
    }
    public override List<ObjectPtr<Projectile>> managedProjectiles
    {
        [Rva(0xacc370)] get { return sharedData.managedProjectiles??=new List<ObjectPtr<Projectile>>(); }
    }
    public override FP createdTime
    {
        [Rva(0xacab00)] get { return m_createdTime; }
    }
    public FP deadTime
    {
        [Rva(0xacaca0)] get { return m_deadTime; }
    }
    public virtual string startEffect
    {
        [Rva(0xacd520)] get { if(!string.IsNullOrEmpty(_startEffect))return _startEffect;return isToken?"common_call_start_01":"common_char_birth_01"; }
    }
    public virtual string deadEffect
    {
        [Rva(0xacac00)] get { return string.IsNullOrEmpty(_deadEffect)?"common_char_die_01":_deadEffect; }
    }
    public bool hasReplacement
    {
        [Rva(0xacb470)] get { return m_replacement!=null; }
    }
    public bool isInSkillState
    {
        [Rva(0xacc060)] get { return m_stateMachine.currentStateId==4; }
    }
    public override bool isInAttackState
    {
        [Rva(0xacbd00)] get { throw new NoImpl(0xacbd00); }
    }
    public override bool isInCombatState
    {
        [Rva(0xacbd90)] get { throw new NoImpl(0xacbd90); }
    }
    public override bool isInRebornState
    {
        [Rva(0xacbfd0)] get { return m_stateMachine.currentStateId==(int)States.State.REBORN; }
    }
    public bool isInIdletState
    {
        [Rva(0xacbf40)] get { throw new NoImpl(0xacbf40); }
    }
    public override bool isInDyingState
    {
        [Rva(0xacbeb0)] get { return m_stateMachine.currentStateId==(int)States.State.DYING; }
    }
    public bool canBeReplace
    {
        [Rva(0xaca850)] get { throw new NoImpl(0xaca850); }
    }
    public bool skillUiFollowHeadPoint
    {
        [Rva(0xacd3a0)] get { return _skillUiFollowHeadPint; }
    }
    public virtual bool alwaysBlockFree
    {
        [Rva(0xac9d00)] get { return false; }
    }
    public bool isIdleFaceToDisabled
    {
        [Rva(0xacbc70)] get { throw new NoImpl(0xacbc70); }
    }
    public virtual bool assignDirectionToBBWhenTryingOverlapCharacter
    {
        [Rva(0xac9e60)] get { return false; }
    }
    public virtual FP defaultBlockRadiusScale
    {
        [Rva(0xacad20)] get { return (FP)1f; }
    }
    public override FP ColliderRadius
    {
        [Rva(0xac9770)] get { return m_mainTriggerColliderRadius; }
    }
    public override Torappu.Battle.UI.HudPluginMask hudPluginMask
    {
        [Rva(0xacb690)] get { throw new NoImpl(0xacb690); }
    }
    [Rva(0xabc150)] public bool IsControllable(PlayerSide opSide) { return (BattleController.instance.isCooperateMode && playerSide==PlayerSide.DEFAULT) || opSide==PlayerSide.DEFAULT || opSide==playerSide; }
    [Rva(0xab7d60)] public override bool AsValidIBlocker(out IBlocker iBlocker) { iBlocker=this;return true; }
    [Rva(0xabc060)] public Torappu.CharWord.VoiceQuery GetVoiceQuery() { return Torappu.CharWord.VoiceQuery.FromSkin(data==null?null:data.skinData,(Torappu.VoiceLangType)0); }
    [Rva(0xac25c0)] public void SetExternWithdrawGainCostFlag(bool value) { m_externWithdrawGainCostFlag = value; }
    [Rva(0xab7df0)] public void AssignDataForOverlapCheck(BattleCharacterData d) { data = d; }
    [Rva(0xac01c0)] public void PlayBornAnimationAndEffect(ref FP m_remainingTime, System.Action noBornAnimationFallBack, bool disableEffect) { float speed=1f;if(!GetAnimationTime("Born",out float time))noBornAnimationFallBack?.Invoke();else{if(!_useRealBornTimeFromAnim)speed=time;m_remainingTime=(FP)PlayAnimation("Born",true,speed,false);}if(!disableEffect){var effect=GetStartEffect();if(!string.IsNullOrEmpty(effect)){if(_onlyPlayStartEffectOnce && m_startEffect.isValid)m_startEffect.Lock().FinishMe(true);m_startEffect=BattleController.instance.CreateEffect(effect,this,this,speed);}}_PlayUniEquipEffect(speed); }
    [Rva(0xac2b00)] public void StopBornAnimationAndEffect(string animationKey) { throw new NoImpl(0xac2b00); }
    [Rva(0xac1560)] public bool ResetBornAnimationAndEffect(string bornAnimKey, string bornEffect) { throw new NoImpl(0xac1560); }
    [Rva(0xac7810)] public void _PlayUniEquipEffect(float playSpeed) { if(data.isToken || (int)data.shared.lastFinishReason==11)return;for(int i=0;i<(data.uniEquipSettings?.Count??0);i++){var effects=data.uniEquipSettings[i].effects;for(int j=0;j<(effects?.Length??0);j++)BattleController.instance.CreateEffect(effects[j],this,this,playSpeed);} }
    [Rva(0xab8590)] public void BuildAt(Deck.Card card, Tile tile, SharedConsts.Direction direction) { var buffs=card.deckBuffOnBorn;var b=new BuildParam {data=card.data,tile=tile,direction=direction,cost=card.cost,deckBuffs=buffs.Item1,deckBlackboards=buffs.Item2,playerSide=card.playerSide,dontOccupyDeployCnt=card.dontOccupyDeployCnt,additionalBuildCondition=card.additionalBuildCondition,sideType=initSideType,advancedBuildState=card.advancedBuildState};_BuildAtInternal(b); }
    [Rva(0xab80a0)] public void BuildAsPredefined(BattleCharacterData data, Tile tile, SharedConsts.Direction direction) { throw new NoImpl(0xab80a0); }
    [Rva(0xab83d0)] public void BuildAsRuntimeInst(BattleCharacterData data, Tile tile, SharedConsts.Direction direction, SideType sideType, PlayerSide pSide) { throw new NoImpl(0xab83d0); }
    [Rva(0xab7f30)] public override void Born() { if(originTile.gridPosition!=GridPosition.ZERO && originTile.isHidden)return; base.Born();if(_directionIndicator!=null)_directionIndicator.gameObject.SetActive(true); }
    [Rva(0xabc540)] public void MakeDummy(BattleCharacterData data, SharedConsts.Direction direction, AdditionalBuildCondition additionalBuildCondition, PlayerSide deckPlayerSide) { isDummy=true;cardUid=0;m_hatred=(FP)0;m_createdTime=(FP)0;m_deadTime=(FP)0;m_rootTile=null;m_additionalBuildCondition=additionalBuildCondition;m_isBuiltPredefined=false;m_withdrawCostRecoverRatio=_withdrawCostRecoverRatio;m_limitMaxWithdrawCostByDeployUse=false;m_maxEsRatio=(FP)0;m_disableClickState.Reset();m_disableClickState.SetState(DisableClickCharacterInfoReasonMask.OWNER_SETTING,_disableClickCharacterInfo);m_disableFaceToIdleDirection.Reset();mapLayer=MapLayer.DEFAULT;_AssignData(data,initSideType,deckPlayerSide);var way=this.direction;if(!_disableSetDirectionWhenDummy){this.direction=direction;way=direction;}SwitchMode(defaultMode,true,true,false);SetBodyAndFaceDirection(SharedConsts.FOUR_WAYS[(int)way],true);Init(data.attributes,initSideType,deckPlayerSide,_motionMode,Vector2.zero,0f,data.mainSkill.spData); }
    [Rva(0xabfd50)] public bool OpTrigSkill(PlayerSide operationSide, string extraInfo) { if(!hasSkill)return false;bool re=string.Equals(extraInfo,"skill_retrigger");if(re){if(!skill.IsOpRetriggerable(operationSide) || !skill.RetriggerSkill(operationSide))return false;}else{if(!skill.IsOpTriggerable(operationSide) || !skill.UseSkill(operationSide))return false;}BattleController.instance.logger.LogManualSkill(data,gridPosition,skill.hidden,extraInfo);return true; }
    [Rva(0xac1220)] public bool RemoteTrigSkill() { return hasSkill&&skill.IsTriggerable(playerSide,SkillTriggerReason.Remote)&&skill.UseSkill(playerSide); }
    [Rva(0xac2fe0)] public bool TriggerAutoSkill() { return hasSkill && skill.IsAutoSkillTriggerable(playerSide) && skill.UseSkill(playerSide); }
    [Rva(0xac2d40)] public bool SwitchToAttackState() { throw new NoImpl(0xac2d40); }
    [Rva(0xac2ee0)] public void SwitchToSkillState() { if(isSkillActivatableInAbnormal && !ContainsIrresistibleAbnormalFlagsBuff())RemoveAllStatusResistableBuffs();stateMachine.SwitchState(States.State.SKILL);eventPool.Emit(Event.ON_USE_SKILL,null); }
    [Rva(0xac2c20)] public void SwitchOutFromSkillState() { if(m_stateMachine.currentStateId==(int)States.State.SKILL)stateMachine.SwitchState(States.State.IDLE); }
    [Rva(0xab8e30)] public bool CheckIsBornState() { return stateMachine.currentStateId==(int)States.State.BORN; }
    [Rva(0xac4750)] public virtual bool Withdraw(bool switchToDeadState, bool force, bool manual, bool logAutoWithdraw) { throw new NoImpl(0xac4750); }
    [Rva(0xac4560)] public void WithdrawByLevel() { throw new NoImpl(0xac4560); }
    [Rva(0xab8920)] public bool CheckBuildable(Tile tile, SharedConsts.Direction direction, bool spawnManually, bool ignoreAdvancedBuildableMask) { throw new NoImpl(0xab8920); }
    [Rva(0xab8fe0)] public bool CheckRespawnSelfBuildable(Tile tile, SharedConsts.Direction direction, bool spawnManually, BuildCondition.BuildConditionCheckParams checkParams, bool ignoreAdvancedBuildableMask) { var card = BattleController.instance.GetDeck(playerSide).FindCard(cardUid);
        if (card != null)
            m_additionalBuildCondition = card.additionalBuildCondition;
        return buildCondition.CheckBuildable(tile, direction, spawnManually, false, data, checkParams, playerSide, ignoreAdvancedBuildableMask); }
    [Rva(0xabc220)] public virtual void LocateOnTile(Tile tile, bool spawnManually, bool freelyFromDeck) {
        tile.RegisterCharacter(this);
        m_spawnMannually = spawnManually;
        m_freelySpawnedFromDeck = freelyFromDeck;
        Born();
        using (LevelScript.EventParams.Allocate(out var args))
        {
            args.SetSender(id);
            args.SetReceiver(id);
            BattleController.instance.levelScriptEventManager.RaiseLevelEvent(GameLevelEvent.ON_ANY_CHARACTER_BORN, args);
        }
    }
    [Rva(0xac0cc0)] public bool RechargeToken(int cnt, Deck.Card.RechargeTiming timing, bool refreshRemainingCnt) { if(data.tokenOrHostUniqueId==0)return false;BattleController.instance.GetDeck(playerSide).RechargeToken(data.isToken?data.uniqueId:data.tokenOrHostUniqueId,cnt,timing,refreshRemainingCnt);return true; }
    [Rva(0xaba8a0)] public bool ForceRechargeToken(int cnt, Deck.Card.RechargeTiming timing, bool refreshRemainingCnt) { throw new NoImpl(0xaba8a0); }
    [Rva(0xac1890)] public bool ResetTokenRespawnTime(bool waitFirstPeriod) { throw new NoImpl(0xac1890); }
    [Rva(0xac0fe0)] public bool RefreshTokenDeployAndStackCnt(bool refreshTokenOrHost, int maxDeployCountAddition, int maxDeckStackCountAddition) { if (data.tokenOrHostUniqueId == 0) return false; BattleController.instance.GetDeck(playerSide).RefreshTokenDeployAndDeckStackCnt(refreshTokenOrHost ? data.tokenOrHostUniqueId : data.uniqueId, maxDeployCountAddition, maxDeckStackCountAddition); return true; }
    [Rva(0xab9d40)] public override Entity FetchHost() { var list = BattleController.instance.unitManager.characters;
        for (int i = 0; i < list.count; i++)
        {
            var c = list[i] as Character;
            if (c != null && !c.isToken && c.tokenOrHostUid == cardUid)
                return c;
        }
        return null; }
    [Rva(0xac31f0)] public bool TryGetAtkAsHostBased(out FP atk) { throw new NoImpl(0xac31f0); }
    [Rva(0xac1eb0)] public void SearchBlockeeImmediate() { if(alive)_SearchBlockee(true); }
    [Rva(0xab9f30)] public void FetchTokenOrHost(int maxTargetNum, List<Entity> results, Func<Entity, bool> validator) { var all=BattleController.instance.unitManager.allUnits;for(int i=0;i<all.count && results.Count<maxTargetNum;i++){var c=all[i] as Character;if(c!=null && c.isToken && !c.isBuiltPredefined && c.tokenOrHostUid!=0 && c.tokenOrHostUid==cardUid && (validator==null || validator(c)))results.Add(c);} }
    [Rva(0xabb410)] public string GetCurrentModeRangeId() { throw new NoImpl(0xabb410); }
    [Rva(0xabb890)] public override string GetModeRangeId(UnitMode mode, RangeIdUsage usage) { if(skill!=null && skill.SatisfySkillRangeIdModeIndex(mode.index) && !string.IsNullOrEmpty(skill.data.rangeId) && (skill.rangeidUsageType & usage)==usage)return skill.data.rangeId;for(int i=0;i<talents.Length;i++)if(talents[i].CheckValidModeTalent(mode)){var id=talents[i].GetOverrideAttackRangeID();if(!string.IsNullOrEmpty(id))return id;}return base.GetModeRangeId(mode,usage); }
    [Rva(0xabbb30)] public IDrawableRange GetRangeOfSkill() { throw new NoImpl(0xabbb30); }
    [Rva(0xabff70)] public override void PlayAudioSignal(string ev, bool ignorePredefined) { if(ignorePredefined && isBuiltPredefined && !BattleController.instance.isPlaying)return;string key=isToken?"token":_GetCharacterSignal(ev);if(CheckUseIdForAudioSignal(ev))key=m_skill!=null && m_skill.overrideAudioSignalId && m_skillData!=null?m_skillData.skillId:characterId;BattleController.PlayAudioAtPos(ev,key,worldPosition,this); }
    [Rva(0xac6c90)] public string _GetCharacterSignal(string ev) { return BattleController.instance.gameMode.isLargeMap && string.Equals(ev,"ON_UNIT_BORN") ? "char.large_map" : "char"; }
    [Rva(0xac0790)] public override void PreloadSpecialAudioSignals(string characterId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0xac0790); }
    [Rva(0xab9230)] public bool CheckUseIdForAudioSignal(string ev) { return (ev=="ON_UNIT_BORN" && (_useIdForAudioSignalMask & UseIdForAudioSignalMask.ON_UNIT_BORN)!=0) || (ev=="ON_UNIT_DEAD" && (_useIdForAudioSignalMask & UseIdForAudioSignalMask.ON_UNIT_DEAD)!=0); }
    [Rva(0xac2a50)] public bool ShouldPlayBornAudioSignal() { return !_skipBornAudioOnMoveLikeRespawnSelf || data.shared.lastFinishReason!=FinishReason.MOVE_LIKE_RESPAWN_SELF; }
    [Rva(0xabaa10)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xabaa10); }
    [Rva(0xab8870)] public override void ChangeMotionMode(MotionMode mode) { throw new NoImpl(0xab8870); }
    [Rva(0xac17f0)] public override void ResetMotionMode() { throw new NoImpl(0xac17f0); }
    [Rva(0xab87e0)] public void ChangeBlockMode(MotionMode mode) { m_changableBlockMode=mode;OnBlockModeChanged(); }
    [Rva(0xac14d0)] public void ResetBlockMode() { m_changableBlockMode=_blockMode;OnBlockModeChanged(); }
    [Rva(0xabdbb0)] public void OnBlockModeChanged() { if(m_oldBlockMode==blockMode)return;m_blockManager.ClearAllBlockees(this);m_oldBlockMode=blockMode;buffContainer.OnOwnerBlockModeChanged(); }
    [Rva(0xaba1c0)] public override void FinishMe(FinishReason reason) { BattleController.instance.spineOutlineManager.DisableOutlineByAnimator(animator);if(IfReasonIsDeath(reason)){data.shared.deathCnt++;if(IfReasonIsHpZero(reason)){buffContainer.OnOwnerDying();if(isInDyingState)return;}stateMachine.SwitchState((States.State)6);}BattleController.instance.logger.OnCharacterFinish(data,reason);base.FinishMe(reason); }
    [Rva(0xab9830)] public override void DoFakeDeath(RebornData rebornData) { throw new NoImpl(0xab9830); }
    [Rva(0xab9950)] public override void DoReborn(RebornData data) { throw new NoImpl(0xab9950); }
    [Rva(0xaba7d0)] public void ForceDying() { throw new NoImpl(0xaba7d0); }
    [Rva(0xac1af0)] public void RespawnSelf(Tile newTile, SharedConsts.Direction newDirection, bool spawnManually, PlayerSide side, bool ignoreAdvancedBuildableMask) { throw new NoImpl(0xac1af0); }
    [Rva(0xabcb70)] public bool MoveLikeRespawnSelf(Tile newTile, SharedConsts.Direction newDirection, bool spawnManually, PlayerSide side, bool ignoreAdvancedBuildableMask) { throw new NoImpl(0xabcb70); }
    [Rva(0xaba410)] public void FinishWithReason(FinishReason finishReason) { throw new NoImpl(0xaba410); }
    [Rva(0xabcd80)] public bool MoveLikeRespawnSelf(Tile newTile, SharedConsts.Direction newDirection, out Character charOrToken, bool spawnManually, PlayerSide side, bool ignoreAdvancedBuildableMask, bool forceSpawn) { FinishMe((FinishReason)0xb); return _MoveLikeRespawn(newTile, newDirection, out charOrToken, spawnManually, side, ignoreAdvancedBuildableMask, forceSpawn); }
    [Rva(0xabca20)] public bool MoveLikeRespawnExternal(Tile newTile, SharedConsts.Direction newDirection, out Character charOrToken, bool spawnManually, PlayerSide side, bool ignoreAdvancedBuildableMask, bool forceSpawn) { FinishMe((FinishReason)0xc);return _MoveLikeRespawn(newTile,newDirection,out charOrToken,spawnManually,side,ignoreAdvancedBuildableMask,forceSpawn); }
    [Rva(0xac75e0)] public bool _MoveLikeRespawn(Tile newTile, SharedConsts.Direction newDirection, out Character charOrToken, bool spawnManually, PlayerSide side, bool ignoreAdvancedBuildableMask, bool forceSpawn) { var card = BattleController.instance.GetDeck(side).FindCard(cardUid);
        if (BattleController.instance.GetDeck(side).SpawnCharacterOrToken(card, newDirection, newTile, false, spawnManually, true, out charOrToken, ignoreAdvancedBuildableMask, forceSpawn, false, false, false))
            return true;
        BattleController.instance.gameMode.OnCharacterRespawnFailed(this, card, side);
        return false; }
    [Rva(0xac19e0)] public Character RespawnSelfAsPredefined(string alias, Tile newTile, SharedConsts.Direction newDirection) { throw new NoImpl(0xac19e0); }
    [Rva(0xabb5c0)] public float GetDelayToRecycleTime() { throw new NoImpl(0xabb5c0); }
    [Rva(0xaba4c0)] public void FinishWithReplace(Character character) { throw new NoImpl(0xaba4c0); }
    [Rva(0xab9320)] public override void ClearAbilities() { if(_clearProjectileWhenDead)for(int i=0;i<m_abilities.count;i++)m_abilities[i].ClearProjectile();base.ClearAbilities(); }
    [Rva(0xac65e0)] public void _ClearAbilityProjectilesIfNeeded() { throw new NoImpl(0xac65e0); }
    [Rva(0xac5da0)] public void _BuildAtInternal(BuildParam characterBuildParam) { throw new NoImpl(0xac5da0); }
    [Rva(0xac73c0)] public void _InitAllModeDirection() { int n=_modes?.Length??0;for(int i=0;i<n;i++){var mode=_modes[i];if(mode!=currentMode)MapUtil.FaceTo2d(mode.bodyTransform,SharedConsts.FOUR_WAYS[(int)direction]);} }
    [Rva(0xabc450)] public void LogSnapshotIfNot() { if(!isDummy && m_snapshotTimer.isValid)BattleController.instance.logger.LogCharacterSnapshot(this);m_snapshotTimer.MarkInvalid(); }
    [Rva(0xab8c70)] public override bool CheckHasFilterTag(string unitTag) { return false; }
    [Rva(0xac1f80)] public void SetAdditionalBuildCondition(BuildableType type, AdvancedBuildableMask mask) { m_additionalBuildCondition.additionalBuildableType = type; m_additionalBuildCondition.additionalAdvancedBuildableMask = mask; }
    [Rva(0xac2030)] public void SetAdditionalBuildCondition(AdditionalBuildCondition condition) { throw new NoImpl(0xac2030); }
    [Rva(0xab7c20)] public void AddOverlapSourceId(string sourceId) { throw new NoImpl(0xab7c20); }
    [Rva(0xac1390)] public void RemoveOverlapSourceId(string sourceId) { throw new NoImpl(0xac1390); }
    [Rva(0xab7cc0)] public void AddOverlapSourceUid(uint sourceUid) { throw new NoImpl(0xab7cc0); }
    [Rva(0xac1430)] public void RemoveOverlapSourceUid(uint sourceUid) { throw new NoImpl(0xac1430); }
    [Rva(0xab7b80)] public void AddOverlapExcludeSourceId(List<string> sourceIds) { throw new NoImpl(0xab7b80); }
    [Rva(0xac12f0)] public void RemoveOverlapExcludeSourceId(List<string> sourceIds) { throw new NoImpl(0xac12f0); }
    [Rva(0xabc980)] public void ModifyOverlapTakeEffect(bool flag) { _buildCondition.overlapOptions.SetOverlapTakeEffect(flag); }
    [Rva(0xabb660)] public override EffectReplacePair[] GetEffectReplacePairs() { if(animator==null || animator.skinHooker==null) return null;var pairs=animator.skinHooker.replaceEffectPairs;if(pairs==null || pairs.Length==0)return null;return animator.skinHooker.replaceEffectPairs; }
    [Rva(0xac3670)] public override bool TryHookEffect(string originEffectKey, out string newEffectKey) { if(animator!=null)return animator.TryHookEffect(originEffectKey,out newEffectKey);newEffectKey=null;return false; }
    [Rva(0xac34b0)] public override bool TryHookAudio(string signal, string subSignal, out string newSignal, out string newSubsignal) { if(animator!=null)return animator.TryHookAudio(signal,subSignal,out newSignal,out newSubsignal);newSignal=null;newSubsignal=null;return false; }
    [Rva(0xac3800)] public override bool TryHookProjectile(string originProjectile, out string graphicProjectileKey, out string logicProjectile, out MountPointType muzzlePoint) { if(animator!=null)return animator.TryHookProjectile(originProjectile,out graphicProjectileKey,out logicProjectile,out muzzlePoint);graphicProjectileKey=null;logicProjectile=null;muzzlePoint=MountPointType.MUZZLE;return false; }
    [Rva(0xac1150)] public void RegisterReplacement(IReplacement replacement) { ClearReplacement();m_replacement=replacement;replacement.ability.Attach(this); }
    [Rva(0xac3e70)] public void UnregisterReplacement(IReplacement ability) { if(m_replacement==ability)ClearReplacement(); }
    [Rva(0xab8ec0)] public bool CheckIsCurrentReplacement(IReplacement ability) { return m_replacement==ability; }
    [Rva(0xab94c0)] public void ClearReplacement() { if(m_replacement==null)return;var another=m_replacement.ability;m_replacement=null;if(combat!=null)combat.UpdateCooldownToMatch(another,false);if(attack!=null)attack.UpdateCooldownToMatch(another,false);if(another!=null)another.Detach(); }
    [Rva(0xabbd00)] public string GetStartEffect() { if(skill is AppearSkill appear && !string.IsNullOrEmpty(appear.overrideStartEffect))return appear.overrideStartEffect;if(currentMode!=null && !string.IsNullOrEmpty(currentMode._overrideStartEffect))return currentMode._overrideStartEffect;return startEffect; }
    [Rva(0xabb4a0)] public string GetDeadEffect() { return currentMode!=null && !string.IsNullOrEmpty(currentMode._overrideDeadEffect)?currentMode._overrideDeadEffect:deadEffect; }
    [Rva(0xabadd0)] public override Blackboard GetAttackBlackboard(UnitMode mode) { Blackboard acc=null;for(int i=0;i<talents.Length;i++){if(!talents[i].CheckRootOrValidModeTalent(mode))continue;var next=talents[i].GenerateAttackBlackboard(mode);if(acc!=null)acc.Assign(next);else acc=next;}var sk=hasSkill?m_skill.GetAttackBlackboard(mode):null;if(acc==null)return sk;acc.Assign(sk);return acc; }
    [Rva(0xac6410)] public bool _CheckCanSwithToAttackState() { throw new NoImpl(0xac6410); }
    [Rva(0xac8d60)] public bool _SearchAttackTarget() { if(!hasAttack || !canUseAtkOrCbt || !attack.isReady)return false;if(m_replacement!=null && m_replacement.TryHookSearchTarget(out bool found))return found;return attackTrigger.Search(false); }
    [Rva(0xac6bb0)] public Enemy _FetchCombatTarget() { return hasCombat && m_blockManager.TryGetCombatTarget(out Enemy e) ? e : null; }
    [Rva(0xac30b0)] public void TryFaceToIdleDirection() { if(!m_disableFaceToIdleDirection.IsEnable() && m_blockManager.blockEnemyCnt==0 && ContainsAnimation("Idle",false))FaceTo(SharedConsts.FOUR_WAYS[(int)direction],false,true); }
    [Rva(0xacdca0)] public override bool isStillMotionTargetFreeWithImmuneFlag(AbnormalFlag immuneFlag, AbnormalCombo immuneCombo, MotionMode sourceMotionMode) { return isMotionTargetFreeWithImmuneFlag(immuneFlag,immuneCombo)&&blockMode!=sourceMotionMode; }
    [Rva(0xab8d00)] public virtual bool CheckInBlockRange(Entity target, float shrink) { var a=target.mapPosition;var b=mapPosition;float dy=a.y-b.y,dx=a.x-b.x;return dy*dy+dx*dx <= blockRadiusSquare-shrink; }
    [Rva(0xac8fb0)] public virtual void _SearchBlockee(bool force) { m_blockManager.SearchBlockee(this,force); }
    [Rva(0xabdc90)] public void OnBlockeeChanged() { EmitEvent(Event.ON_BLOCKEE_CHANGED);buffContainer.OnOwnerBlockeeChanged(); }
    [Rva(0xac1c70)] public void RevalidateBlockees() { if((int)blockMode!=1)return;var copy=new List<Enemy>(blockedEnemies);foreach(var e in copy)if(e==null || !e.CheckBlockable(this))m_blockManager.RemoveBlockee(this,e); }
    [Rva(0xac2720)] public void SetupSkin(UnitAnimator skin, string name) { skin.name=name;RecycleSkinIfNot();if(_animator!=null)GameObjectUtil.SetActiveIfNecessary(_animator.gameObject,false);m_currentSkin=skin;m_currentSkin.TryLoadEffectOverrideMap(ref m_effectOverrideMap);m_currentSkin.transform.SetParent(_skinHolder,false);m_currentSkin.transform.SetAsFirstSibling();m_currentSkin.Init(this);if(m_currentSkin.skinHooker!=null && data!=null && data.skinData!=null)BattleController.instance.skinHookerDataController.Register(data.skinData.skinId,m_currentSkin.skinHooker.ExportData()); }
    [Rva(0xac0e60)] public void RecycleSkinIfNot()
    {
        if(m_currentSkin!=null && m_currentSkin!=_animator)
        {
            Torappu.ObjectPool.PoolManager.Recycle(m_currentSkin);
            if(!BattleController.instance.isAutoChessMode) m_currentSkin=_animator;
        }
    }
    [Rva(0xabefc0)] public override void OnRecycle()
    {
        if(m_skill!=null)
        {
            Torappu.ObjectPool.PoolManager.Recycle(m_skill);
            m_skill=null;
        }
        RecycleSkinIfNot();
        _RecycleEquipIfNot();
        base.OnRecycle();
        m_lastTileLocateHeight=-1f;
        m_oldBlockMode=MotionMode.E_NUM;
        m_changableBlockMode=MotionMode.E_NUM;
        m_dontOccupyDeployCnt=false;
        m_originRemainingChrCntVolume=1;
        m_overrideBornTime=-1f;
    }
    [Rva(0xabf770)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(!alive)return;float h=GetTileLocateHeight();if(rootTile!=null && m_lastTileLocateHeight!=h){SetHeight(h,MathUtil.Equals(m_lastTileLocateHeight,-1f));m_lastTileLocateHeight=h;}OnBlockModeChanged();if(!alwaysBlockFree && (isBlockFree||isStunned))m_blockManager.ClearAllBlockees(this);if(!alwaysBlockFree){m_blockManager.Tick(deltaTime);_SearchBlockee(false);}if(m_snapshotTimer.isValid && m_snapshotTimer.Update(deltaTime))LogSnapshotIfNot();if(m_skill!=null)m_skill.Tick(deltaTime); }
    [Rva(0xabbf40)] public virtual float GetTileLocateHeight() { return rootTile!=null?rootTile.locateHeight:0f; }
    [Rva(0xabd480)] public override void OnAwake() { base.OnAwake();if(_skinHolder==null)_skinHolder=transform;if(m_mainTriggerCollider==null){m_mainTriggerCollider=GetComponent<Collider2D>();var circle=m_mainTriggerCollider as CircleCollider2D;if(circle!=null)m_mainTriggerColliderRadius=(FP)circle.radius;}if(_preprocessData && m_dataFlowConfig==null)m_dataFlowConfig=GetComponent<UnitDataFlowConfig>(); }
    [Rva(0xabe860)] public override void OnInit(float initHeight) { base.OnInit(initHeight);if(isPlayerCharacter || BattleController.instance.IsPredefinedAndNeedToTakeSnapshot(characterId))m_snapshotTimer.Reset((FP)RandomUtil.Range(LOG_SNAPSHOT_PERIOD_RANGE.x,LOG_SNAPSHOT_PERIOD_RANGE.y),true);if(m_skill!=null)m_skill.OnInit();for(int i=0;i<talents.Length;i++){var t=talents[i];if(t.CheckRootOrValidModeTalent(currentMode) && (!isDummy||t.attachInDummy))t.Attach(this);}_SpawnDeckBuffs(false); }
    [Rva(0xac9060)] public void _SpawnDeckBuffs(bool isRallyPointLikeSwitch) { if(m_deckBuffDatas==null || m_deckBuffBlackboard==null)return;int count=m_deckBuffDatas.Count;for(int i=0;i<count;i++){var d=m_deckBuffDatas[i];if(isRallyPointLikeSwitch && d.wontSpawnWhenRallyPointSwitch)continue;if(d.ignoreSpecialBuild && ((int)m_advancedBuildState & 1)!=0)continue;if(isDummy && !d.CheckAffectInDeckAndDummy())continue;var bb=m_deckBuffBlackboard[i];AddBuff(d.buff,null,null,bb,null,null,d.GetOverrideEffectKey());} }
    [Rva(0xabdd30)] public override void OnBorn() { var forward=SharedConsts.FOUR_WAYS[(int)direction];if(!isFixedRotation && (direction==SharedConsts.Direction.UP || direction==SharedConsts.Direction.DOWN) && Map.instance.TryGetInitialLOrR(gridPosition,out var lr))forward=(forward+SharedConsts.FOUR_WAYS[(int)lr]*0.5f).normalized;FaceTo(forward,true,false);base.OnBorn();m_dontOccupyDeployCnt=false;if(m_traitAbility!=null)m_traitAbility.Attach(this);if(m_skill!=null)m_skill.OnBorn(); }
    [Rva(0xabee30)] public override void OnReborn(RebornData data) { throw new NoImpl(0xabee30); }
    [Rva(0xabe710)] public override void OnHpZero(bool noSource, bool skipReborn) { if (stateMachine.currentStateId == (int)States.State.REBORN && !(BattleController.instance.isCooperateMode && BattleController.instance.gameMode is Torappu.Battle.GameMode.GameModeFactory.CooperateGameMode { skipRestStage: true }))
            return;
        base.OnHpZero(noSource, skipReborn); }
    [Rva(0xabf120)] public override void OnReset() { m_effectOverrideMap?.Clear();m_currentSkin=_animator;if(m_currentSkin!=null)GameObjectUtil.SetActiveIfNecessary(m_currentSkin.gameObject,true);base.OnReset();m_dynamicallyDisableClickCharacterInfo=false;m_disableClickState.SetState(DisableClickCharacterInfoReasonMask.RUNE,false);m_isBuiltPredefined=false;m_spawnMannually=false;m_freelySpawnedFromDeck=false;m_deployCostPostDeltaHandled=false;m_replacement=null;m_blockManager.Reset();if(_buildCondition.overlapOptions!=null)_buildCondition.overlapOptions.Reset();m_snapshotTimer.MarkInvalid();m_skillData=null;m_deckBuffDatas=null;m_deckBuffBlackboard=null;m_delayToRecycle=1f;m_externWithdrawGainCostFlag=true;if(_directionIndicator!=null)_directionIndicator.gameObject.SetActive(false); }
    [Rva(0xac50f0)] public override void _AssignLocalPosInternal(Vector3 localPos) { base._AssignLocalPosInternal(localPos);var spine=animator as SpineAnimator;if(spine!=null)spine.UpdateBaseline(); }
    [Rva(0xabebb0)] public override void OnLocate() { base.OnLocate();if(m_skill!=null)m_skill.OnLocate();buffContainer.OnOwnerLocate();BattleController.instance.OnCharacterLocate(this); }
    [Rva(0xabe4c0)] public override void OnFinish(FinishReason reason) { LogSnapshotIfNot();sharedData.lastFinishReason=reason;if((int)reason!=11)sharedData.originPos=null;if(m_skill!=null)m_skill.OnOwnerFinish(reason);base.OnFinish(reason);if(rootTile!=null)rootTile.OnCharacterFinished(this,reason);m_blockManager.ClearAllBlockees(this);if(BattleController.hasInstance)BattleController.instance.OnCharacterFinished(this,reason); }
    [Rva(0xab96f0)] public override StateMachine ConstructStateMachine() { throw new NoImpl(0xab96f0); }
    [Rva(0xabd320)] public override void OnAttributeDirty(AttributeType attributeType, FP oldValue) { base.OnAttributeDirty(attributeType,oldValue);switch(attributeType){case AttributeType.BLOCK_CNT:m_blockManager.UpdateBlockees(this);buffContainer.OnBlockCntChanged();return;case AttributeType.ABILITY_RANGE_FORWARD_EXTEND:foreach(var mode in _modes)mode.OnAbilityRangeForwardExtendUpdate();return;case AttributeType.TAUNT_LEVEL:UpdateHatred();return;case AttributeType.BLOCK_RADIUS_SCALE:RevalidateBlockees();return;} }
    [Rva(0xabe1a0)] public override void OnDisappearChanged(bool newValue) { throw new NoImpl(0xabe1a0); }
    [Rva(0xab8f50)] public bool CheckModeChangeBeforeAttack(int oldModeIndex) { return currentModeIndex!=oldModeIndex; }
    [Rva(0xabd6d0)] public bool OnBeforeAttack(Ability ability, bool isCombat) { if(m_skill!=null && !m_skill.OnBeforeAttack(ability,isCombat))return false;BattleController.instance.OnCharacterAtkOrCbt(this);var a=isCombat?combat:attack;int n=talents?.Length??0;for(int i=0;i<n;i++)if(talents[i].CheckRootOrValidModeTalent(currentMode) && !talents[i].OnBeforeAttack(a,isCombat))return false;buffContainer.OnBeforeAttack();return true; }
    [Rva(0xabced0)] public void OnAfterAttack(Ability ability, bool isCombat, Ability.FinishReason reason) { if(m_skill!=null)m_skill.OnAfterAttack(ability,isCombat,reason);int n=talents?.Length??0;for(int i=0;i<n;i++)if(talents[i].CheckRootOrValidModeTalent(currentMode))talents[i].OnAfterAttack(ability,isCombat,reason);buffContainer.OnAfterAttack(ability); }
    [Rva(0xabd980)] public bool OnBeforeSkill(BasicSkill skill) { if(skill==null || !skill.shouldCastLikeAttack)return true;BattleController.instance.OnCharacterAtkOrCbt(this);var a=skill.ability;int n=talents?.Length??0;for(int i=0;i<n;i++)if(talents[i].CheckRootOrValidModeTalent(currentMode) && !talents[i].OnBeforeAttack(a,false))return false;return true; }
    [Rva(0xabd100)] public void OnAfterSkill(BasicSkill skill, Ability.FinishReason reason) { if(skill==null || !skill.shouldCastLikeAttack)return;skill.cachedOperationSide=PlayerSide.DEFAULT;var a=skill.ability;int n=talents?.Length??0;for(int i=0;i<n;i++)if(talents[i].CheckRootOrValidModeTalent(currentMode))talents[i].OnAfterAttack(a,false,reason); }
    [Rva(0xabf660)] public void OnSkillStart() { if(isSkillActivatableInAbnormal)RemoveAllStatusResistableBuffs();buffContainer.OnSkillStart(skill);eventPool.Emit(Event.ON_SKILL_START,skill); }
    [Rva(0xabfad0)] public void OnToggleSkillStart() { throw new NoImpl(0xabfad0); }
    [Rva(0xabf540)] public void OnSkillRetriggered() { throw new NoImpl(0xabf540); }
    [Rva(0xabf3a0)] public void OnSkillCastSucceed() { buffContainer.OnSkillCastSucceed(skill); }
    [Rva(0xabf450)] public void OnSkillFinish() { buffContainer.OnSkillFinish(skill);eventPool.Emit(Event.ON_SKILL_FINISH,skill); }
    [Rva(0xac0470)] public override void PopulateSnapshotToHashBuilder(HashCodeBuilder builder) { throw new NoImpl(0xac0470); }
    [Rva(0xac05b0)] public override void PopulateSnapshotToStrBuilder(System.Text.StringBuilder builder) { throw new NoImpl(0xac05b0); }
    [Rva(0xab9770)] public virtual BasicSkill CreateSkill(SkillData data) { throw new NoImpl(0xab9770); }
    [Rva(0xab7e80)] public virtual Vector2 BlockeeOffsetPosSet(Vector2 offset, Enemy enemy) { return offset; }
    [Rva(0xac3fd0)] public void UpdateHatred() { var a=(FP)BattleController.s_buildCountInOneFrame+m_createdTime*HATRED_VALUE_PER_FRAME_GAP;m_hatred=TSMath.Clamp(a,FP.Zero,TAUNT_LEVEL_HATRED_GAP)+(FP)tauntLevel*TAUNT_LEVEL_HATRED_GAP; }
    [Rva(0xac3f10)] public void UpdateHatred(float newHatred) { throw new NoImpl(0xac3f10); }
    [Rva(0xab9a40)] public void EnsureSkillOnInAbnormalState() { if (!hasSkill || !isSkillActivatableInAbnormal)
            return;
        var next = skill as NextAttackOrCombatSkill;
        if (next == null || !next.IsAvailable(PlayerSide.DEFAULT) || attributes.GetAbnormalFlag(AbnormalFlag.FORCE_DISARMED))
            return;
        if (hasAttack && !attack.isReady || hasCombat && !combat.isReady || ContainsIrresistibleAbnormalFlagsBuff())
            return;
        if (next.trigger != null)
        {
            if (!next.trigger.Search(false))
                return;
        }
        else if ((attackTrigger == null || !attackTrigger.Search(false)) && (!hasCombat || _FetchCombatTarget() == null))
            return;
        RemoveAllStatusResistableBuffs(); }
    [Rva(0xac4bb0)] public void _AssignData(BattleCharacterData data, SideType sideType, PlayerSide playerSide) { m_traitAbility=_traitAbility;m_changableBlockMode=m_oldBlockMode=_blockMode;PreInit(sideType,playerSide);this.data=data;id=data.id;tmplId=data.tmplId;if(data.skinData!=null && data.skinData.TryGetBattleSkin(out var sk)){var skin=BattleController.instance.factory.CreateSkin(SkinType.CHARACTER,sk.skinOrPrefabId,id,tmplId);if(skin!=null)SetupSkin(skin,sk.skinOrPrefabId);}_PreprocessEquip();var tr=data.trait;TalentData td=null;if(tr!=null && !string.IsNullOrEmpty(tr.prefabKey))td=new TalentData{blackboard=tr.blackboard,prefabKey=tr.prefabKey,rangeId=tr.rangeId};_PreprocessTalents(data.talents,td,out var map,out var bb);_PreprocessSkill(data.mainSkill);m_defaultModeIndex=_GetDefaultModeIndex(map);m_defaultRangeId=_GetDefaultRangeId(map);if(_preprocessData && m_dataFlowConfig!=null)m_dataFlowConfig.Init(data,map);_AssignSkill(data.mainSkill,bb,map);_AssignTalents(map);_AssignTrait(data.trait);AssignDynamicAbility(data.runtimeData.dynamicAbilities);_PostProcessSharedBlackboard(); }
    [Rva(0xac7e20)] public void _PreprocessSkill(SkillData data) {
        if (data == null)
            return;
        data.InitIfNot();
        if (data.isValid)
        {
            m_skill = BattleController.instance.CreateSkill(data);
            if (m_skill == null)
                throw new ResourceException(data.prefabKey, "Failed to load!");
            m_skill.transform.parentInternal = directionTransform == null ? transform : directionTransform;
            Misc.Reset(m_skill.transform);
        }
        m_skillData = data;
    }
    [Rva(0xac89c0)] public void _RecycleEquipIfNot()
    {
        if(m_equipObjects==null || m_equipObjects.Count==0) return;
        foreach(var equip in m_equipObjects)
        {
            if(ObjectExtensions.IsDestroyedOrNull(equip.Key))
            {
                DLog.LogError(string.Format("Missing equip object on {0}.{1}",name,equip.Value));
            }
            else
            {
                equip.Key.name=equip.Value;
                Torappu.ObjectPool.PoolManager.Recycle(equip.Key);
            }
        }
        m_equipObjects.Clear();
        RecollectTalents();
        if(_modes==null) return;
        foreach(var mode in _modes)
            if(mode!=null) mode.RecollectTalents();
    }
    [Rva(0xac5290)] public void _AssignSkill(SkillData skillData, Blackboard externalBlackboard, Dictionary<string, TalentData> talentMap) { m_talentRange=string.Empty;if(m_skill==null)return;var delta=_preprocessData?m_dataFlowConfig.GetDelta(skillData.blackboard,UnitDataFlowConfig.DataType.SKILL,null):UnitDataFlowConfig.Delta.NULL;m_skill.AssignData(skillData,this,externalBlackboard,delta);if(m_skill.blackboard!=null && m_skill.blackboard.TryGetFloat("talent_range_flag",out var flag) && flag>0f)m_talentRange=skillData.rangeId;m_skill.PostprocessData(talentMap); }
    [Rva(0xac80e0)] public void _PreprocessSkin(CharSkinData skinData) { throw new NoImpl(0xac80e0); }
    [Rva(0xac6500)] public bool _CheckDontCreateSkinBeforeGameLoaded() { throw new NoImpl(0xac6500); }
    [Rva(0xac7bc0)] public void _PreprocessEquip() { Torappu.Battle.UniEquip.UniEquipUtil.ReplaceTalentPrefab(this,_modes,data.uniEquips,data.level,data.evolvePhase,data.potentialRank,directionTransform,OnEquipProcessed);_EquipProcessTrait(); }
    [Rva(0xac8270)] public void _PreprocessTalents(IList<TalentData> talentsData, TalentData traitTalentData, out Dictionary<string, TalentData> talentMap, out Blackboard skillBlackboard) { talentMap=new Dictionary<string,TalentData>();if(talentsData!=null)for(int i=0;i<talentsData.Count;i++)talentMap[talentsData[i].prefabKey]=talentsData[i];if(traitTalentData!=null)talentMap[traitTalentData.prefabKey]=traitTalentData;skillBlackboard=null;if(isDummy)return;for(int i=0;i<talents.Length;i++)if(talents[i].isRootTalent && talentMap.TryGetValue(talents[i].talentKey,out var raw))Blackboard.MergeTo(ref skillBlackboard,talents[i].GetSkillBlackboardFromRawData(raw)); }
    [Rva(0xac5560)] public void _AssignTalents(Dictionary<string, TalentData> talentMap) { for(int i=0;i<talents.Length;i++){var t=talents[i];if(t.CheckValidBySkillIndex(data.mainSkillIndex) && talentMap.TryGetValue(talents[i].talentKey,out var raw)){var d=_preprocessData?m_dataFlowConfig.GetDelta(raw.blackboard,UnitDataFlowConfig.DataType.TALENT,talents[i].talentKey):UnitDataFlowConfig.Delta.NULL;talents[i].AssignData(raw,this,d);}else talents[i].MarkInvalid();GameObjectUtil.SetActiveIfNecessary(talents[i].gameObject,false);} }
    [Rva(0xac0930)] public void ReassignTalents(Dictionary<string, TalentData> talentMap) { throw new NoImpl(0xac0930); }
    [Rva(0xac5970)] public void _AssignTrait(CharacterData.TraitData traitData) {
        if (m_traitAbility == null)
            return;
        if (traitAsTalent)
        {
            DLog.LogError("Trait work as talent but _traitAbility is not null");
            return;
        }
        var board = traitData?.blackboard == null ? new Blackboard() : new Blackboard(traitData.blackboard);
        for (int i = 0; i < talents.Length; ++i)
            if (talents[i].isValidRootTalent)
                talents[i].ProcessTraitBlackboard(board);
        string range = string.Empty;
        if (_preprocessData)
        {
            var delta = m_dataFlowConfig.GetDelta(data.trait.blackboard, UnitDataFlowConfig.DataType.TRAIT, null);
            if (!delta.IsNull())
            {
                Blackboard.MergeTo(ref board, delta.blackboard);
                if (!string.IsNullOrEmpty(delta.rangeId))
                    range = delta.rangeId;
            }
        }
        m_traitAbility.SetData(this, new Ability.Options { blackboard = board, rangeId = range });
    }
    [Rva(0xac8750)] public void _PreprocessTrait(CharacterData.TraitData traitData, out TalentData talentData) { throw new NoImpl(0xac8750); }
    [Rva(0xac6720)] public void _EquipProcessTalents() { throw new NoImpl(0xac6720); }
    [Rva(0xac6920)] public void _EquipProcessTrait() { var p=traitAbility==null?directionTransform:traitAbility.transform.parent;var added=Torappu.Battle.UniEquip.UniEquipUtil.AddTraitPrefab(data.uniEquips,data.level,data.evolvePhase,data.potentialRank,p,OnEquipProcessed);if(!traitAsTalent && added!=null)m_traitAbility=added; }
    [Rva(0xac7a70)] public virtual void _PostProcessSharedBlackboard() { bool disabled=data!=null && data.shared!=null && data.shared.blackboard.GetBoolOrDefault("disable_click_character_info",false,false);m_dynamicallyDisableClickCharacterInfo=disabled;m_disableClickState.SetState(DisableClickCharacterInfoReasonMask.RUNE,disabled); }
    [Rva(0xac6ec0)] public int _GetDefaultModeIndex(Dictionary<string, TalentData> talentMap)
    {
        int index=0;
        int count=0;
        foreach(var talent in talents)
        {
            if(talent.isRootTalent && talentMap.ContainsKey(talent.talentKey) && talent.defaultModeIndex>=0 && talent.defaultModeIndex<_modes.Length)
            {
                index=talent.defaultModeIndex;
                count++;
            }
        }
        if(hasSkill)
        {
            int candidate=m_skill.GetDefaultModeIndex(this);
            if(candidate>=0 && candidate<_modes.Length)
            {
                count++;
                index=candidate;
            }
        }
        if(count>1) DLog.LogError(string.Concat("There should be at most **ONE** talent or skill which specified defaultModeIndex, but actually are: ",count.ToString()));
        return index;
    }
    [Rva(0xac7130)] public string _GetDefaultRangeId(Dictionary<string, TalentData> talentMap)
    {
        string result=data.rangeId;
        int count=0;
        foreach(var talent in talents)
        {
            if((talent.isRootTalent || talent.affectWhenNotRootTalent) &&
                talentMap.TryGetValue(talent.talentKey,out var talentData) &&
                talent.overrideDefaultRangeId && !string.IsNullOrEmpty(talentData.rangeId))
            {
                if(talentData.rangeId!=result) count++;
                result=talentData.rangeId;
            }
        }
        if(count>1) DLog.LogError(string.Concat("There should be at most **ONE** talent or skill which specified defaultRangeId, but actually are: ",count.ToString()));
        return result;
    }
    [Rva(0xabe3f0)] public void OnEquipProcessed(string equipOriginKey, GameObject equip) { m_equipObjects[equip]=equipOriginKey; }
    [Rva(0xabb140)] public override Torappu.Battle.Abilities.AbstractBasicAttack GetCurrentAttackOrCombatAbility() {
        Abilities.AbstractBasicAttack chosen = null;
        if (isInCombat && combat != null)
            chosen = combat as Abilities.AbstractBasicAttack;
        else if (attack != null)
            chosen = attack as Abilities.AbstractBasicAttack;
        if (chosen != null)
            return chosen;
        DLog.LogError(string.Concat("character ", id, " doesn't have Attack Ability"));
        return null;
    }
    [Rva(0xabbc40)] public Ability GetSpecialModeAttack(int modeIndex) { throw new NoImpl(0xabbc40); }
    [Rva(0xac39c0)] public bool TryMarkDeployCostPostDeltaHandled() { throw new NoImpl(0xac39c0); }
    [Rva(0xabecf0)] public void OnRallyPointLikeReborn() { rootTile.OnRallyPointLikeReborn(this);BattleController.instance.OnRallyPointLikeReborn(this);BattleController.instance.eventPool.Emit((BattleEvent)28,this);_ReactivateMainTriggerCollider();_SpawnDeckBuffs(true); }
    [Rva(0xabfbc0)] public void OnTokenCategoryChanged() { var token = this as Token;
        if (token == null)
            return;
        _ReactivateMainTriggerCollider();
        BattleController.instance.OnTokenCategoryChanged(this);
        m_rootTile.OnTokenCategoryChanged(token); }
    [Rva(0xac88c0)] public void _ReactivateMainTriggerCollider() { if (m_mainTriggerCollider == null || !m_mainTriggerCollider.enabled) return; m_mainTriggerCollider.enabled = false; m_mainTriggerCollider.enabled = true; }
    [Rva(0xac23c0)] public void SetDontOccupyDeployCntFlag(bool dontOccupyDeployCnt) { m_dontOccupyDeployCnt = dontOccupyDeployCnt; }
    [Rva(0xac20e0)] public void SetDisableClickCharacterInfo(bool isDisable, DisableClickCharacterInfoReasonMask reason) { m_disableClickState.SetState(reason,isDisable); }
    [Rva(0xac21c0)] public void SetDisableFaceToIdleDirection(bool isDisable, string reason, bool alsoTryFaceToIdle) { throw new NoImpl(0xac21c0); }
    [Rva(0xac2450)] public void SetDynamicallyDisableClickCharacterInfo(bool disable) { throw new NoImpl(0xac2450); }
    [Rva(0xac2650)] public void SetWithdrawCostRecoverRatio(float ratio, bool isReset, bool limitMaxWithdrawCostByDeployUse) { throw new NoImpl(0xac2650); }
    [Rva(0xac41b0)] public void UpdateMaxEs(FP maxEsRatio) { m_maxEsRatio = maxEsRatio; }
    [Rva(0xabe270)] public virtual bool OnEntityOverlapLikeOperationSucceed(SharedConsts.Direction direction, Tile targetTile, Deck.SpawnDetailsTracker spawnDetailsTracker, bool assignDirectionToBB) { return false; }
    [Rva(0xabe320)] public void OnEntityWillOverlap(Entity entity, SharedConsts.Direction direction) { buffContainer.OnEntityWillOverlap(entity,direction); }
    [Rva(0xac4240)] public void UpdateSkillSelector(string blackboardKey, FP value) { throw new NoImpl(0xac4240); }
    [Rva(0xac43d0)] public void UpdateSkillSelector(string blackboardKey, string value) { throw new NoImpl(0xac43d0); }
    [Rva(0xabab30)] public override void GatherHudPluginTypes(List<string> pluginNames) { throw new NoImpl(0xabab30); }
    [Rva(0xabb000)] public override string GetBakeMuzzleDataPath() { if(data==null)return null;var skin=data.skinData;if(skin!=null && skin.TryGetBattleSkin(out var b))return ResourceRouter.GetBakeMuzzleDataPath(BakeMuzzleType.CHARACTER,b.skinOrPrefabId,string.IsNullOrEmpty(tmplId)?id:tmplId);return ResourceRouter.GetBakeMuzzleDataPath(BakeMuzzleType.CHARACTER,"Default",id); }
    [Rva(0xabe0d0)] public override void OnDirectionChanged() { base.OnDirectionChanged();BattleController.instance.eventPool.Emit(BattleEvent.ON_CHARACTER_DIR_CHANGE,this); }
    [Rva(0xac9400)] public Character() { throw new NoImpl(0xac9400); }
    static Character() { } // .cctor 0xac9350: static data is imported from original memory

    public enum UseIdForAudioSignalMask : byte
    {
        NONE = 0,
        ON_UNIT_BORN = 1,
        ON_UNIT_DEAD = 2,
    }

    public enum DisableClickCharacterInfoReasonMask : byte
    {
        OWNER_SETTING = 1,
        FOG = 2,
        SANDBOX = 3,
        RACING = 4,
        RUNE = 5,
    }

    public static partial class States
    {
        [Rva(0xafe8f0)] public static StateMachine ConstructStateMachine(Character owner) { throw new NoImpl(0xafe8f0); }

        public enum State
        {
            DEFAULT = 0,
            IDLE = 1,
            ATTACK = 2,
            COMBAT = 3,
            SKILL = 4,
            STUN = 5,
            DEAD = 6,
            BORN = 7,
            DISAPPEAR = 8,
            FROZEN = 9,
            REBORN = 10,
            DYING = 11,
            DIALOG = 12,
            DOZE = 13,
            TERMINAL = -1,
        }

        public partial class Blackboard : StateMachine.IBlackboard
        {
            public Character owner { get; set; }
            [Rva(0x596fb0)] public Blackboard(Character owner) { throw new NoImpl(0x596fb0); }
            [Rva(0x527f60)] public void OnReset() { }
            [Rva(0x527f60)] public void OnTick(FP deltaTime) { }
            [Rva(0x527f60)] public void OnStop() { }
            protected Blackboard() { } // Placeholder: for subclasses and for loading snapshots
        }

        public abstract partial class BasicState : HierachyStateMachine<State, Character, Blackboard>.StateNode
        {
            [Rva(0xadfc30)] public bool ShouldSwitchToAbnormalState(State currentStateAsCondition) { if(data.isDoze){if(currentStateAsCondition==State.DOZE)return false;SwitchState(State.DOZE);return true;}if(data.isStunned){if(currentStateAsCondition==State.STUN)return false;SwitchState(State.STUN);return true;}if(data.isFrozen && currentStateAsCondition!=State.FROZEN){SwitchState(State.FROZEN);return true;}return false; }
            [Rva(0xadff10)] public BasicState() { throw new NoImpl(0xadff10); }
        }

        public partial class BornState : BasicState
        {
            public FP m_remainingTime;

            [Rva(0xadff80)] public override void OnEnter(int lastState) { if(data.isBuiltPredefined && !BattleController.instance.isPlaying){SwitchState(data.isDialogTarget?State.DIALOG:State.IDLE);return;}data.PlayBornAnimationAndEffect(ref m_remainingTime,_OnLocate,false); }
            [Rva(0xae0200)] public override void OnTick(FP deltaTime) { if(data.m_overrideBornTime>0f){m_remainingTime=(FP)data.m_overrideBornTime;data.m_overrideBornTime=-1f;}m_remainingTime-=deltaTime;if(m_remainingTime>FP.Zero)return;data.OnLocate();if(ShouldSwitchToAbnormalState(State.IDLE))return;SwitchState(data.isDialogTarget?State.DIALOG:State.IDLE); }
            [Rva(0xae0130)] public override void OnExit(int newState) { data.m_isLocated=true;if(newState==(int)State.TERMINAL || newState==(int)State.DEAD || newState==(int)State.DYING)return;data.buffContainer.OnOwnerBornExit(); }
            [Rva(0xae0470)] public void _OnLocate() { data.OnLocate(); if (ShouldSwitchToAbnormalState(State.IDLE)) return; SwitchState(data.isDialogTarget ? State.DIALOG : State.IDLE); }
            [Rva(0xae0590)] public BornState() { throw new NoImpl(0xae0590); }
        }

        public partial class IdleState : BasicState
        {
            [Rva(0xafc8f0)] public override void OnEnter(int lastState) { data.TryFaceToIdleDirection();data.PlayAnimation("Idle",false,1f,false); }
            [Rva(0xafca00)] public override void OnTick(FP deltaTime) { if(data.isDialogTarget){SwitchState(State.DIALOG);return;}if(ShouldSwitchToAbnormalState(State.IDLE))return;if(data._FetchCombatTarget()!=null){SwitchState(State.COMBAT);return;}if(data._SearchAttackTarget())SwitchState(State.ATTACK); }
            [Rva(0xafcb90)] public IdleState() { throw new NoImpl(0xafcb90); }
        }

        public partial class CombatState : BasicState
        {
            public FP m_nextEscapeTime;

            [Rva(0xae0670)] public override void OnEnter(int lastState) { if(_GetTarget()!=null && data.hasCombat && data.canUseAtkOrCbt){if(!data.combat.isReady)return;_NextCombatOrExit(true);return;}SwitchState(State.IDLE); }
            [Rva(0xae09f0)] public override void OnTick(FP deltaTime) { if(ShouldSwitchToAbnormalState(State.IDLE))return;if(data.canUseAtkOrCbt){if(_GetTarget()==null){if(data.combat.isCasting)return;}else{if(!data.combat.isReady)return;_NextCombatOrExit(false);return;}}SwitchState(State.IDLE); }
            [Rva(0xae0810)] public override void OnExit(int newState) { var c=data.combat;if(c!=null)c.InterruptIfNot();if(data.hasReplacement){var raw=data.rawCombatWithoutReplacement;if(raw!=null && raw!=c)raw.InterruptIfNot();} }
            [Rva(0xae0e10)] public void _NextCombatOrExit(bool firstAttack) { if(!_StartAttack(_GetTarget(),firstAttack) && BattleController.fixedPlayTime>=m_nextEscapeTime)SwitchState(State.IDLE); }
            [Rva(0xae0f30)] public bool _StartAttack(Entity target, bool firstAttack) { if(target==null || !data.OnBeforeAttack(data.combat,true))return false;var a=data.combat;if(a.CastToTarget(target,__StartAttack_b__5_0,firstAttack))return true;data.OnAfterAttack(a,true,Ability.FinishReason.INTERRUPTED);return false; }
            [Rva(0xae0d80)] public Enemy _GetTarget() { return data._FetchCombatTarget(); }
            [Rva(0xae1180)] public CombatState() { throw new NoImpl(0xae1180); }
            [Rva(0xae0bb0)] public void __StartAttack_b__5_0(Ability ability, Ability.FinishReason reason, bool resetCd) { m_nextEscapeTime=BattleController.fixedPlayTime+ability.escapeTime;data.OnAfterAttack(ability,true,reason);if(isActiveNode && reason!=Ability.FinishReason.INTERRUPTED && data.combat.isReady)_NextCombatOrExit(false); }
        }

        public partial class DeadState : BasicState
        {
            public DG.Tweening.Tween m_tween;

            [Rva(0xae12d0)] public override void OnEnter(int lastState) { data.m_blockManager.ClearAllBlockees(data);if(!data._disableRotateWhenDead)data.FaceToFront(true,true);if((lastState!=11 || data._useSpecificDeadAnim) && data.GetAnimationTime("Die",out float t)){data.PlayAnimation("Die",true,data._useSpecificDeadAnim?1f:t/data.delayToRecycle,false);if(data._useSpecificDeadAnim)data.m_delayToRecycle=t;}_PlayAnimation(); }
            [Rva(0xae1570)] public override void OnExit(int newState) { base.OnExit(newState);m_tween=null; }
            [Rva(0xae1260)] public override bool CheckSwitchOut(int nextState) { return false; }
            [Rva(0xae1610)] public void _PlayAnimation() { var d=new __c__DisplayClass4_0{__4__this=this};BattleController.instance.CreateEffect(data.GetDeadEffect(),data,data,1f);if(!data._showDeadTweenColor || data._useSpecificDeadAnim)return;float delay=data.delayToRecycle;d.baseColor=data.animator.color;var seq=DG.Tweening.DOTween.Sequence();var g0=__c.__9__4_0??=new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_0);var s0=__c.__9__4_1??=new DG.Tweening.Core.DOSetter<float>(__c.__9.__PlayAnimation_b__4_1);seq=DG.Tweening.TweenSettingsExtensions.Append(seq,DG.Tweening.DOTween.To(g0,s0,1f,delay/3f));var g1=__c.__9__4_2??=new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_2);seq=DG.Tweening.TweenSettingsExtensions.Append(seq,DG.Tweening.DOTween.To(g1,new DG.Tweening.Core.DOSetter<float>(d.__PlayAnimation_b__3),0f,delay/3f));var g2=__c.__9__4_4??=new DG.Tweening.Core.DOGetter<float>(__c.__9.__PlayAnimation_b__4_4);seq=DG.Tweening.TweenSettingsExtensions.Append(seq,DG.Tweening.DOTween.To(g2,new DG.Tweening.Core.DOSetter<float>(d.__PlayAnimation_b__5),0f,delay/3f));m_tween=BattleUtil.Deprecated_PlayTweenInBattle(DG.Tweening.TweenSettingsExtensions.SetTarget(seq,data)); }
            [Rva(0xae1d90)] public DeadState() { throw new NoImpl(0xae1d90); }

            public sealed partial class __c__DisplayClass4_0
            {
                public DeadState __4__this;
                public Color baseColor;

                [Rva(0x52acc0)] public __c__DisplayClass4_0() { }
                [Rva(0xaffab0)] public void __PlayAnimation_b__3(float val) { __4__this.data.animator.color=new Color(baseColor.r*val,baseColor.g*val,baseColor.b*val,baseColor.a); }
                [Rva(0xaffbe0)] public void __PlayAnimation_b__5(float val) { __4__this.data.animator.color=new Color(0f,0f,0f,val*baseColor.a); }
            }

            public sealed partial class __c
            {
                public static __c __9;
                public static DG.Tweening.Core.DOGetter<float> __9__4_0;
                public static DG.Tweening.Core.DOSetter<float> __9__4_1;
                public static DG.Tweening.Core.DOGetter<float> __9__4_2;
                public static DG.Tweening.Core.DOGetter<float> __9__4_4;

                static __c() { } // .cctor 0xaffe70: static data is imported from original memory
                [Rva(0x52acc0)] public __c() { }
                [Rva(0x55cce0)] public float __PlayAnimation_b__4_0() { return 0f; }
                [Rva(0x527f60)] public void __PlayAnimation_b__4_1(float val) { }
                [Rva(0xaffaa0)] public float __PlayAnimation_b__4_2() { return 1f; }
                [Rva(0xaffaa0)] public float __PlayAnimation_b__4_4() { return 1f; }
            }
        }

        public partial class AttackState : BasicState
        {
            public FP m_nextEscapeTime;

            [Rva(0xadeb40)] public override void OnEnter(int lastState) { if(data.isDialogTarget){SwitchState(State.DIALOG);return;}if(data.hasAttack && data.attackTrigger.isReadyToTrig && (lastState>=1 || data._SearchAttackTarget()) && _StartAttack(true)){data.OnStartAttack();return;}SwitchState(State.IDLE); }
            [Rva(0xadef30)] public override void OnTick(FP deltaTime) { if(ShouldSwitchToAbnormalState(State.IDLE))return;if(!data.hasAttack || !data.canUseAtkOrCbt || data.isDialogTarget){SwitchState(State.IDLE);return;}if((!data.hasReplacement || !data.attack.isCasting) && data._FetchCombatTarget()!=null){SwitchState(State.COMBAT);return;}if(data.attack.isReady)_NextAttackOrExit(); }
            [Rva(0xaded30)] public override void OnExit(int newState) { var a=data.attack;if(a!=null)a.InterruptIfNot();if(data.hasReplacement){var normal=data.rawAttackWithoutReplacement;if(normal!=null && normal!=a)normal.InterruptIfNot();}data.OnFinishAttack(); }
            [Rva(0xadf680)] public void _NextAttackOrExit() { if(data._SearchAttackTarget() && _StartAttack(false))return;if(BattleController.fixedPlayTime>=m_nextEscapeTime)SwitchState(State.IDLE); }
            [Rva(0xadf7c0)] public bool _StartAttack(bool firstAttack) { int mode=data.currentModeIndex;if(data.isDialogTarget || !data.OnBeforeAttack(data.attack,false))return false;if(data.CheckModeChangeBeforeAttack(mode))return true;var target=data.attackTrigger.target;if(target==null || !target.alive)target=null;var a=data.attack;if(a.CastToTarget(target,__StartAttack_b__5_0,firstAttack))return true;data.OnAfterAttack(a,false,Ability.FinishReason.INTERRUPTED);return false; }
            [Rva(0xadf520)] public Entity _GetTarget() { throw new NoImpl(0xadf520); }
            [Rva(0xadf3d0)] public bool _CheckSwitchToCombat() { throw new NoImpl(0xadf3d0); }
            [Rva(0xadfb50)] public AttackState() { throw new NoImpl(0xadfb50); }
            [Rva(0xadf200)] public void __StartAttack_b__5_0(Ability ability, Ability.FinishReason reason, bool resetCd) { m_nextEscapeTime=BattleController.fixedPlayTime+ability.escapeTime;data.OnAfterAttack(ability,false,reason);if(isActiveNode && reason!=Ability.FinishReason.INTERRUPTED && data.attack.isReady)_NextAttackOrExit(); }
        }

        public partial class SkillState : BasicState
        {
            public FP m_remainingEscapeTime;

            [Rva(0xafe040)] public override void OnEnter(int lastState) { m_remainingEscapeTime=(FP)(-1);if(data.hasSkill){data.skill.OnBeforeSkillStart(_DoStartSkill);return;}SwitchState(State.IDLE); }
            [Rva(0xafe2c0)] public override void OnTick(FP deltaTime) { if(!data.canUseAbility && !data.skill.stateUninterruptible){data.skill.OnCastFailedInSkillState();SwitchState(State.IDLE);return;}if(MathUtil.GT(m_remainingEscapeTime,FP.Zero)){m_remainingEscapeTime-=deltaTime;if(MathUtil.LE(m_remainingEscapeTime,FP.Zero))SwitchState(State.IDLE);} }
            [Rva(0xafe1c0)] public override void OnExit(int newState) { data.skill.InterruptStartIfNot();data.skill.InterruptIfNot(); }
            [Rva(0xafe630)] public bool _StartSkill() { var closure=new __c__DisplayClass4_0 { __4__this=this, skill=data.skill };if(!data.OnBeforeSkill(closure.skill))return false;closure.escapeTime=closure.skill.escapeTime;if(closure.skill.Cast(new Ability.FinishCallbackDelegate(closure.__StartSkill_b__0),closure.skill.cachedOperationSide))return true;data.OnAfterSkill(closure.skill,Ability.FinishReason.INTERRUPTED);return false; }
            [Rva(0xafe540)] public void _DoStartSkill() { if(_StartSkill()){data.skill.OnEnterSkillState();return;}SwitchState(State.IDLE); }
            [Rva(0xafe810)] public SkillState() { throw new NoImpl(0xafe810); }

            public sealed partial class __c__DisplayClass4_0
            {
                public SkillState __4__this;
                public BasicSkill skill;
                public FP escapeTime;

                [Rva(0x52acc0)] public __c__DisplayClass4_0() { }
                [Rva(0xaffcd0)] public void __StartSkill_b__0(Ability ability, Ability.FinishReason reason, bool resetCd) { __4__this.data.OnAfterSkill(skill,reason);if(MathUtil.GT(escapeTime,FP.Zero)){__4__this.m_remainingEscapeTime=escapeTime;return;}__4__this.SwitchState(State.IDLE); }
            }
        }
    }

    public partial interface IReplacement
    {
        Ability ability { get; }
        TargetTrigger trigger { get; }
        bool TryHookSearchTarget(out bool isFound);
    }

    public partial struct BuildParam
    {
        public BattleCharacterData data;
        public Tile tile;
        public SharedConsts.Direction direction;
        public int cost;
        public SideType sideType;
        public IList<DeckBuff> deckBuffs;
        public IList<Blackboard> deckBlackboards;
        public PlayerSide playerSide;
        public bool dontOccupyDeployCnt;
        public AdditionalBuildCondition additionalBuildCondition;
        public Deck.Card.AdvancedCardBuildState advancedBuildState;

    }
}
