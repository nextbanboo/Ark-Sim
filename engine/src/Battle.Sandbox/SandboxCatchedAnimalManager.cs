using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Sandbox;

public partial class SandboxCatchedAnimalManager : GlobalEnvSystem.EnvManager
{
    public float _animalAppearRandomOffset;
    public float _animalCapPerTile;
    public string _trapAnimalCageKey;
    public BuffData _shinyAnimalBuff;
    public List<string> _newShinyAnimalId;
    public BuffData _newShinyAnimalBuff;
    public Vector2 _animalMoveInterval;
    public Torappu.Battle.GameMode.GameModeFactory.SandboxGameMode m_gameMode;
    public const int CATCHED_ANIMAL_ROOM_ID_PARAM = 10000;
    public const float CATCHED_ANIMAL_APPEAR_MOVE_DELAY = 0.300000012f;
    public const int FENCE_AREA_FLAG = -1;
    public List<LevelData.WaveData.FragmentData.ActionData> m_catchedAnimalActions;
    public LevelData.BranchData.PhaseData m_catchedAnimalPhase;
    public int[,] m_catchedAnimalFlagMap;
    public ListDict<Enemy, float> m_catchedAnimals;
    public Dictionary<Enemy, string> m_catchedAnimalFenceId;
    public Dictionary<int, int> m_animalRoomCapacity;
    public Dictionary<int, int> m_animalCountInRoom;
    public ListDict<int, CatchedAnimalInfo> m_animalCardInfos;
    public bool m_cachedLastSpawnCage;
    public bool m_cachedLastEnemy;
    public bool m_cachedLastEnemyIsShiny;
    public ListDict<string, uint> m_animalCardUids;
    public ListDict<uint, int> m_catchedAnimalCardCount;
    public Dictionary<int, Dictionary<string, int>> m_catchedAnimalCache;
    public ListDict<string, int> m_roomAnimalCountTmp;
    public ListDict<int, int> m_roomTilesCache;
    public ListDict<int, HashSet<int>> m_roomDiff;
    public SandboxCatchedAnimalTileBuildableChecker m_tileBuildableChecker;
    public int m_mapWidth;
    public int m_mapHeight;
    public string m_defaultFenceId;
    public string m_rareFenceId;
    public int m_unitFenceLimit;
    public int m_unitRareFenceLimit;

    public SandboxInput input
    {
        [Rva(0xf46980)] get { throw new NoImpl(0xf46980); }
    }
    public SandboxOutput output
    {
        [Rva(0xf469f0)] get { throw new NoImpl(0xf469f0); }
    }
    public SandboxV2Data configData
    {
        [Rva(0xf46510)] get { throw new NoImpl(0xf46510); }
    }
    public string trapAnimalCageKey
    {
        [Rva(0xf46ac0)] get { return _trapAnimalCageKey; }
    }
    public bool inBuildMode
    {
        [Rva(0xf46910)] get { throw new NoImpl(0xf46910); }
    }
    public PlayerSide playerSide
    {
        [Rva(0xf46a60)] get { throw new NoImpl(0xf46a60); }
    }
    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0xf46580)] get { throw new NoImpl(0xf46580); }
    }
    [Rva(0xf3ed40)] public override void Init(GlobalEnvSystem system) { throw new NoImpl(0xf3ed40); }
    [Rva(0xf42d70)] public void _OnGameStart(object arg) { throw new NoImpl(0xf42d70); }
    [Rva(0xf3f250)] public override void OnTick(FP deltaTime) { throw new NoImpl(0xf3f250); }
    [Rva(0xf43190)] public void _OnUnitBorn(object arg) { throw new NoImpl(0xf43190); }
    [Rva(0xf40d40)] public void _OnEnemyBorn(Enemy enemy) { throw new NoImpl(0xf40d40); }
    [Rva(0xf40990)] public void _OnCharacterBorn(Character character) { throw new NoImpl(0xf40990); }
    [Rva(0xf43360)] public void _OnUnitFinish(object arg) { throw new NoImpl(0xf43360); }
    [Rva(0xf41830)] public void _OnFenceFinishInBuild(Character character) { throw new NoImpl(0xf41830); }
    [Rva(0xf41e10)] public void _OnFenceFinishInNormal(Character character) { throw new NoImpl(0xf41e10); }
    [Rva(0xf42b60)] public void _OnGameReady(object arg) { throw new NoImpl(0xf42b60); }
    [Rva(0xf408f0)] public void _OnBeforeSaveMapRequest(object arg) { throw new NoImpl(0xf408f0); }
    [Rva(0xf3e8e0)] public void GetCatchedAnimalInfo(Dictionary<int, Dictionary<string, int>> data) { throw new NoImpl(0xf3e8e0); }
    [Rva(0xf3f840)] public void _DoSaveCache(object arg) { throw new NoImpl(0xf3f840); }
    [Rva(0xf3f8c0)] public void _DoSaveCache() { throw new NoImpl(0xf3f8c0); }
    [Rva(0xf3e380)] public void DoResetFromCache() { throw new NoImpl(0xf3e380); }
    [Rva(0xf3fcc0)] public string _GetEnemyIdByItem(string itemId, out bool isShiny) { throw new NoImpl(0xf3fcc0); }
    [Rva(0xf3ff70)] public string _GetItemIdByEnemy(string enemyId, bool isShiny) { throw new NoImpl(0xf3ff70); }
    [Rva(0xf40410)] public string _GetTargetFenceIdByEnemyId(string enemyId) { throw new NoImpl(0xf40410); }
    [Rva(0xf401f0)] public string _GetItemIdByEnemy(Enemy enemy) { throw new NoImpl(0xf401f0); }
    [Rva(0xf3f420)] public int _CatchedAnimalRoomId(int row, int col) { throw new NoImpl(0xf3f420); }
    [Rva(0xf3fbf0)] public int _GetCatchedAnimalRoomId(Tile tile) { throw new NoImpl(0xf3fbf0); }
    [Rva(0xf3ecc0)] public int GetCatchedAnimalRoomId(Tile tile) { throw new NoImpl(0xf3ecc0); }
    [Rva(0xf3e1b0)] public bool CheckAnimalRelatedTileReachable(Tile tileA, Tile tileB) { throw new NoImpl(0xf3e1b0); }
    [Rva(0xf3e0d0)] public static bool CheckAnimalRelatedTileReachableForRareFence(Tile tileA, Tile tileB) { throw new NoImpl(0xf3e0d0); }
    [Rva(0xf43580)] public void _ParseCatchedAnimalCards() { throw new NoImpl(0xf43580); }
    [Rva(0xf44620)] public bool _PreloadAnimalCards(string itemId, Dictionary<int, int> animalCardCount, List<BattleCharacterData> tokenPreloads) { throw new NoImpl(0xf44620); }
    [Rva(0xf44530)] public void _ParseCatchedAnimals(Dictionary<int, Dictionary<string, int>> animals) { throw new NoImpl(0xf44530); }
    [Rva(0xf43b40)] public void _ParseCatchedAnimalsInBuildMode(Dictionary<int, Dictionary<string, int>> animals) { throw new NoImpl(0xf43b40); }
    [Rva(0xf45280)] public void _RefreshCatchAnimalMapStatus() { throw new NoImpl(0xf45280); }
    [Rva(0xf3f1b0)] public bool IsCageValidTile(Tile tile) { throw new NoImpl(0xf3f1b0); }
    [Rva(0xf405f0)] public bool _IsFenceTile(int row, int col) { throw new NoImpl(0xf405f0); }
    [Rva(0xf406e0)] public bool _IsRareFenceTile(int row, int col) { throw new NoImpl(0xf406e0); }
    [Rva(0xf40550)] public bool _IsFenceTileId(string id) { throw new NoImpl(0xf40550); }
    [Rva(0xf45350)] public void _RefreshCatchAnimalMap() { throw new NoImpl(0xf45350); }
    [Rva(0xf45e20)] public void _SolveCatchedAnimalFlagViaDFS(int[,] map, int row, int col, int i, int j, int new_flag, int old_flag) { throw new NoImpl(0xf45e20); }
    [Rva(0xf44ff0)] public void _RefreshAnimalRoomCapacity() { throw new NoImpl(0xf44ff0); }
    [Rva(0xf44d90)] public void _RefreshAnimalCountInRoom() { throw new NoImpl(0xf44d90); }
    [Rva(0xf459f0)] public int _RegisterAnimalInRoom(int roomId, int count) { throw new NoImpl(0xf459f0); }
    [Rva(0xf40870)] public bool _IsRoomOverflow(int roomId) { throw new NoImpl(0xf40870); }
    [Rva(0xf402f0)] public int _GetRoomRestCap(int roomId) { throw new NoImpl(0xf402f0); }
    [Rva(0xf44b80)] public void _RecycleCatchedAnimal(Enemy enemy) { throw new NoImpl(0xf44b80); }
    [Rva(0xf45bb0)] public void _SaveAnimalCardCount() { throw new NoImpl(0xf45bb0); }
    [Rva(0xf449d0)] public void _RecycleCatchedAnimalCard(string itemId) { throw new NoImpl(0xf449d0); }
    [Rva(0xf3fac0)] public void _ForceChargeCatchedAnimalCard(uint uid, int count) { throw new NoImpl(0xf3fac0); }
    [Rva(0xf3f4b0)] public void _DoEnemyMove(Enemy enemy) { throw new NoImpl(0xf3f4b0); }
    [Rva(0xf430b0)] public void _OnPlaceAniamlFull() { throw new NoImpl(0xf430b0); }
    [Rva(0xf45540)] public void _RefreshTrapFenceAnimatorSurround(int row, int col) { throw new NoImpl(0xf45540); }
    [Rva(0xf45670)] public void _RefreshTrapFenceAnimator(int row, int col) { throw new NoImpl(0xf45670); }
    [Rva(0xf46040)] public SandboxCatchedAnimalManager() { throw new NoImpl(0xf46040); }

    public partial struct CatchedAnimalInfo {
    } // Empty shell: not translated

    public partial class SandboxCatchedAnimalTileBuildableChecker {
    } // Empty shell: not translated
}
