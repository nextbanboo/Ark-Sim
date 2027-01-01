using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ArkDexQuadrantManager : GlobalEnvSystem.EnvManager
{
    public const string LOG_QUADRANT_VISIBILITY = "[ArkDex][Duel][Quadrant][Visibility]";
    public const string LOG_QUADRANT_CLEANUP = "[ArkDex][Duel][Quadrant][Cleanup]";
    public bool _enableQuadrant;
    public int _quadrantCount;
    public string _toVisible;
    public string _toHidden;
    public Color _hiddenColor;
    public string _mapEffectKey;
    public int[,] m_tileStatus;
    public int[,] m_cacheTileStatus;
    public Torappu.Battle.Effects.Effect m_fogEffect;
    public Dictionary<Torappu.Battle.ArkDex.ArkDexPlayerSide, List<Tile>> m_quadrantTiles;
    public Dictionary<Tile, Torappu.Battle.ArkDex.ArkDexPlayerSide> m_tileToQuadrant;
    public int m_effectiveQuadrantCount;
    public Torappu.Battle.ArkDex.ArkDexPlayerSide m_localPlayerSide;
    public bool m_quadrantInited;
    public Dictionary<Trap, Renderer[]> m_hiddenTrapRenderers;
    public Torappu.DataCenter.IArkDexDataCenterRead m_dataCenter;
    public Torappu.DataCenter.ArkDexDataCenter.DataChecker m_dataChecker;
    public const string ENV_SYSTEM_KEY = "env_046_arkdexquadrant";

    public override IEnumerable<BattleEventGroup> eventGroups
    {
        [Rva(0x8756e0)] get { throw new NoImpl(0x8756e0); }
    }
    [Rva(0x872870)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0x872870); }
    [Rva(0x872a60)] public override void Init(GlobalEnvSystem envSystem) { throw new NoImpl(0x872a60); }
    [Rva(0x872c30)] public void SetDataCenterRead(Torappu.DataCenter.IArkDexDataCenterRead dataCenter) { m_dataCenter = dataCenter; }
    [Rva(0x873ba0)] public void _InitQuadrantSystem() { throw new NoImpl(0x873ba0); }
    [Rva(0x873150)] public int _GetEffectiveQuadrantCount() { throw new NoImpl(0x873150); }
    [Rva(0x874230)] public void _InitQuadrants() { throw new NoImpl(0x874230); }
    [Rva(0x8732f0)] public Torappu.Battle.ArkDex.ArkDexPlayerSide _GetQuadrantByPosition(int row, int col, int centerRow, int centerCol) { throw new NoImpl(0x8732f0); }
    [Rva(0x873a20)] public void _InitLocalPlayerSide() { throw new NoImpl(0x873a20); }
    [Rva(0x874890)] public void _ResetTileStatus() { throw new NoImpl(0x874890); }
    [Rva(0x875320)] public void _UpdateQuadrantVisibility() { throw new NoImpl(0x875320); }
    [Rva(0x874d40)] public void _SetQuadrantVisible(Torappu.Battle.ArkDex.ArkDexPlayerSide quadrant, bool visible) { throw new NoImpl(0x874d40); }
    [Rva(0x8750e0)] public void _ShowOnlyMyQuadrant() { throw new NoImpl(0x8750e0); }
    [Rva(0x874f40)] public void _ShowAllQuadrants() { throw new NoImpl(0x874f40); }
    [Rva(0x8734e0)] public void _HideAllQuadrants() { throw new NoImpl(0x8734e0); }
    [Rva(0x872f50)] public void _CreateFogEffect() { throw new NoImpl(0x872f50); }
    [Rva(0x873080)] public void _FinishFogEffect() { throw new NoImpl(0x873080); }
    [Rva(0x8733d0)] public void _HandleDataChanged(object arg) { throw new NoImpl(0x8733d0); }
    [Rva(0x872cb0)] public void _ApplyVisibilityForPhase(Torappu.Battle.ArkDex.ArkDexMainPhase phase) { throw new NoImpl(0x872cb0); }
    [Rva(0x874770)] public void _OnUnitBorn(object arg) { throw new NoImpl(0x874770); }
    [Rva(0x875170)] public void _TryHideTrapIfEnemy(Trap trap) { throw new NoImpl(0x875170); }
    [Rva(0x8737a0)] public void _HideTrap(Trap trap) { throw new NoImpl(0x8737a0); }
    [Rva(0x873550)] public void _HideEnemyTraps() { throw new NoImpl(0x873550); }
    [Rva(0x8749d0)] public void _RevealAllTraps() { throw new NoImpl(0x8749d0); }
    [Rva(0x872b40)] public bool IsTileInPlayerQuadrant(Tile tile, Torappu.Battle.ArkDex.ArkDexPlayerSide side) { throw new NoImpl(0x872b40); }
    [Rva(0x872920)] public Torappu.Battle.ArkDex.ArkDexPlayerSide GetTileQuadrant(Tile tile) { throw new NoImpl(0x872920); }
    [Rva(0x8729b0)] public IReadOnlyList<Tile> GetTilesInQuadrant(Torappu.Battle.ArkDex.ArkDexPlayerSide side) { throw new NoImpl(0x8729b0); }
    [Rva(0x8745b0)] public void _OnGameOver(object arg) { throw new NoImpl(0x8745b0); }
    [Rva(0x872df0)] public void _CleanupQuadrantSystem() { throw new NoImpl(0x872df0); }
    [Rva(0x8755c0)] public ArkDexQuadrantManager() { throw new NoImpl(0x8755c0); }
}
