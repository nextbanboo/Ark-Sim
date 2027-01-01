using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Act27SideBattleManager : GlobalEnvSystem.EnvManager
{
    public Act27SideMechanismConfig[] _configs;
    public int tickPeriodic;
    public string[] _tileBlackList;
    public string _tileEffectKey;
    public string _tileEffectNightKey;
    public ProfessionCategory _paintProfessionMask;
    public Dictionary<Tile, Act27SideTileData> m_tileStatesMap;
    public List<Act27SideTileData> m_tileStatesList;
    public Dictionary<ObjectPtr<Entity>, Act27SideEntityData> m_entities;
    public List<ObjectPtr<Entity>> m_removedEntities;
    public Deck.Card m_stmbotCard;
    public HashSet<GridPosition> m_additionalTileBlackList;
    public bool m_isNightMap;
    public bool m_retainTileSideUnderChar;
    public HashSet<string> m_paintResetRetainCharIds;
    public bool m_paintCrossOnUnitBorn;
    public string[] _paintCrossExcludeCharIds;
    public HashSet<string> m_paintCrossExcludeCharIds;
    public bool m_excludeHighlandPaintTiles;
    public ProfessionCategory m_paintProfessionMask;
    public bool m_suppressGameCityPaintEnvEvents;
    public Blackboard m_gamecityEventBlackboard;
    public GameCityV2DrawBattleLogState m_gameCityV2DrawBattleLogState;
    public static string EVENT_SYSTEM_KEY;
    public static string STMBOT_KEY;
    public static string NIGHT_MAP_KEY;
    public const string INIT_ALLY_TILES_KEY = "init_ally_tiles";
    public const string INIT_ENEMY_TILES_KEY = "init_enemy_tiles";
    public const string ALLY_PROTECT_DURATION = "ally_protect_duration";
    public const string RETAIN_TILE_SIDE_UNDER_CHAR = "retain_tile_side_under_char";
    public const string PAINT_RESET_RETAIN_CHAR_IDS = "paint_reset_retain_char_ids";
    public const string PAINT_CROSS_ON_UNIT_BORN = "paint_cross_on_unit_born";
    public const string PAINT_CROSS_EXCLUDE_CHAR_IDS = "paint_cross_exclude_char_ids";
    public const string EXCLUDE_HIGHLAND_PAINT_TILES = "exclude_highland_paint_tiles";
    public const string PAINT_PROFESSION_MASK = "paint_profession_mask";

    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x7b1900)] get { throw new NoImpl(0x7b1900); }
    }
    [Rva(0x7ac9c0)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0x7ac9c0); }
    [Rva(0x7acad0)] public override void Init(GlobalEnvSystem system) { throw new NoImpl(0x7acad0); }
    [Rva(0x7af520)] public void _InitGameCityPaintConfig() { throw new NoImpl(0x7af520); }
    [Rva(0x7afb70)] public void _InitTileData() { throw new NoImpl(0x7afb70); }
    [Rva(0x7affd0)] public bool _IsEntityValid(Entity entity) { throw new NoImpl(0x7affd0); }
    [Rva(0x7b0360)] public bool _IsSwitchable(Tile tile) { throw new NoImpl(0x7b0360); }
    [Rva(0x7ae920)] public bool _CheckTileInBlackList(Tile tile) { throw new NoImpl(0x7ae920); }
    [Rva(0x7b10a0)] public bool _ShouldExcludeHighlandPaintTile(Tile tile) { throw new NoImpl(0x7b10a0); }
    [Rva(0x7aedf0)] public void _DoRemoveEntities() { throw new NoImpl(0x7aedf0); }
    [Rva(0x7acdd0)] public override void OnTick(FP deltaTime) { throw new NoImpl(0x7acdd0); }
    [Rva(0x7acf50)] public override void OnTrigger(object param) { throw new NoImpl(0x7acf50); }
    [Rva(0x7acbf0)] public void OnGameStart(object args) { throw new NoImpl(0x7acbf0); }
    [Rva(0x7af9a0)] public void _InitPredefinedSteam(string blackboardKey, MechanismSideType side) { throw new NoImpl(0x7af9a0); }
    [Rva(0x7ad3a0)] public void OnUnitBorn(object args) { throw new NoImpl(0x7ad3a0); }
    [Rva(0x7b1130)] public bool _ShouldPaintCrossOnBorn(Character character) { throw new NoImpl(0x7b1130); }
    [Rva(0x7afdb0)] public bool _IsCharIdPaintCrossExcluded(Entity entity) { throw new NoImpl(0x7afdb0); }
    [Rva(0x7b0990)] public void _PaintFourNeighbourTiles(Tile centerTile) { throw new NoImpl(0x7b0990); }
    [Rva(0x7ada40)] public void OnUnitFinish(object args) { throw new NoImpl(0x7ada40); }
    [Rva(0x7adbf0)] public void OnUnitSwitchSide(object args) { throw new NoImpl(0x7adbf0); }
    [Rva(0x7adf30)] public void RefreshEntityBuffs(Entity entity, MechanismSideType mechanismSideType, bool onToggle) { throw new NoImpl(0x7adf30); }
    [Rva(0x7ae6e0)] public void ToggleTileSideType(Tile tile, MechanismSideType mechanismSideType) { throw new NoImpl(0x7ae6e0); }
    [Rva(0x7ac240)] public void DoToggleTileSideType(Tile tile, MechanismSideType mechanismSideType, bool ignoreRetainedEntity) { throw new NoImpl(0x7ac240); }
    [Rva(0x7af340)] public float _GetAllyProtectDuration() { throw new NoImpl(0x7af340); }
    [Rva(0x7afe80)] public static bool _IsEnemyPaintBlocked(Act27SideTileData tileData, MechanismSideType targetSideType) { throw new NoImpl(0x7afe80); }
    [Rva(0x7ac130)] public bool CheckEntityRootTileSideType(Entity entity, MechanismSideType sideType) { throw new NoImpl(0x7ac130); }
    [Rva(0x7ae870)] public bool TryGetTileSideType(Tile tile, out MechanismSideType sideType) { throw new NoImpl(0x7ae870); }
    [Rva(0x7abd50)] public void AddTileBlackList(Tile tile) { throw new NoImpl(0x7abd50); }
    [Rva(0x7abe00)] public int CalculateScore(int basic, int add, Color color) { throw new NoImpl(0x7abe00); }
    [Rva(0x7af4a0)] public GameCityV2DrawBattleLogState _GetGameCityV2DrawBattleLogState() { throw new NoImpl(0x7af4a0); }
    [Rva(0x7b1260)] public void _TryEmitGameCityEvent(Tile tile, MechanismSideType targetTileSide, MechanismSideType tilePrevSide, int allyTilePrevCount) { throw new NoImpl(0x7b1260); }
    [Rva(0x7b0b70)] public void _RecordGameCityV2DrawPaint(Tile tile, MechanismSideType targetTileSide, MechanismSideType tilePrevSide) { throw new NoImpl(0x7b0b70); }
    [Rva(0x7aec50)] public int _CountSwitchablePaintableTiles() { throw new NoImpl(0x7aec50); }
    [Rva(0x7aea70)] public int _CountAllyPaintableTiles() { throw new NoImpl(0x7aea70); }
    [Rva(0x7aefd0)] public void _EmitGameCityTilePaintedToAlly(Tile tile, MechanismSideType prevSide) { throw new NoImpl(0x7aefd0); }
    [Rva(0x7aeef0)] public void _EmitGameCityPaintableBoardFilled() { throw new NoImpl(0x7aeef0); }
    [Rva(0x7b1570)] public static void _TryTriggerGameCityPaintEnv(EnvEvent ev) { throw new NoImpl(0x7b1570); }
    [Rva(0x7b00d0)] public static bool _IsGameCityDrawPaintMode() { throw new NoImpl(0x7b00d0); }
    [Rva(0x7b01e0)] public bool _IsPaintAffectedAlly(Entity entity) { throw new NoImpl(0x7b01e0); }
    [Rva(0x7b0c90)] public void _RefreshAllyEntitiesOnTile(Tile tile, MechanismSideType mechanismSideType) { throw new NoImpl(0x7b0c90); }
    [Rva(0x7af200)] public void _FlushGameCityV2DrawBattleLog() { throw new NoImpl(0x7af200); }
    [Rva(0x7b0680)] public bool _IsTileRetainedByEntity(Tile tile) { throw new NoImpl(0x7b0680); }
    [Rva(0x7af3a0)] public static string _GetEntityCharId(Entity entity) { throw new NoImpl(0x7af3a0); }
    [Rva(0x7aff00)] public bool _IsEntityInPaintResetRetainList(Entity entity) { throw new NoImpl(0x7aff00); }
    [Rva(0x7b03e0)] public bool _IsTilePersistedThroughPaintReset(Tile tile) { throw new NoImpl(0x7b03e0); }
    [Rva(0x7b08f0)] public bool _IsTileSideChangeBlockedByRetainedEntity(Tile tile, MechanismSideType targetSideType) { throw new NoImpl(0x7b08f0); }
    [Rva(0x7b0ed0)] public void _ResetPaintableTilesToNoneForLoop() { throw new NoImpl(0x7b0ed0); }
    [Rva(0x7b1720)] public Act27SideBattleManager() { throw new NoImpl(0x7b1720); }
    static Act27SideBattleManager() { } // .cctor 0x7b1630: static data is imported from original memory

    public partial struct Act27SideMechanismConfig
    {
        public string effectOnSwitchBegin;
        public BuffData[] buffToAllyOnToggle;
        public BuffData[] buffToEnemyOnToggle;
        public BuffData[] buffsToAlly;
        public BuffData[] buffsToEnemy;
        public BuffData[] buffsToEnemyGameCity;
        public BuffData[] buffsToAllyGameCity;

    }

    public partial class Act27SideTileData
    {
        public PeriodicTicker refreshTicker;
        public PeriodicTicker durationTicker;
        public PeriodicTicker allyProtectTicker;
        public MechanismSideType tileSideType;
        public MechanismSideType cachedType;
        public Tile tile;
        public Torappu.Battle.Effects.Effect tileEffect;
        public bool m_isAllyProtected;

        [Rva(0x7b5570)] public Act27SideTileData(int tickPeriodic, int maxDuration, Tile tile) { throw new NoImpl(0x7b5570); }
        [Rva(0x7b54a0)] public bool OnTick() { throw new NoImpl(0x7b54a0); }
        [Rva(0x7b5520)] public void StartAllyProtect(float duration) { throw new NoImpl(0x7b5520); }
        [Rva(0x7b5480)] public void ClearAllyProtect() { throw new NoImpl(0x7b5480); }
        [Rva(0x7b5490)] public bool IsAllyProtectedFromEnemyPaint() { throw new NoImpl(0x7b5490); }
        protected Act27SideTileData() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class Act27SideEntityData
    {
        public MechanismSideType mechanismSideType;
        public List<uint> buffUids;
        public bool isRemoved;
        public bool isPaintAffectedAlly;

        [Rva(0x7b53f0)] public Act27SideEntityData() { throw new NoImpl(0x7b53f0); }
    }

    public enum MechanismSideType
    {
        ALLY = 0,
        ENEMY = 1,
        NONE = 2,
    }

    public partial class GameCityV2DrawBattleLogState
    {
        public Dictionary<Tile, int> tileChangeCount;
        public int floorWhite;
        public int floorRed;
        public int floorFullWhite;
        public int floorMaxChange;

        [Rva(0x7cd700)] public GameCityV2DrawBattleLogState() { throw new NoImpl(0x7cd700); }
    }
}
