using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class GridRangeDrawer : MonoBehaviour, IBattleModule
{
    public const string SHADER_UNSCALED_TIME_PROPERTY = "_UnscaledTime";
    public Color DISABLED_RANGED_COLOR;
    public Material _rangeMaterial;
    public Color _attackRangeColor;
    public Color _healRangeColor;
    public Color _skillRangeColor;
    public Color _locateRangeColor;
    public Color _overlapRangeColor;
    public MeshFilter m_meshFilter;
    public MeshRenderer m_meshRenderer;
    public List<RangeEntry> m_ranges;
    public HashSet<GridPosition> m_grids;
    public EasyMeshGenerator m_generator;
    public Material m_rangeMaterial;
    public bool m_hasGiantBoss;
    public IDrawableRange m_giantBossLocateRnage;

    public bool isEnabled
    {
        [Rva(0xb771a0)] get { throw new NoImpl(0xb771a0); }
        [Rva(0xb77210)] set { throw new NoImpl(0xb77210); }
    }
    [Rva(0xb76810)] public Mesh _CreateMesh(IList<RangeEntry> ranges) { throw new NoImpl(0xb76810); }
    [Rva(0xb762d0)] public Mesh _CreateMeshAllDirection(IList<IDrawableRange> ranges, GridPosition origin) { throw new NoImpl(0xb762d0); }
    [Rva(0xb75f60)] public void OnGameReset(BattleController controller) { throw new NoImpl(0xb75f60); }
    [Rva(0xb75e40)] public void OnGameInit(LevelData.Options levelOptions) { }
    [Rva(0xb75f00)] public void OnGameReady() { }
    [Rva(0xb75ff0)] public void OnGameStart() { }
    [Rva(0xb75ea0)] public void OnGameOver(BattleController.GameResult result) { }
    public virtual void TurnOn<T>(T unit) where T : Character { throw new NoImpl(0x0); }
    public virtual void TurnOnSkill<T>(T unit) where T : Character { throw new NoImpl(0x0); }
    public void TurnOn<T>(IList<T> units) where T : Character { throw new NoImpl(0x0); }
    public void TurnOn<T>(UnorderedArray<T> units) where T : Unit { throw new NoImpl(0x0); }
    [Rva(0xb76150)] public virtual void TurnOff() { throw new NoImpl(0xb76150); }
    [Rva(0xb76050)] public void RecordGiantBossLocateRange(IDrawableRange range) { m_hasGiantBoss=true;m_giantBossLocateRnage=range; }
    [Rva(0xb760e0)] public void ResetGiantBossLocateRange() { m_hasGiantBoss=false;m_giantBossLocateRnage=null; }
    [Rva(0xb76ee0)] public virtual void _TurnOnInternal(IList<RangeEntry> ranges, Material material) { throw new NoImpl(0xb76ee0); }
    [Rva(0xb76e80)] public virtual void _TurnOffInternal() { }
    [Rva(0xb76d80)] public Material _InitRangeMaterialIfNot() { throw new NoImpl(0xb76d80); }
    [Rva(0xb75b70)] public void Awake() { throw new NoImpl(0xb75b70); }
    [Rva(0xb761f0)] public void Update() { throw new NoImpl(0xb761f0); }
    [Rva(0xb75d20)] public void OnDestroy() { throw new NoImpl(0xb75d20); }
    [Rva(0xb77000)] public GridRangeDrawer() { throw new NoImpl(0xb77000); }

    public partial struct RangeEntry
    {
        public ObjectPtr<Unit> unit;
        public IDrawableRange range;
        public Color displayColor;

    }
}
