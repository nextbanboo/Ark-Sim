using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.AutoChess;

public partial class AutoChessMapAreaManager
{
    public HashSet<GridPosition> m_currentBattleGrids;
    public HashSet<GridPosition> m_currentHandGrids;
    public ListDict<int, List<GridPosition>> m_equipHandGrids;
    public ListDict<int, List<GridPosition>> m_charHandGrids;
    public ListDict<GridPosition, KeyValuePair<int, int>> m_handPositionIndex;
    public MapSettings m_settings;
    public EnumIntDictionary<MapAreaType, HashSet<GridPosition>> m_areaValidGrids;
    public EnumIntDictionary<MapAreaType, List<Rect>> m_areaRects;
    public ListDict<int, GridPosition> m_areaOffset;
    public ListDict<int, GridPosition> m_overrideLevelDataOffset;
    public ListDict<int, int> m_playerIndexOffset;
    public ListDict<int, MapAreaType> m_playerIndex2Area;
    public Dictionary<MapAreaType, int> m_battleArea2PlayerIndex;
    public List<ObjectPtr<Entity>> m_tmpEntitiesOnTile;
    public EnumIntDictionary<MapLayer, HashSet<GridPosition>> m_mapBattleValidGrids;
    public HashSet<GridPosition> m_mapValidGrids;

    public HashSet<GridPosition> currentBattleGrids
    {
        [Rva(0xc27700)] get { return m_currentBattleGrids; }
    }
    public HashSet<GridPosition> currentHandGrids
    {
        [Rva(0xc27760)] get { return m_currentHandGrids; }
    }
    public List<GridPosition> equipHandGrids
    {
        [Rva(0xc277c0)] get { throw new NoImpl(0xc277c0); }
    }
    public List<GridPosition> charHandGrids
    {
        [Rva(0xc27660)] get { throw new NoImpl(0xc27660); }
    }
    [Rva(0xc224c0)] public void Start() { throw new NoImpl(0xc224c0); }
    [Rva(0xc21280)] public HashSet<GridPosition> FetchBattleValidMapGrids(MapLayer mapLayer) { throw new NoImpl(0xc21280); }
    [Rva(0xc22ad0)] public void UpdateMapTiles() { throw new NoImpl(0xc22ad0); }
    [Rva(0xc22520)] public bool TryConvertPosition(int posCode, int playerIndex, AutoChessItemType itemType, out GridPosition position) { throw new NoImpl(0xc22520); }
    [Rva(0xc22990)] public bool TryGetPlayerAreaIndexOffset(int playerIndex, out int offset) { throw new NoImpl(0xc22990); }
    [Rva(0xc22650)] public bool TryGetLevelPositionOffset(int playerIndex, out GridPosition offset) { throw new NoImpl(0xc22650); }
    [Rva(0xc22830)] public bool TryGetLevelPositionOffset(MapAreaType mapAreaType, out GridPosition offset) { throw new NoImpl(0xc22830); }
    [Rva(0xc22150)] public bool InArea(MapAreaType mapAreaType, GridPosition gridPosition) { throw new NoImpl(0xc22150); }
    [Rva(0xc215f0)] public List<Rect> GetAreaRects(MapAreaType mapAreaType) { throw new NoImpl(0xc215f0); }
    [Rva(0xc21de0)] public MapAreaType GetPlayerBattleArea(int playerIndex) { throw new NoImpl(0xc21de0); }
    [Rva(0xc216e0)] public HashSet<GridPosition> GetAreaValidGrids(MapAreaType mapAreaType) { throw new NoImpl(0xc216e0); }
    [Rva(0xc22fb0)] public bool _CheckInRect(GridPosition pos, Rect rect) { throw new NoImpl(0xc22fb0); }
    [Rva(0xc213b0)] public int FetchBossAreaLRBoundary(GridPosition position) { throw new NoImpl(0xc213b0); }
    [Rva(0xc21a80)] public MapAreaType GetMapAreaType(GridPosition pos, bool showError) { throw new NoImpl(0xc21a80); }
    [Rva(0xc21850)] public int GetMapAreaPlayerIndex(GridPosition pos) { throw new NoImpl(0xc21850); }
    [Rva(0xc222e0)] public int NormalizesdChessPosition(GridPosition pos, out bool flipped) { throw new NoImpl(0xc222e0); }
    [Rva(0xc22240)] public GridPosition NormalizesdChessBattlePosition(GridPosition pos, out bool flipped) { throw new NoImpl(0xc22240); }
    [Rva(0xc24830)] public GridPosition _NormalizedChessBattlePosition(GridPosition pos, out bool flipped) { throw new NoImpl(0xc24830); }
    [Rva(0xc23290)] public GridPosition _FlipNormalizedPos(GridPosition gridPos) { throw new NoImpl(0xc23290); }
    [Rva(0xc21e90)] public int GetRealPosition(int encodePosition, int playerIndex, out bool flipped) { throw new NoImpl(0xc21e90); }
    [Rva(0xc26de0)] public void _UpdateMapValidGrids() { throw new NoImpl(0xc26de0); }
    [Rva(0xc22400)] public void ResetIndexer(bool enableViewMultiBattle) { throw new NoImpl(0xc22400); }
    [Rva(0xc26340)] public void _ResetPlayerIndexer(bool enableViewMultiBattle) { throw new NoImpl(0xc26340); }
    [Rva(0xc26050)] public void _ResetPlayerIndexerInSelfBattle(bool enableViewMultiBattle) { throw new NoImpl(0xc26050); }
    [Rva(0xc25e90)] public void _ResetPlayerIndexerInHelpBattle() { throw new NoImpl(0xc25e90); }
    [Rva(0xc25810)] public void _ResetPlayerIndexerInBossBattle(bool enableViewMultiBattle) { throw new NoImpl(0xc25810); }
    [Rva(0xc25bf0)] public void _ResetPlayerIndexerInBossPrepare(bool enableViewMultiBattle) { throw new NoImpl(0xc25bf0); }
    [Rva(0xc25570)] public void _ResetPlayerIndexerDefault(bool enableViewMultiBattle) { throw new NoImpl(0xc25570); }
    [Rva(0xc238d0)] public int _GetBossPrepareMapIndex() { throw new NoImpl(0xc238d0); }
    [Rva(0xc24ee0)] public void _ResetBattleAreaIndexer(bool inBattle) { throw new NoImpl(0xc24ee0); }
    [Rva(0xc251a0)] public void _ResetHandAreaIndexer() { throw new NoImpl(0xc251a0); }
    [Rva(0xc24ae0)] public void _RefreshHandAreaIndexer(int playerIndex, int indexOffset, bool bossRound, List<GridPosition> charGrids, List<GridPosition> equipGrids) { throw new NoImpl(0xc24ae0); }
    [Rva(0xc23b20)] public MapAreaType _GetCharHandMapArea(int index, bool bossRound, bool isRightPlayer) { throw new NoImpl(0xc23b20); }
    [Rva(0xc23c00)] public MapAreaType _GetEquipHandMapArea(int index, bool bossRound, bool isRightPlayer) { throw new NoImpl(0xc23c00); }
    [Rva(0xc243b0)] public void _InitMapArea() { throw new NoImpl(0xc243b0); }
    [Rva(0xc24730)] public bool _IsAreaNeedFlip(MapAreaType mapAreaType) { throw new NoImpl(0xc24730); }
    [Rva(0xc247b0)] public bool _IsBattleArea(MapAreaType mapAreaType) { throw new NoImpl(0xc247b0); }
    [Rva(0xc230b0)] public void _EnableTile(Tile tile, bool enable) { throw new NoImpl(0xc230b0); }
    [Rva(0xc233c0)] public void _GatherRectGrids(MapAreaType mapAreaType, string areaRectStr) { throw new NoImpl(0xc233c0); }
    [Rva(0xc23cc0)] public void _HideEntity(Entity entity) { throw new NoImpl(0xc23cc0); }
    [Rva(0xc26640)] public void _ShowEntity(Entity entity) { throw new NoImpl(0xc26640); }
    [Rva(0xc23d80)] public void _HideTile(Tile tile) { throw new NoImpl(0xc23d80); }
    [Rva(0xc26870)] public void _ShowTile(Tile tile) { throw new NoImpl(0xc26870); }
    [Rva(0xc23160)] public HashSet<GridPosition> _EnsureValidMapGrids(MapLayer mapLayer) { throw new NoImpl(0xc23160); }
    [Rva(0xc27160)] public AutoChessMapAreaManager() { throw new NoImpl(0xc27160); }

    public partial struct AreaOffset {
    } // Empty shell: not translated

    public partial class MapSettings
    {
        public ListDict<MapAreaType, string> areaRect;
        public List<AreaOffset> overrideLevelDataOffset;
        public GridPosition defaultBattleOffset;
        public int mapFlipWidth;

        [Rva(0xc44270)] public MapSettings() { throw new NoImpl(0xc44270); }
    }
}
