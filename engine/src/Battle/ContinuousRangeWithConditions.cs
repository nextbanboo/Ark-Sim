using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class ContinuousRangeWithConditions : PhysicsRange
{
    public int _depth;
    public TileSelector.Options _options;
    public ObjectPtr<Character> m_owner;
    public List<ValueTuple<int, int>> m_searchedPosList;
    public Vector2 m_offset;
    public HashSet<GridPosition> m_grids;
    public RangeData m_rangeData;
    public HashSet<GridPosition> m_cachedGridSet;
    public List<Collider2D> m_cachedColliders;
    public Options m_options;

    public Character owner
    {
        [Rva(0xa168f0)] get { if(m_owner.isValid)return m_owner.Lock();var sel=GetComponent<RangeSelector>();if(sel==null||sel.owner==null)return null;var c=sel.owner as Character;if(c==null)return null;m_owner=c;return m_owner.Lock(); }
    }
    public GridPosition root
    {
        [Rva(0xa16af0)] get { var t=owner.rootTile;if(t==null)return new GridPosition(0,0);return GridPosition.FromVectorPosition(t.transform.localPosition); }
    }
    public override bool extendable
    {
        [Rva(0xa16890)] get { return false; }
    }
    [Rva(0xa15570)] public override void OnInit(Options options) { throw new NoImpl(0xa15570); }
    [Rva(0xa15870)] public override void UpdateRangeByOptions(Options options) { throw new NoImpl(0xa15870); }
    [Rva(0xa157a0)] public void UpdateRangeByOptions() { throw new NoImpl(0xa157a0); }
    [Rva(0xa15720)] public override void UpdateExtend(FP extend, bool force) { }
    [Rva(0xa15450)] public void OnDestroy() { throw new NoImpl(0xa15450); }
    [Rva(0xa16120)] public void _SearchAndMark(int i, int j, int depth) { if(depth<0)return;var o=owner;var layer=o==null?(MapLayer)0:o.data.runtimeData.mapLayer;if(!Map.instance.CheckTileValid(i,j,layer))return;if(!_options.Verify(Map.instance.GetTile(i,j))&&(root.row!=i||root.col!=j))return;if(!m_searchedPosList.Contains((i,j)))m_searchedPosList.Add((i,j));m_grids.Add(Map.instance.GetTile(i,j).gridPosition-root);foreach(var d in SharedConsts.FOUR_WAYS)_SearchAndMark((int)(i+d.x),(int)(j+d.y),depth-1); }
    [Rva(0xa15c00)] public void _RebuildBoxCollider() { throw new NoImpl(0xa15c00); }
    [Rva(0xa16560)] public static void _SetBoxCollider(BoxCollider2D boxCollider, Vector2 offset, Vector2 size) { boxCollider.isTrigger=true;boxCollider.size=size;boxCollider.offset=offset; }
    [Rva(0xa16630)] public ContinuousRangeWithConditions() { throw new NoImpl(0xa16630); }
}
