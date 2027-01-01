using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class WangTileSelector : TileSelector
{
    public SubFilterType _subFilterType;
    public string _builtStoneCntBuffKey;
    public string _maxBuiltCntBBKey;
    public WangStoneTriggerManager m_stoneManager;
    public GridPosition m_targetPos;
    public int m_maxStoneBuiltCnt;

    public WangStoneTriggerManager stoneManager
    {
        [Rva(0xab16b0)] get { if(m_stoneManager==null)m_stoneManager=BattleController.instance.GetEnvSystemManager<WangStoneTriggerManager>();return m_stoneManager; }
    }
    [Rva(0xab0860)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_maxStoneBuiltCnt=0;if(blackboard!=null)m_maxStoneBuiltCnt=blackboard.GetIntOrDefault(_maxBuiltCntBBKey,0,true); }
    [Rva(0xab0530)] public override List<Tile> FindTiles(Vector2 pos) { if(m_maxTileNum>m_maxStoneBuiltCnt-owner.GetBuffStackCount(_builtStoneCntBuffKey))return null;if(_subFilterType==SubFilterType.SKILL_3_INSTANT){m_targetPos=GridPosition.FromVectorPosition(pos);return base.FindTiles(pos);}if(ability.blackboard!=null&&ability.blackboard.Count>0&&ability.blackboard.TryGetInt("row",out var r)&&ability.blackboard.TryGetInt("col",out var c)&&Map.instance.TryGetTile(new GridPosition(r,c),out var tile)){m_targetPos=tile.gridPosition;var tiles=m_range.FindTiles(tile.mapPosition,validateTileFunc);OnPostFilter(tiles);return tiles;}return null; }
    [Rva(0xab0f20)] public override void _DoFilter(List<Tile> candidates, FilterType tileFilterType)
    {
        base._DoFilter(candidates, tileFilterType);
        _FilterWangNormal(candidates);
        BattleController.randomImp.Shuffle(candidates);
        if (CollectionExtensions.SafeCount(candidates) > m_maxTileNum)
            candidates.Sort(new Comparison<Tile>(__SortCandidates_b__14_0));
        // 0xab1164 tail-calls Shrink on both paths.
        CollectionExtensions.Shrink(candidates, m_maxTileNum);
    }
    [Rva(0xab11a0)] public void _FilterWangNormal(List<Tile> candidates) { for(int i=(candidates?.Count??0)-1;i>=0;i--){var t=candidates[i];var mask=t.buildableType;var advanced=t.advancedBuildableMask;if(t.GetCharacter()!=null||!_CheckMapTileValid(t)||(int)t.heightType==1&&(((int)mask&2)==0||((int)advanced&1)==0)||!stoneManager.CheckStoneMarkable(t.gridPosition))candidates.RemoveAt(i);} }
    [Rva(0xab0c80)] public bool _CheckMapTileValid(Tile tile) { if(tile==null)return false;var gm=BattleController.instance.gameMode;if(gm==null)return false;var valid=gm.FetchValidMapGrids(tile.mapLayer);return valid==null||valid.Count==0||valid.Contains(tile.gridPosition); }
    [Rva(0xab1450)] public void _SortCandidates(List<Tile> candidates) { throw new NoImpl(0xab1450); }
    [Rva(0xab1380)] public int _GetDirectionPriority(GridPosition pos, GridPosition oriPos) { if(pos.col==oriPos.col)return pos.row-oriPos.row>0?0:2;return pos.col-oriPos.col>0?1:3; }
    [Rva(0xab0ab0)] public bool _CheckContainsEnemies(DoubleBufferedList<ObjectPtr<Enemy>> enemies) { foreach(var e in enemies)if(e.isValid)return true;return false; }
    [Rva(0xab15f0)] public WangTileSelector() { throw new NoImpl(0xab15f0); }
    [Rva(0xab0910)] public int __SortCandidates_b__14_0(Tile a, Tile b) { int k=(!a.isLowland).CompareTo(!b.isLowland);if(k!=0)return k;k=(!_CheckContainsEnemies(a.GetEnemies())).CompareTo(!_CheckContainsEnemies(b.GetEnemies()));if(k!=0)return k;k=(a.buildableType!=0).CompareTo(b.buildableType!=0);if(k!=0||_subFilterType==SubFilterType.SKILL_3_INSTANT)return k;return _GetDirectionPriority(a.gridPosition,m_targetPos).CompareTo(_GetDirectionPriority(b.gridPosition,m_targetPos)); }

    public enum SubFilterType
    {
        TALENT = 0,
        SKILL_3 = 1,
        SKILL_3_INSTANT = 2,
    }
}
