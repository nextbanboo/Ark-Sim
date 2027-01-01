using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class Sbell2AttachListenerToTileAbility : AttachListenerToTileAbility
{
    public TileSelector.Options _tileOptions;
    public const string MAX_CAST_TILE_COUNT_STR = "max_cast_tile_count";
    public List<Tile> m_s1SnowTileList;
    public List<GridPosition> m_s2SnowTileList;
    public Dictionary<Tile, int> m_cachedSnowTileDict;
    public int m_maxExistSnowTileCount;
    public string m_s2TokenId;
    public List<Tile> m_tilesInRange;
    public List<Tile> m_appendTileList;
    public List<S2SnowTileStruct> m_s2CachedSnowTileList;

    public List<Tile> tilesInRange
    {
        [Rva(0xfaf040)] get {
        var character = owner as Character;
        if (m_tilesInRange == null || m_tilesInRange.Count == 0)
        {
            var modeSelector = character.GetCurrentModeSelector();
            if (modeSelector != null) m_tilesInRange.AddRange(modeSelector.FindTiles(character.mapPosition));
        }
        return m_tilesInRange;
    }
    }
    [Rva(0xfac710)] public override void DoSetData(Entity owner, Options options) { base.DoSetData(owner,options);m_maxExistSnowTileCount=blackboard.GetIntOrDefault("max_cast_tile_count",0,true);m_s2TokenId=blackboard.GetStringOrDefault("token_key",string.Empty,true); }
    [Rva(0xfac2a0)] public override bool CastToTarget(Entity target, FinishCallbackDelegate finishCb, bool firstAttack) {
        foreach (var tile in tilesInRange)
            if (_CheckTileFitCoverSnow(tile)) AttachToTile(tile, out _);
        return true;
    }
    [Rva(0xfacb60)] public override void Reset() {
        base.Reset();
        _ClearRelatedData();
    }
    [Rva(0xfaca50)] public override void OnDetached() { base.OnDetached(); _ClearRelatedData(); }
    [Rva(0xfac990)] public void MoveManagedS1TileListSnowForward() {
        m_cachedSnowTileDict.Clear();
        _S1PrepareSnowTileList();
        _S1GetCachedSnowTileList();
        _S1ApplyCachedSnowTileDict();
        m_cachedSnowTileDict.Clear();
    }
    [Rva(0xfac870)] public void ExpandManagedS2TileListSnowOutward() {
        int count = _S2GetRestCountOutsideAttackRange();
        m_s2SnowTileList.Clear();
        m_cachedSnowTileDict.Clear();
        _S2PrepareSnowTileList();
        if (m_s2SnowTileList.Count == 0) return;
        _S2GetCachedSnowTileList(count);
        _S2ApplyCachedSnowTileDict();
        m_cachedSnowTileDict.Clear();
    }
    [Rva(0xfac430)] public void CheckToCreateTokenInEndTile() {
        foreach (var pair in System.Linq.Enumerable.ToList(m_tileCastedStatus))
        {
            var tile = pair.Key;
            if ((tile.TileTypesMask & TileTypesMask.END) != 0 && pair.Value.Equals(m_maxCastedTimes) && tile.GetCharacter() == null)
            {
                RemoveTileListener(tile);
                _S2CreateTokenInEndTile(tile);
            }
        }
    }
    [Rva(0xfac670)] public void ClearS1SnowTileList()
    {
        m_s1SnowTileList.Clear();
    }
    [Rva(0xfacac0)] public void ResetTilesInRangeList()
    {
        m_tilesInRange.Clear();
    }
    [Rva(0xface00)] public void _ClearRelatedData() {
        m_s1SnowTileList.Clear();
        m_s2SnowTileList.Clear();
        m_cachedSnowTileDict.Clear();
        m_tilesInRange.Clear();
        m_appendTileList.Clear();
        m_s2CachedSnowTileList.Clear();
    }
    [Rva(0xfacbd0)] public bool _CheckTileFitCoverSnow(Tile tile) {
        var token = tile.GetCharacter() as Token;
        bool belongs = token != null && token.FetchHost() != null && token.FetchHost().Equals(owner);
        return _tileOptions.Verify(tile) && !belongs;
    }
    [Rva(0xfad950)] public void _S1PrepareSnowTileList() {
        foreach (var tile in tilesInRange)
            if (m_tileCastedStatus.ContainsKey(tile) && !m_s1SnowTileList.Contains(tile))
                m_s1SnowTileList.Add(tile);
    }
    [Rva(0xfad410)] public void _S1GetCachedSnowTileList()
    {
        m_appendTileList.Clear();
        var map = BattleController.instance.map;
        foreach (var current in m_s1SnowTileList)
        {
            var dir = SharedConsts.FOUR_WAYS[(int)owner.direction];
            int row = current.row + (int)dir.y;
            int col = current.col + (int)dir.x;
            if (!map.CheckGridValid(new GridPosition(row, col))) continue;
            var tile = map[row, col];
            if (!_CheckTileFitCoverSnow(tile)) continue;
            if (!m_s1SnowTileList.Contains(tile)) m_appendTileList.Add(tile);
            if (!m_tileCastedStatus.ContainsKey(current)) continue;
            if (!m_cachedSnowTileDict.ContainsKey(tile))
                m_cachedSnowTileDict.Add(tile, m_tileCastedStatus[current]);
            else
                m_cachedSnowTileDict[tile] = MathUtil.Max(m_cachedSnowTileDict[tile], m_tileCastedStatus[current]);
        }
        m_s1SnowTileList.AddRange(m_appendTileList);
        m_appendTileList.Clear();
    }
    [Rva(0xfacf80)] public void _S1ApplyCachedSnowTileDict()
    {
        foreach (var pair in m_cachedSnowTileDict)
        {
            var tile = pair.Key;
            if (m_tileCastedStatus.ContainsKey(tile))
            {
                m_tileCastedStatus[tile] = MathUtil.Max(m_tileCastedStatus[tile], pair.Value);
                continue;
            }
            m_tileCastedStatus.Add(tile, pair.Value);
            foreach (var listener in m_listeners)
            {
                tile.AddListener(listener);
                listener.AddTile(tile);
                listener.OnRefresh(tile);
            }
            DoEmitAudioSignalForSpellOn();
        }
        foreach (var pair in m_cachedSnowTileDict)
        {
            foreach (var listener in m_listeners)
                listener.OnCasted(pair.Key, m_tileCastedStatus[pair.Key]);
            _HoldCastedEffectOnTile(pair.Key);
        }
    }
    [Rva(0xfae9f0)] public int _S2GetRestCountOutsideAttackRange() {
        int count = m_maxExistSnowTileCount;
        foreach (var entry in m_tileCastedStatus)
            if (!tilesInRange.Contains(entry.Key)) count--;
        return count;
    }
    [Rva(0xfaebb0)] public void _S2PrepareSnowTileList() {
        foreach (var entry in m_tileCastedStatus)
            if (entry.Value.Equals(m_maxCastedTimes)) m_s2SnowTileList.Add(entry.Key.gridPosition);
    }
    [Rva(0xfae1a0)] public void _S2GetCachedSnowTileList(int restCount)
    {
        m_s2CachedSnowTileList.Clear();
        var map = BattleController.instance.map;
        foreach (var grid in m_s2SnowTileList)
        {
            foreach (var dir in SharedConsts.FOUR_WAYS)
            {
                int row = grid.row + (int)dir.y;
                int col = grid.col + (int)dir.x;
                if (!map.CheckGridValid(new GridPosition(row, col))) continue;
                var d = new __c__DisplayClass29_0 { nxtTile = map[row, col] };
                if (!_CheckTileFitCoverSnow(d.nxtTile)) continue;
                if (!m_s2CachedSnowTileList.Exists(d.__S2GetCachedSnowTileList_b__1))
                    m_s2CachedSnowTileList.Add(new S2SnowTileStruct(d.nxtTile, owner.gridPosition, 0));
                int index = m_s2CachedSnowTileList.FindIndex(d.__S2GetCachedSnowTileList_b__2);
                var entry = m_s2CachedSnowTileList[index];
                entry.nums++;
                m_s2CachedSnowTileList[index] = entry;
            }
        }
        m_s2CachedSnowTileList.Sort(__c.__9__29_0 ??= new Comparison<S2SnowTileStruct>(__c.__9.__S2GetCachedSnowTileList_b__29_0));
        foreach (var entry in m_s2CachedSnowTileList)
        {
            if (!tilesInRange.Contains(entry.tile) && !m_tileCastedStatus.ContainsKey(entry.tile))
            {
                if (restCount <= 0) continue;
                --restCount;
            }
            m_cachedSnowTileDict.Add(entry.tile, entry.nums);
        }
    }
    [Rva(0xfadb20)] public void _S2ApplyCachedSnowTileDict()
    {
        foreach (var pair in m_cachedSnowTileDict)
        {
            var tile = pair.Key;
            if (m_tileCastedStatus.ContainsKey(tile))
            {
                m_tileCastedStatus[tile] = MathUtil.Min(m_tileCastedStatus[tile] + m_cachedSnowTileDict[tile], m_maxCastedTimes);
                continue;
            }
            m_tileCastedStatus.Add(tile, MathUtil.Min(pair.Value, m_maxCastedTimes));
            foreach (var listener in m_listeners)
            {
                tile.AddListener(listener);
                listener.AddTile(tile);
                listener.OnRefresh(tile);
            }
            DoEmitAudioSignalForSpellOn();
        }
        foreach (var pair in m_cachedSnowTileDict)
        {
            foreach (var listener in m_listeners)
                listener.OnCasted(pair.Key, m_tileCastedStatus[pair.Key]);
            _HoldCastedEffectOnTile(pair.Key);
        }
    }
    [Rva(0xfadff0)] public void _S2CreateTokenInEndTile(Tile tile) { throw new NoImpl(0xfadff0); }
    [Rva(0xfaed90)] public Sbell2AttachListenerToTileAbility() { throw new NoImpl(0xfaed90); }

    public partial struct S2SnowTileStruct
    {
        public Tile tile;
        public int distance;
        public int nums;

        [Rva(0xfac1b0)] public S2SnowTileStruct(Tile inputTile, GridPosition sourcePos, int inputNums) : this() { tile=inputTile;int dy=tile.gridPosition.row-sourcePos.row;int dx=tile.gridPosition.col-sourcePos.col;nums=inputNums;distance=unchecked((dx>0?dx:-dx)+(dy>0?dy:-dy)); }
    }

    public sealed partial class __c__DisplayClass29_0
    {
        public Tile nxtTile;

        [Rva(0x52acc0)] public __c__DisplayClass29_0() { }
        [Rva(0xfb5e60)] public bool __S2GetCachedSnowTileList_b__1(S2SnowTileStruct s) { return s.tile.Equals(nxtTile); }
        [Rva(0xfb5e60)] public bool __S2GetCachedSnowTileList_b__2(S2SnowTileStruct s) { return s.tile.Equals(nxtTile); }
    }

    public sealed partial class __c
    {
        public static __c __9;
        public static Comparison<S2SnowTileStruct> __9__29_0;

        static __c() { } // .cctor 0xfb5ec0: static data is imported from original memory
        [Rva(0x52acc0)] public __c() { }
        [Rva(0xfb5d80)] public int __S2GetCachedSnowTileList_b__29_0(S2SnowTileStruct x, S2SnowTileStruct y) {
        if (x.distance != y.distance) return x.distance.CompareTo(y.distance);
        return x.tile.gridPosition.row == y.tile.gridPosition.row
            ? x.tile.gridPosition.col.CompareTo(y.tile.gridPosition.col)
            : x.tile.gridPosition.row.CompareTo(y.tile.gridPosition.row);
    }
    }
}
