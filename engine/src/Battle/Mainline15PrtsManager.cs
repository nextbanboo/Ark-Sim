using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Mainline15PrtsManager : GlobalEnvSystem.EnvManager
{
    public string _prtsEnemyKey;
    public string _prtsEnemyDragTileKey;
    public float _prtsSpawnCheckDistance;
    public HighlandEnemyTrapPair[] _enemyTrapKeyPairs;
    public BuffData _buffToPrtsWhenActionFinish;
    public BuffData _buffToPrtsWhenStartSubActionFailed;
    public string _effectOnDragTile;
    public string _effectMarkDragTargetPos;
    public string _prtsErrorBattleEvent;
    public string _prtsErrorUIPlugin;
    public float _prtsWriterInterval;
    public int _prtsWriterMaxLine;
    public static string EVENT_SYSTEM_KEY;
    public EnemyPrts m_prts;
    public bool m_forceBattleSpeed;
    public Vector2 m_prtsDragPos;
    public HashSet<LevelData.ActionID> m_actionPrtsHooked;
    public Queue<PrtsSubAction> m_subActionsInDoing;
    public PriorityQueue<PrtsAction> m_pendingPrtsActions;
    public int[,] m_charCountMap;
    public int[,] m_enemyCountMap;
    public int m_mapHeight;
    public int m_mapWidth;
    public List<Tile> m_sharedTileResults;
    public PrtsErrorMetaController m_prtsErrorMetaController;

    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x8b3fb0)] get { throw new NoImpl(0x8b3fb0); }
    }
    [Rva(0x8af850)] public void CreateBuffToPrts(BuffData buffData, Blackboard blackboard) { throw new NoImpl(0x8af850); }
    [Rva(0x8b0810)] public bool SkipPrtsAction(PrtsActionType actionType) { throw new NoImpl(0x8b0810); }
    [Rva(0x8af930)] public bool FilterCurrenSubAction(PrtsSubActionType actionType) { throw new NoImpl(0x8af930); }
    [Rva(0x8afa10)] public bool FilterCurrentAction(PrtsActionType actionType) { throw new NoImpl(0x8afa10); }
    [Rva(0x8b0e60)] public bool TryNextSubAction(bool doNextWhenSuccess, bool forceNext) { throw new NoImpl(0x8b0e60); }
    [Rva(0x8b1200)] public bool TryPickNextAction() { throw new NoImpl(0x8b1200); }
    [Rva(0x8b38b0)] public void _ParseMoveCreateBuffAction(PrtsAction action) { throw new NoImpl(0x8b38b0); }
    [Rva(0x8b3290)] public void _ParseMoveAndSpawnEnemyAction(PrtsAction action) { throw new NoImpl(0x8b3290); }
    [Rva(0x8b2eb0)] public void _ParseMoveAndDragSourceAction(PrtsAction action) { throw new NoImpl(0x8b2eb0); }
    [Rva(0x8b24e0)] public void _OnActionStart(PrtsAction action) { }
    [Rva(0x8b2470)] public void _OnActionFinish() { }
    [Rva(0x8b2b40)] public void _OnSubActionStartFailed() { throw new NoImpl(0x8b2b40); }
    [Rva(0x8b2a20)] public void _OnPrtsFree() { throw new NoImpl(0x8b2a20); }
    [Rva(0x8b1500)] public bool TrySpawnEnemyOnMostSurround(Tile targetTile, int priority, string enemyKeyFly, string enemyKeyHL, string enemyKeyLL) { throw new NoImpl(0x8b1500); }
    [Rva(0x8b0b00)] public void TryMoveAndCreateBuff(int priority, Vector2 targetPos, BuffData buffData, Blackboard blackboard) { throw new NoImpl(0x8b0b00); }
    [Rva(0x8b0cb0)] public void TryMoveAndDragSource(int priority, Entity source, Vector2 targetPos, BuffData buffData, Blackboard blackboard) { throw new NoImpl(0x8b0cb0); }
    [Rva(0x8afaf0)] public Tile FindMostCharacterSurroundTile() { throw new NoImpl(0x8afaf0); }
    [Rva(0x8afef0)] public Tile FindMostEnemySurroundTile() { throw new NoImpl(0x8afef0); }
    [Rva(0x8b1a00)] public bool _GetTileViaMaxDataMapFilter(Tile tile, bool excludeTileHasChar) { throw new NoImpl(0x8b1a00); }
    [Rva(0x8b1b70)] public Tile _GetTileViaMaxDataMap(int[,] dataMap, bool excludeTileHasChar, bool excludeStartEnd) { throw new NoImpl(0x8b1b70); }
    [Rva(0x8b0300)] public override void Init(GlobalEnvSystem owner) { throw new NoImpl(0x8b0300); }
    [Rva(0x8b20d0)] public void _InitPrtsHookedAction() { throw new NoImpl(0x8b20d0); }
    [Rva(0x8b0640)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x8b0640); }
    [Rva(0x8b1860)] public void Update() { throw new NoImpl(0x8b1860); }
    [Rva(0x8b0780)] public void SetForceBattleSpeed(bool enable) { m_forceBattleSpeed = enable; }
    [Rva(0x8b2bf0)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x8b2bf0); }
    [Rva(0x8b2930)] public void _OnGameOver(object arg) { throw new NoImpl(0x8b2930); }
    [Rva(0x8b2580)] public void _OnBeforeLevelActionExecute(object arg) { throw new NoImpl(0x8b2580); }
    [Rva(0x8b3d00)] public Mainline15PrtsManager() { throw new NoImpl(0x8b3d00); }
    static Mainline15PrtsManager() { } // .cctor 0x8b3c90: static data is imported from original memory

    public partial class HighlandEnemyTrapPair
    {
        public TileData.HeightType tileHeightType;
        public string enemyKey;
        public SideType trapSide;
        public AdvancedCharacterInst trapInst;

        [Rva(0x52acc0)] public HighlandEnemyTrapPair() { }
    }

    public partial class EnemyPrts
    {
        public Enemy enemy;
        public Dictionary<string, Enemy> m_draggingedEnemy;
        public Enemy m_prtsDragging;
        public GridPosition m_tracePosition;
        public HighlandEnemyTrapPair[] m_enemyTrapKeyPairs;

        [Rva(0x8af330)] public EnemyPrts(Enemy enemy, HighlandEnemyTrapPair[] enemyTrapKeyPairs) { throw new NoImpl(0x8af330); }
        [Rva(0x8af180)] public bool TracePosition(GridPosition targetPos, Vector2 offset) { throw new NoImpl(0x8af180); }
        [Rva(0x8aeab0)] public void EnableDraggingEnemy(string enemyKey) { throw new NoImpl(0x8aeab0); }
        [Rva(0x8af080)] public HighlandEnemyTrapPair GetHighlandEnemyTrapInfo(string enemyKey, TileData.HeightType heightType) { throw new NoImpl(0x8af080); }
        protected EnemyPrts() { } // Placeholder: for subclasses and for loading snapshots
    }

    public enum PrtsActionType
    {
        MOVE_AND_SPAWNENEMY = 0,
        MOVE_AND_CREATEBUFF = 1,
        MOVE_AND_DRAG_SOURCE = 2,
    }

    public enum PrtsSubActionType
    {
        MOVE_TO_ORIGIN = 0,
        MOVE_TO_DRAG = 1,
        DRAG = 2,
        SPAWN = 3,
        MOVE_TO_CREATE_BUFF = 4,
        CREATE_BUFF = 5,
        FOLLOW_BOSS = 6,
    }

    public partial struct PrtsAction : IComparable<PrtsAction>
    {
        public int priority;
        public string key;
        public Route route;
        public PrtsActionType actionType;
        public Vector2 targetPos;
        public BuffData buffData;
        public Entity source;
        public Blackboard blackboard;

        [Rva(0x8c86c0)] public int CompareTo(PrtsAction other) { throw new NoImpl(0x8c86c0); }
    }

    public partial interface PrtsSubAction
    {
        PrtsActionType actionType { get; }
        PrtsSubActionType subActionType { get; }
        bool CheckSuccess(EnemyPrts prts);
        bool StartAction(EnemyPrts prts);
        bool FinishAction(EnemyPrts prts);
    }

    public partial class PrtsErrorMetaController
    {
        public Torappu.AVG.AVGTypeWriterText m_prtsErrorWriter;
        public List<string> m_prtsErrorMsg;
        public Queue<string> m_prtsErrorMsgShowed;
        public int m_prtsErrorMsgIndex;
        public float m_interval;
        public PeriodicTimer m_timer;
        public int m_line;
        public int m_Maxline;
        public Torappu.Battle.UI.UILifePoint m_lifePoint;

        [Rva(0x8c9020)] public void Init(string prtsErrorUIPlugin, float prtsWriterInterval, int _prtsWriterMaxLine) { throw new NoImpl(0x8c9020); }
        [Rva(0x8c9540)] public void OnTick(FP deltaTime) { throw new NoImpl(0x8c9540); }
        [Rva(0x8c97e0)] public void _DoPrtsMetaErrorMsg() { throw new NoImpl(0x8c97e0); }
        [Rva(0x8c9980)] public void _OnPrtsMetaErrorMsgShowedLine() { throw new NoImpl(0x8c9980); }
        [Rva(0x52acc0)] public PrtsErrorMetaController() { }
    }
}
