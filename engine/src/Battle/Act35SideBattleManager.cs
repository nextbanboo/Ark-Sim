using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Act35SideBattleManager : GlobalEnvSystem.EnvManager, IAudioSource
{
    public List<BuffData> _charNotLocatedBuffs;
    public List<BuffData> _charLocatedBuffs;
    public List<BuffData> _enemyBuffs;
    public List<BuffData> _linkBuffs;
    public BuffData _linkEffectKeyUp;
    public BuffData _linkEffectKeyDown;
    public BuffData _linkEffectKeyLeft;
    public BuffData _linkEffectKeyRight;
    public BuffData _transEffectKeyUp;
    public BuffData _transEffectKeyDown;
    public BuffData _transEffectKeyLeft;
    public BuffData _transEffectKeyRight;
    public string _gemsBornAudioKey;
    public int _gemsEliminatedAudioLimit;
    public string _gemsBigEliminatedAudioKey;
    public string _gemsEliminatedAudioKey;
    public int[,] m_areaIdMap;
    public int[,] m_gemsTypeMap;
    public int m_mapWidth;
    public int m_mapHeight;
    public bool m_isGameStart;
    public int m_eliminatedGemsCount;
    public int m_linkedGemsCount;
    public Act35SideGemsTileBuildableChecker m_tileBuildableChecker;
    public Dictionary<int, Area> m_areaIdToArea;
    public Dictionary<int, int> m_areaIdToSubAreaCount;
    public Dictionary<GridPosition, GemsEnemy> m_gemsPosToEnemy;
    public List<Area> m_invalidAreas;
    public static List<string> ExcludedTileKey;
    public const string EVENT_SYSTEM_KEY = "env_017_act35side";
    public const int AREA_ID_PARAM = 1000;
    public const int INIT_AREA_FLAG = -1;
    public const float WAIT_TIME = 9999999f;
    public const string GEMS_TYPE_KEY = "gems_type";
    public const string GEMS_ENEMY_ID = "enemy_10009_sggem";
    public const string LINK_TRAP_ID = "trap_182_sglink";
    public const string EVENT_SWITCH_TO_CLEAR = "event_switch_to_clear";
    public const string EVENT_TAKE_DAMAGE_CLEAR = "event_take_damage_clear";
    public const int CONDUCTED_DAMAGE = 1;
    public const string LOG_ELIMINATE = "SIMPLE,,eliminate";
    public const string LOG_LINK = "SIMPLE,,link";

    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x7c5390)] get { throw new NoImpl(0x7c5390); }
    }
    [Rva(0x7bf670)] public override void Init(GlobalEnvSystem envSystem) { throw new NoImpl(0x7bf670); }
    [Rva(0x7bf9f0)] public override void OnTrigger(object param) { throw new NoImpl(0x7bf9f0); }
    [Rva(0x7bf390)] public void GatherAudio(List<string> results) { throw new NoImpl(0x7bf390); }
    [Rva(0x7bf470)] public int GetGemsCount(bool excludeLinkGems) { throw new NoImpl(0x7bf470); }
    [Rva(0x7bed30)] public bool CheckIfOnGemsTile(GridPosition gridPosition, bool excludeLinkGems) { throw new NoImpl(0x7bed30); }
    [Rva(0x7bec20)] public static bool CheckIfOnExcludedTile(GridPosition gridPosition) { throw new NoImpl(0x7bec20); }
    [Rva(0x7bee60)] public void EliminateGemsByPositionAndDirection(int row, int col, SharedConsts.Direction direction) { throw new NoImpl(0x7bee60); }
    [Rva(0x7c0220)] public bool SummonGemsEnemyOnTileWithoutRefresh(int row, int col, GemsType type) { throw new NoImpl(0x7c0220); }
    [Rva(0x7c0150)] public bool SummonGemsEnemyOnTileAndRefresh(int row, int col, GemsType type) { throw new NoImpl(0x7c0150); }
    [Rva(0x7bff40)] public void SummonGemsEnemyOnLine(int row, int col, GemsType type, SharedConsts.Direction direction) { throw new NoImpl(0x7bff40); }
    [Rva(0x7bfe50)] public void RefreshAndCheckMap() { throw new NoImpl(0x7bfe50); }
    [Rva(0x7bfbe0)] public void RefreshAndCheckMapByPos(int row, int col) { throw new NoImpl(0x7bfbe0); }
    [Rva(0x7c0a60)] public void UpdateMaxLinkedGemsCount(int row, int col) { throw new NoImpl(0x7c0a60); }
    [Rva(0x7c3500)] public void _OnGameStart(object arg) { throw new NoImpl(0x7c3500); }
    [Rva(0x7c3790)] public void _OnGemsClear(Enemy enemy) { throw new NoImpl(0x7c3790); }
    [Rva(0x7c2bb0)] public void _OnClearGemsTakeDamage(Entity entity) { throw new NoImpl(0x7c2bb0); }
    [Rva(0x7c3bb0)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x7c3bb0); }
    [Rva(0x7c3150)] public void _OnEnemyBorn(Enemy enemy) { throw new NoImpl(0x7c3150); }
    [Rva(0x7c28f0)] public void _OnCharacterBorn(Character character) { throw new NoImpl(0x7c28f0); }
    [Rva(0x7c33b0)] public void _OnGameOver(object arg) { throw new NoImpl(0x7c33b0); }
    [Rva(0x7c25a0)] public void _CountAndRemoveGems(GemsEnemy gemsEnemy) { throw new NoImpl(0x7c25a0); }
    [Rva(0x7c3dd0)] public void _RemoveDeBuffsFromCharacter(Enemy enemy) { throw new NoImpl(0x7c3dd0); }
    [Rva(0x7c0b80)] public void _AddLinkEffectBuff(Entity owner, int row, int col) { throw new NoImpl(0x7c0b80); }
    [Rva(0x7c0e60)] public void _AddTransEffectBuff(Entity owner, Area.SubClearArea subClearArea, int row, int col) { throw new NoImpl(0x7c0e60); }
    [Rva(0x7c2800)] public int _GetAreaId(int row, int col) { throw new NoImpl(0x7c2800); }
    [Rva(0x7c4140)] public void _RemoveInvalidAreasFromMap() { throw new NoImpl(0x7c4140); }
    [Rva(0x7c1d10)] public void _CheckAndEliminateGemsInMap() { throw new NoImpl(0x7c1d10); }
    [Rva(0x7c1a40)] public void _CheckAndEliminateGemsByPos(int row, int col) { throw new NoImpl(0x7c1a40); }
    [Rva(0x7c1b80)] public void _CheckAndEliminateGemsInArea(Area area) { throw new NoImpl(0x7c1b80); }
    [Rva(0x7c1e90)] public void _CheckAndEliminateGemsInSubArea(Area area, Area.SubClearArea subClearArea) { throw new NoImpl(0x7c1e90); }
    [Rva(0x7c4830)] public void _ResetAreaIdMap() { throw new NoImpl(0x7c4830); }
    [Rva(0x7c43c0)] public void _ResetAreaIdMapByArea(Area area) { throw new NoImpl(0x7c43c0); }
    [Rva(0x7c4600)] public void _ResetAreaIdMapByPos(int row, int col, bool checkNear) { throw new NoImpl(0x7c4600); }
    [Rva(0x7c4c20)] public void _UpdateAreaMap() { throw new NoImpl(0x7c4c20); }
    [Rva(0x7c4b60)] public void _UpdateAreaMapByPos(int row, int col) { throw new NoImpl(0x7c4b60); }
    [Rva(0x7c49e0)] public void _UpdateAllSubArea() { throw new NoImpl(0x7c49e0); }
    [Rva(0x7c4da0)] public void _UpdateSubArea(Area area) { throw new NoImpl(0x7c4da0); }
    [Rva(0x7c3d60)] public void _PrintAreaMap() { }
    [Rva(0x7c2650)] public static int _GenerateAreaId(int row, int col) { throw new NoImpl(0x7c2650); }
    [Rva(0x7c26e0)] public int _GenerateSubAreaId(int id) { throw new NoImpl(0x7c26e0); }
    [Rva(0x7c2330)] public bool _CheckIfSubAreaIsUninitialized(int row, int col) { throw new NoImpl(0x7c2330); }
    [Rva(0x7c2480)] public bool _CheckIfTileIsSpecificGemsType(int row, int col, GemsType type) { throw new NoImpl(0x7c2480); }
    [Rva(0x7c1240)] public void _AssignAreaIdsInPrimaryMap(int i, int j, int newId) { throw new NoImpl(0x7c1240); }
    [Rva(0x7c15d0)] public void _AssignSubAreaIdsWithinArea(int i, int j, Area area, int subId) { throw new NoImpl(0x7c15d0); }
    [Rva(0x7c5120)] public Act35SideBattleManager() { throw new NoImpl(0x7c5120); }
    static Act35SideBattleManager() { } // .cctor 0x7c4fd0: static data is imported from original memory

    public enum GemsType
    {
        Null = 0,
        Clear = 1,
        Polluted = 2,
    }

    public partial class Area
    {
        public int areaId;
        public HashSet<GridPosition> gemsPosList;
        public Dictionary<int, SubClearArea> subClearAreaDir;

        [Rva(0x52acc0)] public Area() { }

        public partial class SubClearArea
        {
            public HashSet<GridPosition> clearGridPositionList;
            public HashSet<GridPosition> nearGridPositionList;

            [Rva(0x52acc0)] public SubClearArea() { }
        }
    }

    public partial class GemsEnemy
    {
        public Enemy enemy;
        public bool isLink;

        [Rva(0x52acc0)] public GemsEnemy() { }
    }

    public partial class Act35SideGemsTileBuildableChecker : ITileBuildableChecker
    {
        public Act35SideBattleManager m_manager;

        [Rva(0x7c5840)] public Act35SideGemsTileBuildableChecker(Act35SideBattleManager manager) { throw new NoImpl(0x7c5840); }
        [Rva(0x7c5680)] public bool IsCharacterBuildableOnTile(Tile tile, BattleCharacterData sourceData) { throw new NoImpl(0x7c5680); }
        protected Act35SideGemsTileBuildableChecker() { } // Placeholder: for subclasses and for loading snapshots
    }
}
