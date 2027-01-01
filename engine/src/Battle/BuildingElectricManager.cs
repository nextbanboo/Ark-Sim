using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BuildingElectricManager : GlobalEnvSystem.EnvManager
{
    public Dictionary<GridPosition, ElectricPlant> m_plants;
    public Dictionary<GridPosition, PlantWorkerPair> m_plantWorkerPair;
    public Dictionary<GridPosition, Character> m_woodwork;
    public Dictionary<GridPosition, Character> m_stonework;
    public Dictionary<GridPosition, Character> m_ironwork;
    public Dictionary<GridPosition, ElectricAmplifier> m_amplifiers;
    public bool m_activeElectricSystem;
    public string m_convertBuildItemId;
    public string m_convertBuildCfgId;
    public Dictionary<string, int> m_electricMap;
    public TileElectricProp[,] m_tileElectricMap;
    public List<Tile> m_skillRangeTilesCache;
    public int m_mapWidth;
    public int m_mapHeight;
    public Torappu.Battle.SandboxV3.SandboxV3BuildManager m_buildManager;
    public Torappu.Battle.GameMode.GameModeFactory.SandboxV3BuildGameMode m_gameMode;

    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x981440)] get { throw new NoImpl(0x981440); }
    }
    public bool activeElectricSystem
    {
        [Rva(0x9812c0)] get { return m_activeElectricSystem; }
    }
    public string convertBuildingId
    {
        [Rva(0x9813e0)] get { return m_convertBuildItemId; }
    }
    public string convertBuildCfgId
    {
        [Rva(0x981380)] get { return m_convertBuildCfgId; }
    }
    public Dictionary<GridPosition, ElectricPlant> plants
    {
        [Rva(0x981730)] get { return m_plants; }
    }
    public IReadOnlyDictionary<GridPosition, PlantWorkerPair> plantWorkerPair
    {
        [Rva(0x9816d0)] get { return m_plantWorkerPair; }
    }
    public IReadOnlyDictionary<GridPosition, Character> woodwork
    {
        [Rva(0x9817f0)] get { return m_woodwork; }
    }
    public IReadOnlyDictionary<GridPosition, Character> stonework
    {
        [Rva(0x981790)] get { return m_stonework; }
    }
    public IReadOnlyDictionary<GridPosition, Character> ironwork
    {
        [Rva(0x981670)] get { return m_ironwork; }
    }
    public IReadOnlyDictionary<GridPosition, ElectricAmplifier> amplifiers
    {
        [Rva(0x981320)] get { return m_amplifiers; }
    }
    [Rva(0x97d690)] public override void Init(GlobalEnvSystem system) { throw new NoImpl(0x97d690); }
    [Rva(0x97e5c0)] public void _InitTileElectricMap() { throw new NoImpl(0x97e5c0); }
    [Rva(0x97e6c0)] public bool _IsTileInvalid(int row, int col) { throw new NoImpl(0x97e6c0); }
    [Rva(0x97dab0)] public bool TryGetTileElectricProp(int row, int col, out TileElectricProp prop) { throw new NoImpl(0x97dab0); }
    [Rva(0x980c90)] public void _UpdateTileElectricMapForPlant(Character character, int delta) { throw new NoImpl(0x980c90); }
    [Rva(0x97e770)] public static PlantWorkerPair _NewPlantWorkerPair() { throw new NoImpl(0x97e770); }
    [Rva(0x97f5f0)] public static bool _PlantNeedsWorkType(Character plantChar, WorkType workType) { throw new NoImpl(0x97f5f0); }
    [Rva(0x980350)] public void _RefreshPlantWorkerPair(Character plantCharacter) { throw new NoImpl(0x980350); }
    [Rva(0x97dbb0)] public void _AddWorkerToPlantsInRange(Character workerChar, WorkType workType) { throw new NoImpl(0x97dbb0); }
    [Rva(0x980ab0)] public void _RemoveWorkerFromAllPlants(GridPosition workerPos, WorkType workType) { throw new NoImpl(0x980ab0); }
    [Rva(0x97fa00)] public void _RefreshAmplifierPlants(Character amplifierCharacter) { throw new NoImpl(0x97fa00); }
    [Rva(0x97f8d0)] public void _RefreshAmplifierActive(ElectricAmplifier amp) { throw new NoImpl(0x97f8d0); }
    [Rva(0x97f720)] public void _RefreshAmplifierActiveForPlant(GridPosition plantPos) { throw new NoImpl(0x97f720); }
    [Rva(0x97d5c0)] public int GetElectricValue() { throw new NoImpl(0x97d5c0); }
    [Rva(0x97d0b0)] public void AssignElectricWorkerCount(Character character, WorkType workType, int count) { throw new NoImpl(0x97d0b0); }
    [Rva(0x97cd50)] public void ActiveElectricPlant(Character character, bool active, int electricValue) { throw new NoImpl(0x97cd50); }
    [Rva(0x97d950)] public bool IsElectricPlantActive(Character character) { throw new NoImpl(0x97d950); }
    [Rva(0x97cec0)] public void ApplyElectricAmplify(Character character, FP amplifier, bool add) { throw new NoImpl(0x97cec0); }
    [Rva(0x97d270)] public bool CheckElectricPlantActive(Character character, int wood, int stone, int iron) { throw new NoImpl(0x97d270); }
    [Rva(0x97d410)] public void GetElectricMap(Dictionary<string, int> electricMap) { throw new NoImpl(0x97d410); }
    [Rva(0x97feb0)] public void _RefreshElectricMap() { throw new NoImpl(0x97feb0); }
    [Rva(0x97e110)] public void _EnableElectricSystem(Character character, bool enable) { throw new NoImpl(0x97e110); }
    [Rva(0x97df30)] public ElectricPlant _CreateDefaultPlant(Character character) { throw new NoImpl(0x97df30); }
    [Rva(0x97e240)] public ElectricPlant _GetOrAddPlant(Character character, out bool added) { throw new NoImpl(0x97e240); }
    [Rva(0x97e940)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x97e940); }
    [Rva(0x97f050)] public void _OnUnitFinish(object arg) { throw new NoImpl(0x97f050); }
    [Rva(0x981050)] public BuildingElectricManager() { throw new NoImpl(0x981050); }

    public enum WorkType
    {
        WOOD = 0,
        STONE = 1,
        IRON = 2,
        ELECTRIC = 3,
        AMPLIFY = 4,
    }

    public partial class ElectricPlant
    {
        public bool active;
        public string name;
        public int amount;
        public Dictionary<FP, int> amplifier;
        public Dictionary<WorkType, int> works;

        [Rva(0x52acc0)] public ElectricPlant() { }
    }

    public partial class PlantWorkerPair
    {
        public Dictionary<WorkType, List<GridPosition>> workers;

        [Rva(0x52acc0)] public PlantWorkerPair() { }
    }

    public partial class ElectricAmplifier
    {
        public bool active;
        public Character amplifier;
        public List<GridPosition> plants;

        [Rva(0x52acc0)] public ElectricAmplifier() { }
    }

    public partial struct TileElectricProp
    {
        public int needWood;
        public int needStone;
        public int needIron;

    }
}
