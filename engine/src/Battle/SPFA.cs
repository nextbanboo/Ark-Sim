using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SPFA : IPathFinding
{
    public static Queue<GridPosition> s_openList;
    public Map m_map;
    public Dictionary<PathRequest, Route.Node[,]>[] m_cacheMap;

    public Map map
    {
        [Rva(0x914e80)] get { return m_map; }
    }
    [Rva(0x914ce0)] public SPFA(Map map) { throw new NoImpl(0x914ce0); }
    [Rva(0x913010)] public void GenerateNextMap(PathRequest request, Route.Node[,] nextMap) { var cache=m_cacheMap[(int)request.motionMode];if(!cache.TryGetValue(request,out var saved)){cache.Add(request,nextMap);_GenerateNextMapImpl(request,nextMap);_PostprocessAndMakeNextMapSmoothly(request,nextMap);return;}Array.Copy(saved,nextMap,saved.Length);for(int r=0;r<m_map.height;++r)for(int c=0;c<m_map.width;++c){ref var n=ref nextMap[r,c];n.distToFinal=n.distance;n.nextTurn=Vector2.zero;n.isInOpenList=false;} }
    [Rva(0x912f50)] public void GenerateNextMapWithoutCaching(PathRequest request, Route.Node[,] nextMap) { throw new NoImpl(0x912f50); }
    [Rva(0x913a40)] public void _GenerateNextMapImpl(PathRequest request, Route.Node[,] nextMap) {
        for (int row = 0; row < m_map.height; ++row)
            for (int col = 0; col < m_map.width; ++col)
                nextMap[row, col].Reset(new GridPosition(row, col), m_map[row, col]);
        
        s_openList.Clear();
        var goal = request.targetPos;
        if (m_map[goal].IsPassable(request.motionMode))
        {
            ref var end = ref nextMap[goal.row, goal.col];
            end.distance = 0;
            end.isInOpenList = true;
            s_openList.Enqueue(goal);
        }
        while (s_openList.Count > 0)
        {
            GridPosition pos = s_openList.Dequeue();
            ref var current = ref nextMap[pos.row, pos.col];
            current.isInOpenList = false;
            for (int i = 0; i < 4; ++i)
            {
                var other = pos + GridPosition.GRID_FOUR_WAYS[i];
                if (!m_map.CheckGridValid(other) ||
                    !CheckPassableGoto(m_map[other], request, SharedConsts.REVERSE_FOUR_WAYS[i]))
                    continue;
                int cost = request.motionMode == MotionMode.FLY ? 1 : m_map[other].GetMoveCost(request.costProfile);
                ref var node = ref nextMap[other.row, other.col];
                if (node.isValid && current.distance + cost >= node.distance)
                    continue;
                node.next = pos;
                node.distance = current.distance + cost;
                node.hasNext = true;
                if (!node.isInOpenList)
                {
                    node.isInOpenList = true;
                    s_openList.Enqueue(other);
                }
            }
        }
    }
    [Rva(0x90c0f0)] public virtual bool CheckPassableGoto(Tile tile, PathRequest pathRequest, SharedConsts.Direction direction) { return tile.IsPassableGoTo(pathRequest.motionMode,direction); }
    [Rva(0x913340)] public bool TryCalculatePathFindingDistance(PathRequest request, GridPosition startPos, out int distance) { throw new NoImpl(0x913340); }
    [Rva(0x912b10)] public bool CheckReachable(PathRequest request, GridPosition targetPos, bool avoidObstacleLike) { if (m_map == null)
            return false;
        if (!m_cacheMap[(int)request.motionMode].TryGetValue(request, out var next))
        {
            next = new Route.Node[m_map.height, m_map.width];
            GenerateNextMap(request, next);
        }
        return _CheckCachedMapReachable(next, targetPos, avoidObstacleLike, request.costProfile); }
    [Rva(0x912e90)] public void ClearCache(MotionMode motionMode) { m_cacheMap[(int)motionMode].Clear(); }
    [Rva(0x912d60)] public void ClearAllCaches() { throw new NoImpl(0x912d60); }
    [Rva(0x9136d0)] public bool _CheckCachedMapReachable(Route.Node[,] cachedMap, GridPosition targetPos, bool avoidObstacleLike, PathCostProfile costProfile) { if (!DotNetExtensionMethods.IsIndexValid(cachedMap, targetPos.row, targetPos.col))
            return false;
        var node = cachedMap[targetPos.row, targetPos.col];
        if (node.distance < 0 || node.tile == null)
            return false;
        return !avoidObstacleLike || node.distance - m_map[targetPos].GetMoveCost(costProfile) < 1000; }
    [Rva(0x914080)] public void _LoadedCacheMap(Route.Node[,] cache, Route.Node[,] destination) { throw new NoImpl(0x914080); }
    [Rva(0x914210)] public void _PostprocessAndMakeNextMapSmoothly(PathRequest request, Route.Node[,] nextMap) { for(int r=0;r<m_map.height;++r)for(int c=0;c<m_map.width;++c){ref var node=ref nextMap[r,c];node.distToFinal=node.distance;if(!node.isValid || !node.hasNext)continue;var n=node.next;while(nextMap[n.row,n.col].hasNext){var p=nextMap[n.row,n.col].next;if(!(request.allowDiagonalMove?_RaycastBresenhamLine(node.pos,p,request.motionMode,request.costProfile,nextMap):_RaycastSegmentLine(node.pos,p,request.motionMode,nextMap)))break;n=p;}node.next=n;} }
    [Rva(0x9144e0)] public bool _RaycastBresenhamLine(GridPosition a, GridPosition b, MotionMode motion, PathCostProfile profile, Route.Node[,] nextMap) {
        int x0 = a.col, y0 = a.row, x1 = b.col, y1 = b.row;
        bool steep = Math.Abs(y1 - y0) > Math.Abs(x1 - x0);
        if (steep)
        {
            MathUtil.Swap(ref x0, ref y0);
            MathUtil.Swap(ref x1, ref y1);
        }
        if (x0 > x1)
        {
            MathUtil.Swap(ref x0, ref x1);
            MathUtil.Swap(ref y0, ref y1);
        }
        int dx = x1 - x0;
        int dy = Math.Abs(y1 - y0);
        int step = y0 < y1 ? 1 : -1;
        int error = -dx;
        if (dy < 2)
        {
            for (int r = Math.Min(a.row, b.row); r <= Math.Max(a.row, b.row); ++r)
                for (int c = Math.Min(a.col, b.col); c <= Math.Max(a.col, b.col); ++c)
                    if (nextMap[r, c].CheckObstacleLikeOrInvalid(motion, profile))
                        return false;
        }
        var forward = steep ? SharedConsts.Direction.UP : SharedConsts.Direction.RIGHT;
        var cross = steep ? new GridPosition(0, step) : new GridPosition(step, 0);
        int y = y0;
        for (int x = x0; x <= x1; ++x)
        {
            int row = steep ? x : y;
            int col = steep ? y : x;
            if (nextMap[row, col].CheckObstacleLikeOrInvalid(motion, profile) ||
                !nextMap[row, col].IsPassableGoTo(motion, forward))
                return false;
            error += dy * 2;
            if (x == x1 || error < 0)
                continue;
            int sideRow = row + cross.row, sideCol = col + cross.col;
            int nextRow = steep ? x + 1 : y;
            int nextCol = steep ? y : x + 1;
            if (nextMap[sideRow, sideCol].CheckObstacleLikeOrInvalid(motion, profile) ||
                nextMap[nextRow, nextCol].CheckObstacleLikeOrInvalid(motion, profile) ||
                !nextMap[row, col].IsPassableGoTo(motion, cross) ||
                !nextMap[nextRow, nextCol].IsPassableGoTo(motion, cross) ||
                !nextMap[sideRow, sideCol].IsPassableGoTo(motion, forward))
                return false;
            y += step;
            error -= dx * 2;
        }
        return true;
    }
    [Rva(0x914b80)] public bool _RaycastSegmentLine(GridPosition a, GridPosition b, MotionMode motion, Route.Node[,] nextMap) { throw new NoImpl(0x914b80); }
    [Rva(0x9138c0)] public bool _CheckRectangeAllClear(GridPosition a, GridPosition b, MotionMode motion, PathCostProfile profile, Route.Node[,] nextMap) { throw new NoImpl(0x9138c0); }
    static SPFA() { } // .cctor 0x914c50: static data is imported from original memory
    protected SPFA() { } // Placeholder: for subclasses and for loading snapshots
}
