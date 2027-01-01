using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Act49SidePrintingManager : GlobalEnvSystem.EnvManager, IBuffSource, IEffectSource
{
    public List<string> noneBuildableUnitList;
    public List<string> act49sideSpecialTrapList;
    public static string EVENT_SYSTEM_KEY;
    public const int CHARACTER_TILE_ADJUSTABLE_MOVECOST = 1000;
    public const float MAX_WEIGHT = 10000000f;
    public const float DISTANCE_TINT = 1000f;
    public const float TILE_EMPTY_WEIGHT_OFFSET = 1f;
    public const float TILE_NONE_WEIGHT_OFFSET = 100f;
    public const string ENEMY_TJGXB_ID = "enemy_10164_tjgxb";
    public const string ENEMY_TJGXB_ID_2 = "enemy_10164_tjgxb_2";
    public const string ENEMY_TJGLB_ID = "enemy_3013_tjglb";
    public const string ENEMY_TJGCB_ID = "enemy_3012_tjgcb";
    public const string FORBID_CHARACTER_BUILDABLE_ON_CAMP_KEY = "forbid_character_buildable_on_camp";
    public float _printFuncDelay;
    public string _characterTileKey;
    public string _characterTileTypeKey;
    public string _printDmgToEnemyKey;
    public string _printDmgToAllyKey;
    public string _printSpKey;
    public string _printInitialSpKey;
    public List<string> _enemyAbleToBlockPrintingKeys;
    public List<string> _entityAbleToBlockPrintDmgKeys;
    public string _enemyCampTileRuneKey;
    public string _enemyCampTileKey;
    public string _enemyCampTileSummonCountKey;
    public int _enemyCampTileSummonCount;
    public float _enemyCampTileSummonInterval;
    public string _enemyFoodTileKey;
    public string _enemyFoodTileSummonCountKey;
    public int _enemyFoodTileSummonCount;
    public string _enemyFortuneTileKey;
    public string _enemyFortuneTileSummonCountKey;
    public int _enemyFortuneTileSummonCount;
    public string _trapHighlandKey;
    public string _trapWhiteStoneKey;
    public string _charYinInitialSPKey;
    public float _charYinInitialSP;
    public string _charYinSPKey;
    public float _charYinSP;
    public string _charYinChargeValueKey;
    public float _charYinChargeValue;
    public string _printDmgAtkScaleBuffKey;
    public string _printDmgAtkScaleBBKey;
    public string _printDmgCustomKey;
    public BuffData _enterTileMarkBuff;
    public BuffData _buffToCarpEnemy;
    public BuffData _buffToCarpEnemyShort;
    public List<string> _entityAbleToReceivePrintingSignal;
    public BuffData _markBuffOfPrintingStart;
    public BuffData _markBuffOfPrintingEnd;
    public BuffData _baiziTrapActiveBuff;
    public BuffData _enemyTjgxbScarificeBuff;
    public BuffData _enemyTjglbScarificeBuff;
    public BuffData _enemyTjgcbScarificeBuff;
    public string _effectCampTileKey;
    public string _effectFoodTileKey;
    public string _effectFortuneTileKey;
    public string _effectHighlandTileKey;
    public string _effectTriggerTileKeyCoolDown;
    public string _effectTriggerTileKeyReady;
    public string _effectAnchorTileKey;
    public string _effectCarpTileKey;
    public string _effectEmptyTileKey;
    public string _effectPrintKey;
    public string _effectPrintKeyInactive;
    public string _effectTjglyMove;
    public string _effectSsttzLock;
    public string _tjglyMove;
    public string _printFuncActive;
    public Dictionary<GridPosition, Act49SideAddOnTileFunction> m_tileFuncDict;
    public HashSet<GridPosition> m_partialPrintTileSet;
    public Dictionary<string, float> m_enemySacrificableWithPriority;
    public PeriodicTimer m_printTimer;
    public PeriodicTimer m_printProgressTimer;
    public PeriodicTimer m_partialPrintProgressTimer;
    public PeriodicTimer m_triggerTileTimer;
    public PeriodicTimer m_summonCampTileEnemyTimer;
    public FP m_printDmgToEnemy;
    public FP m_printDmgToAlly;
    public int m_enemyCampTileSummonCount;
    public int m_enemyFoodTileSummonCount;
    public int m_enemyFortuneTileSummonCount;
    public Queue<GridPosition> m_campTileEnemyStartPos;
    public float m_printSp;
    public float m_printInitialSp;
    public float m_charYinInitialSP;
    public float m_charYinSP;
    public float m_charYinChargeValue;
    public float m_printDuration;
    public bool m_exposedPrintChargeFlag;
    public bool m_isDuringPrinting;
    public bool m_isDuringPartialPrinting;
    public bool m_enemyTjglyFindingPath;
    public List<Act49SideAnchorTileFunction> m_valideAnchorTileFuncForNextPrint;
    public List<Act49SideAnchorInfo> m_anchorInfos;
    public string m_campTileSummonEnemyKey;
    public bool m_forbiddenCharacterBuildableOnCamp;
    public ProfessionCategory m_forbiddenBuildableProfessionMask;
    public Act49sideBuildableChecker m_buildableChecker;
    public Route.Node[,] m_nextMap;
    public SPFA m_enemyTjglyPathFinder;
    public PrintEffectManager m_printEffectMgr;
    public Torappu.Battle.Effects.Effect m_ssttzLockEffect;
    public const string LOG_WORD_TILE_CAMP = "SIMPLE,,act49side_end_cnt_camp";
    public const string LOG_WORD_TILE_HIGHLAND = "SIMPLE,,act49side_end_cnt_highland";
    public const string LOG_WORD_TILE_FORTUNE = "SIMPLE,,act49side_end_cnt_fortune";

    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x83bef0)] get { throw new NoImpl(0x83bef0); }
    }
    public string campTileTrapKey
    {
        [Rva(0x83bd60)] get { throw new NoImpl(0x83bd60); }
    }
    public string fortuneTileTrapKey
    {
        [Rva(0x83c100)] get { throw new NoImpl(0x83c100); }
    }
    public string foodTileTrapKey
    {
        [Rva(0x83c080)] get { throw new NoImpl(0x83c080); }
    }
    public string highlandTileTrapKey
    {
        [Rva(0x83c180)] get { throw new NoImpl(0x83c180); }
    }
    public string anchorTileTrapKey
    {
        [Rva(0x83bc60)] get { throw new NoImpl(0x83bc60); }
    }
    public string triggerTileTrapKey
    {
        [Rva(0x83c200)] get { throw new NoImpl(0x83c200); }
    }
    public bool canChargePrint
    {
        [Rva(0x83bde0)] get { throw new NoImpl(0x83bde0); }
    }
    public float charYinChargeValue
    {
        [Rva(0x83be70)] get { return m_charYinChargeValue; }
    }
    public string campTileSummonEnemyKey
    {
        [Rva(0x83bce0)] get { return m_campTileSummonEnemyKey; }
    }
    [Rva(0x8312f0)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { }
    [Rva(0x831380)] public override void GatherBuffs(List<BuffData> buffs) { throw new NoImpl(0x831380); }
    [Rva(0x8314e0)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0x8314e0); }
    [Rva(0x831cb0)] public override void Init(GlobalEnvSystem system) { throw new NoImpl(0x831cb0); }
    [Rva(0x832cc0)] public override void OnEnvDestroy() { throw new NoImpl(0x832cc0); }
    [Rva(0x832e80)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x832e80); }
    [Rva(0x833630)] public override void OnTrigger(object param) { }
    [Rva(0x82fff0)] public bool ChargePrintTimer(float value) { throw new NoImpl(0x82fff0); }
    [Rva(0x833b90)] public void ResetTriggerTileTimer() { throw new NoImpl(0x833b90); }
    [Rva(0x832a30)] public bool IsTriggerTileTimerReady() { throw new NoImpl(0x832a30); }
    [Rva(0x834c70)] public void TriggerPrintOnDiscreteTile(GridPosition pos) { throw new NoImpl(0x834c70); }
    [Rva(0x833c70)] public void SetCanChargePrintTimer(bool value) { m_exposedPrintChargeFlag = value; }
    [Rva(0x835060)] public bool WriteTileOnFarestEmptyTile(Act49SideTileType tileType, GridPosition anchorPos) { throw new NoImpl(0x835060); }
    [Rva(0x831b90)] public Act49SideTileType GetTileFunctionType(GridPosition pos) { throw new NoImpl(0x831b90); }
    [Rva(0x830110)] public bool CheckWordTileBuildable(GridPosition pos) { throw new NoImpl(0x830110); }
    [Rva(0x8316a0)] public Enemy GetCarpTileEnemy(GridPosition pos) { throw new NoImpl(0x8316a0); }
    [Rva(0x833d00)] public bool SetTileFunctionType(GridPosition pos, Act49SideTileType type) { throw new NoImpl(0x833d00); }
    [Rva(0x8336c0)] public string ParseTileType(Act49SideTileType tileType) { throw new NoImpl(0x8336c0); }
    [Rva(0x831a00)] public float GetPrintProgress() { throw new NoImpl(0x831a00); }
    [Rva(0x830880)] public void EnemyTjglyTryFindNextCharacterTile(Enemy enemy) { throw new NoImpl(0x830880); }
    [Rva(0x831040)] public bool EnemyTjglyTryLockWithTile(Enemy enemy, GridPosition pos) { throw new NoImpl(0x831040); }
    [Rva(0x830290)] public bool EnemySsttzTryToSacrificeEnemy(Enemy source) { throw new NoImpl(0x830290); }
    [Rva(0x834d90)] public GridPosition TryFindNearestTile(GridPosition anchor, Act49SideTileType type) { throw new NoImpl(0x834d90); }
    [Rva(0x834a60)] public void TriggerPartialPrint(GridPosition startPos) { throw new NoImpl(0x834a60); }
    [Rva(0x831830)] public int GetCharacterTileMoveCost(GridPosition pos) { throw new NoImpl(0x831830); }
    [Rva(0x831ac0)] public float GetPrintingProgress() { throw new NoImpl(0x831ac0); }
    [Rva(0x833a10)] public void PlaySsttzLockEffect(GridPosition pos) { throw new NoImpl(0x833a10); }
    [Rva(0x831250)] public void FinishSsttzLockEffect() { throw new NoImpl(0x831250); }
    [Rva(0x8391d0)] public void _Print() { throw new NoImpl(0x8391d0); }
    [Rva(0x838040)] public void _PartialPrint(GridPosition startPos) { throw new NoImpl(0x838040); }
    [Rva(0x8370b0)] public void _FinishPrint() { throw new NoImpl(0x8370b0); }
    [Rva(0x836f90)] public void _FinishPartialPrint() { throw new NoImpl(0x836f90); }
    [Rva(0x838930)] public void _PrepareForPrinting() { throw new NoImpl(0x838930); }
    [Rva(0x838270)] public void _PrepareForPartialPrinting(GridPosition startPos) { throw new NoImpl(0x838270); }
    [Rva(0x837400)] public void _InitValidPartialPrintRegion(GridPosition startPos) { throw new NoImpl(0x837400); }
    [Rva(0x8381d0)] public void _PlayPrintEffect(bool isPartialPrint) { throw new NoImpl(0x8381d0); }
    [Rva(0x836eb0)] public IEnumerator _DoPrint(float delay) { throw new NoImpl(0x836eb0); }
    [Rva(0x836dd0)] public IEnumerator _DoPartialPrint(float delay) { throw new NoImpl(0x836dd0); }
    [Rva(0x836cd0)] public void _DoLatePrint() { throw new NoImpl(0x836cd0); }
    [Rva(0x836bd0)] public void _DoLatePartialPrint() { throw new NoImpl(0x836bd0); }
    [Rva(0x835450)] public void _ActiveNewCreatedBaiziTrap() { throw new NoImpl(0x835450); }
    [Rva(0x835760)] public void _ApplyPrintDamage(Entity target, bool toCharacter) { throw new NoImpl(0x835760); }
    [Rva(0x83a5a0)] public void _UpdatePrintStates() { throw new NoImpl(0x83a5a0); }
    [Rva(0x839c70)] public void _UpdatePartialPrintStates() { throw new NoImpl(0x839c70); }
    [Rva(0x835c30)] public void _CheckConnection(Tile tile) { throw new NoImpl(0x835c30); }
    [Rva(0x839350)] public void _RebuildCharacterOnTile(Character target, Tile targetTile) { throw new NoImpl(0x839350); }
    [Rva(0x836480)] public void _DealAnchorTileFunc() { throw new NoImpl(0x836480); }
    [Rva(0x8360c0)] public bool _CheckEnemyTjglyMovableTile(GridPosition pos) { throw new NoImpl(0x8360c0); }
    [Rva(0x8399f0)] public void _SummonCampTileEnemy(GridPosition startPos) { throw new NoImpl(0x8399f0); }
    [Rva(0x8359a0)] public float _CalculateEnemyTjglyTileWeight(GridPosition pos, GridPosition targetPos) { throw new NoImpl(0x8359a0); }
    [Rva(0x8362d0)] public void _CreateTjglyMoveEffect(Vector3 mapPos, SharedConsts.Direction direction) { throw new NoImpl(0x8362d0); }
    [Rva(0x832ae0)] public static bool IsValidPrintDmgTarget(Entity target) { throw new NoImpl(0x832ae0); }
    [Rva(0x839800)] public bool _ShouldTriggerConnectionCheck(Entity target) { throw new NoImpl(0x839800); }
    [Rva(0x839600)] public bool _ShouldStopConnectionCheck(Entity target) { throw new NoImpl(0x839600); }
    [Rva(0x837a00)] public bool _IsSpecialTrap(Trap trap) { throw new NoImpl(0x837a00); }
    [Rva(0x837900)] public bool _IsSpecialEnemy(Entity target) { throw new NoImpl(0x837900); }
    [Rva(0x8377f0)] public static bool _IsCharacter(Character target) { throw new NoImpl(0x8377f0); }
    [Rva(0x837b50)] public static bool _IsToken(Character target) { throw new NoImpl(0x837b50); }
    [Rva(0x837d10)] public void _OnGameOverLogWordTileSnapshot(object arg) { throw new NoImpl(0x837d10); }
    [Rva(0x83af00)] public Act49SidePrintingManager() { throw new NoImpl(0x83af00); }
    static Act49SidePrintingManager() { } // .cctor 0x83ae90: static data is imported from original memory

    public enum Act49SideTileType
    {
        None = 0,
        Pure = 1,
        Empty = 2,
        Fortune = 3,
        Food = 4,
        Camp = 5,
        Highland = 6,
        Anchor = 7,
        Trigger = 8,
        Carp = 9,
    }

    public partial class Act49SideTileListener : ITileListener
    {
        public Act49SideAddOnTileFunction m_tileFunc;

        [Rva(0x596fb0)] public Act49SideTileListener(Act49SideAddOnTileFunction func) { m_tileFunc = func; }
        [Rva(0x841ba0)] public virtual void OnEntityEnter(Entity entity) { throw new NoImpl(0x841ba0); }
        [Rva(0x841c00)] public virtual void OnEntityLeave(Entity entity) { }
        [Rva(0x841c20)] public virtual void OnLocatedCharacterUpdate(Character character) { throw new NoImpl(0x841c20); }
        protected Act49SideTileListener() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial struct Act49SideAnchorInfo : IComparable<Act49SideAnchorInfo>
    {
        public float distance;
        public Character character;
        public GridPosition anchorPos;

        [Rva(0x840b60)] public Act49SideAnchorInfo(float distance, Character character, GridPosition pos) : this() { throw new NoImpl(0x840b60); }
        [Rva(0x840940)] public int CompareTo(Act49SideAnchorInfo other) { throw new NoImpl(0x840940); }
    }

    public partial class Act49SideAddOnTileFunction
    {
        public GridPosition m_position;
        public bool m_active;
        public bool m_showEffect;
        public Tile m_tile;
        public Act49SidePrintingManager m_manager;
        public Torappu.Battle.Effects.Effect m_effect;
        public Act49SideTileListener m_listener;

        public bool showEffect
        {
            [Rva(0x71fde0)] get { return m_showEffect; }
            [Rva(0x840930)] set { m_showEffect = value; }
        }
        public virtual Act49SideTileType tileType
        {
            [Rva(0x6b69e0)] get { return default; }
        }
        [Rva(0x840820)] public Act49SideAddOnTileFunction(GridPosition pos, Act49SidePrintingManager manager) { throw new NoImpl(0x840820); }
        [Rva(0x536ad0)] public virtual void SetActive(bool activeOrNot) { m_active = activeOrNot; }
        [Rva(0x536ac0)] public virtual bool IsActive() { return m_active; }
        [Rva(0x527f60)] public virtual void Func() { }
        [Rva(0x527f60)] public virtual void Tick(FP deltaTime) { }
        [Rva(0x840670)] public virtual void Detach() { throw new NoImpl(0x840670); }
        [Rva(0x840770)] public virtual void OnLocatedCharacterUpdate(Character character) { throw new NoImpl(0x840770); }
        [Rva(0x527f60)] public virtual void OnEntityEnter(Entity entity) { }
        [Rva(0x527f60)] public virtual void OnEntityLeave(Entity entity) { }
        [Rva(0x8406f0)] public virtual string GetEffectKey() { throw new NoImpl(0x8406f0); }
        protected Act49SideAddOnTileFunction() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class Act49SideAnchorTileFunction : Act49SideAddOnTileFunction
    {
        public override Act49SideTileType tileType
        {
            [Rva(0x840dc0)] get { return Act49SideTileType.Anchor; }
        }
        [Rva(0x840cf0)] public Act49SideAnchorTileFunction(GridPosition pos, Act49SidePrintingManager manager) { throw new NoImpl(0x840cf0); }
        [Rva(0x840c40)] public override void Func() { throw new NoImpl(0x840c40); }
        [Rva(0x52e660)] public GridPosition GetPos() { return m_position; }
        [Rva(0x840ba0)] public bool CheckBuildable(BattleCharacterData characterData) { throw new NoImpl(0x840ba0); }
        protected Act49SideAnchorTileFunction() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class PrintingEffectWrapper
    {
        public static float s_triggerAudioTime;
        public static string s_hitGroundAudio;
        public Torappu.Battle.Effects.Effect m_effectInstance;
        public float m_startTime;
        public bool m_isPlaying;
        public bool m_hasTriggeredAudio;
        public Tile m_tile;
        public float m_finishTime;
        public Act49SidePrintingManager m_manager;

        public float elapsedTime
        {
            [Rva(0x859a60)] get { throw new NoImpl(0x859a60); }
        }
        public GridPosition pos
        {
            [Rva(0x859a80)] get { throw new NoImpl(0x859a80); }
        }
        [Rva(0x8599f0)] public PrintingEffectWrapper(Act49SidePrintingManager manager, Tile tile, float finishTime) { throw new NoImpl(0x8599f0); }
        [Rva(0x859570)] public void Detach() { throw new NoImpl(0x859570); }
        [Rva(0x859600)] public void Play() { throw new NoImpl(0x859600); }
        [Rva(0x8595b0)] public void Finish() { throw new NoImpl(0x8595b0); }
        [Rva(0x8597a0)] public void Update() { throw new NoImpl(0x8597a0); }
        static PrintingEffectWrapper() { } // .cctor 0x859970: static data is imported from original memory
        protected PrintingEffectWrapper() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class PrintEffectManager
    {
        public int m_effectPerFrame;
        public int m_effectCnt;
        public int m_cursor;
        public float m_finishTime;
        public bool m_isPlaying;
        public bool m_isPartialPrint;
        public List<PrintingEffectWrapper> m_effectWrappers;
        public Act49SidePrintingManager m_manager;

        [Rva(0x859070)] public void OnTick() { throw new NoImpl(0x859070); }
        [Rva(0x858da0)] public void Init(Act49SidePrintingManager manager) { throw new NoImpl(0x858da0); }
        [Rva(0x858c40)] public void Detach() { throw new NoImpl(0x858c40); }
        [Rva(0x859130)] public void StartPlay(bool isPartial) { throw new NoImpl(0x859130); }
        [Rva(0x859390)] public void _TryPlayEffectsOnTick() { throw new NoImpl(0x859390); }
        [Rva(0x859450)] public void _UpdateEffects() { throw new NoImpl(0x859450); }
        [Rva(0x859250)] public bool _ShouldShowEffect(int index) { throw new NoImpl(0x859250); }
        [Rva(0x859550)] public PrintEffectManager() { throw new NoImpl(0x859550); }
    }

    public partial class Act49sideBuildableChecker : ITileBuildableChecker
    {
        public Act49SidePrintingManager m_manager;

        [Rva(0x596fb0)] public Act49sideBuildableChecker(Act49SidePrintingManager manager) { throw new NoImpl(0x596fb0); }
        [Rva(0x8424a0)] public bool IsCharacterBuildableOnTile(Tile tile, BattleCharacterData sourceData) { throw new NoImpl(0x8424a0); }
        [Rva(0x842890)] public bool IsTileBuildable(Tile tile) { throw new NoImpl(0x842890); }
        protected Act49sideBuildableChecker() { } // Placeholder: for subclasses and for loading snapshots
    }
}
