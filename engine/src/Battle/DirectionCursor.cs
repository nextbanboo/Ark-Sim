using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DirectionCursor : BasicCursor
{
    public bool[,] m_visitedMap;
    public Vector2 m_offset;
    public GridPosition m_nextGrid;
    public bool m_alwaysCheckCurrentPoint;

    public virtual float distToExit
    {
        [Rva(0x8ebc20)] get { var pos = GetLocatorPosition(); for (int i = m_cursor; i < m_route.checkpointCnt; ++i) if (m_checkpoints[i] is MoveCheckpoint cp) return cp.GetEstimatedDistToFinal(pos); return m_route.GetEstimatedDistToFinalWithoutCheckpoints(pos); }
    }
    public virtual float distToExitPrecise
    {
        [Rva(0x8eb7f0)] get { throw new NoImpl(0x8eb7f0); }
    }
    public float totalDist { get; set; }
    public int cursorIndex
    {
        [Rva(0x8eb790)] get { return m_cursor; }
    }
    public override bool alwaysCheckCurrentPoint
    {
        [Rva(0x8eb730)] get { return m_alwaysCheckCurrentPoint; }
    }
    [Rva(0x8e9f40)] public bool TryGetCurrentCheckpointType(out CheckpointType cpType) { throw new NoImpl(0x8e9f40); }
    [Rva(0x8e7f60)] public bool CheckObstacleLikeOrInvalid() { throw new NoImpl(0x8e7f60); }
    [Rva(0x8e7ef0)] public void AssignHostRouteProgress(int hostCursorIndex) { m_cursor = hostCursorIndex; }
    [Rva(0x8eb530)] public DirectionCursor(Route route, Scheduler.SchedulerSnapshot snapshot, Vector2 offset, BObject obj, bool ignoreAllButMoveCp, bool visitEveryTileCenter, bool visitEveryNodeCenter, bool alwaysCheckCurrentPoint)
        : base(route, snapshot, obj, ignoreAllButMoveCp, visitEveryTileCenter, visitEveryNodeCenter)
    {
        m_offset = offset;
        var grid = obj.gridPosition;
        m_alwaysCheckCurrentPoint = alwaysCheckCurrentPoint;
        m_nextGrid = grid;
        totalDist = distToExit;
    }
    [Rva(0x8e9b30)] public override void Reset() { base.Reset(); if (!visitEveryTileCenter && !visitEveryNodeCenter) return; m_visitedMap ??= new bool[m_route.m_map.height, m_route.m_map.width]; for (int row = 0; row < m_route.m_map.height; ++row) for (int col = 0; col < m_route.m_map.width; ++col) m_visitedMap[row, col] = false; }
    [Rva(0x8e8160)] public virtual bool CheckReached() { if (m_route.m_data.visitEveryCheckPoint && m_cursor < m_route.checkpointCnt) return false; return m_route.CheckReached(GetLocatorPosition()); }
    [Rva(0x8e9970)] public virtual bool PredictReached(float stepDistance, out Vector2 direction, out Vector2 nextPos) { var cur = GetLocatorPosition(); var dst = _GetNextTarget(); nextPos = dst - m_offset; direction = (dst - cur).normalized; var cur2 = GetLocatorPosition(); float x = dst.x - cur2.x, y = dst.y - cur2.y; return y*y + x*x <= MathUtil.Square(stepDistance); }
    [Rva(0x8e8d30)] public Vector2 GetNextTarget() { return _GetNextTarget() - m_offset; }
    [Rva(0x8eacf0)] public virtual Vector2 _GetNextTarget() { var here = GetLocatorPosition(); var g = GridPosition.FromVectorPosition(here); if (!m_route.m_map.CheckGridValid(g)) return here + Map.instance.GetDirectionToGoBackFromInvalidPos(g); if (visitEveryTileCenter) { if (!m_visitedMap[g.row,g.col]) { if (!MathUtil.CheckDistance(here,g.asLocalPosition,0.05f)) return g.asLocalPosition; m_visitedMap[g.row,g.col] = true; } } else if (visitEveryNodeCenter) { if (g != m_nextGrid) m_nextGrid = _GetNextGrid(g); if (!m_visitedMap[m_nextGrid.row,m_nextGrid.col]) { if (!MathUtil.CheckDistance(here,m_nextGrid.asLocalPosition,0.05f)) return m_nextGrid.asLocalPosition; m_visitedMap[m_nextGrid.row,m_nextGrid.col] = true; m_nextGrid = _GetNextGrid(m_nextGrid); } } else if (visitEveryNodeStably) { if (g != m_nextGrid) m_nextGrid = _GetNextGrid(g); if (Map.instance.CheckPassable(m_route.motionMode, m_nextGrid)) { if (!MathUtil.CheckDistance(here,m_nextGrid.asLocalPosition,0.25f)) return m_nextGrid.asLocalPosition; m_nextGrid = _GetNextGrid(m_nextGrid); } } int i=m_cursor; while (i < m_route.checkpointCnt) { var cp=m_checkpoints[i]; if (cp is MoveCheckpoint move) return move.targetPos; i=cp.NextCursor(i); } return route.m_data.endPosition.asLocalPosition; }
    [Rva(0x8e8b70)] public GridPosition GetNextPosRelatedCheckPointGridPosition() { throw new NoImpl(0x8e8b70); }
    [Rva(0x8e8390)] public virtual Vector2 GetNextDirection() { var pos=GetLocatorPosition();var grid=GridPosition.FromVectorPosition(pos);if(!m_route.m_map.CheckGridValid(grid))return Map.instance.GetDirectionToGoBackFromInvalidPos(grid);if(visitEveryTileCenter){if(!m_visitedMap[grid.row,grid.col]){if(!MathUtil.CheckDistance(pos,grid.asLocalPosition,0.05f))return (grid.asLocalPosition-pos).normalized;m_visitedMap[grid.row,grid.col]=true;}}else if(visitEveryNodeCenter){if(grid!=m_nextGrid)m_nextGrid=_GetNextGrid(grid);if(!m_visitedMap[m_nextGrid.row,m_nextGrid.col]){if(!MathUtil.CheckDistance(pos,m_nextGrid.asLocalPosition,0.05f))return (m_nextGrid.asLocalPosition-pos).normalized;m_visitedMap[m_nextGrid.row,m_nextGrid.col]=true;m_nextGrid=_GetNextGrid(m_nextGrid);}}else if(visitEveryNodeStably){if(grid!=m_nextGrid)m_nextGrid=_GetNextGrid(grid);if(Map.instance.CheckPassable(m_route.motionMode,m_nextGrid)){if(!MathUtil.CheckDistance(pos,m_nextGrid.asLocalPosition,0.25f))return (m_nextGrid.asLocalPosition-pos).normalized;m_nextGrid=_GetNextGrid(m_nextGrid);}}while(m_cursor<m_route.checkpointCnt){var cp=m_checkpoints[m_cursor];var direction=cp.GetNextDirection(pos);if(!cp.CheckReached(pos))return direction;if(cp.needUpdateLocationAfterReached)pos=GetLocatorPosition();_MoveNext();}var n=m_route.GetTargetNextMap(pathCostProfile)[grid.row,grid.col];return n.isValid?(n.GetSafeNextPosition()-pos).normalized:Vector2.zero; }
    [Rva(0x8e8dd0)] public Vector2 GetNextTurn(Vector2 moveDir) { var here = GetLocatorPosition(); var g = GridPosition.FromVectorPosition(here); if (!m_route.m_map.CheckGridValid(g)) return Vector2.zero; for (int i=m_cursor; i < m_route.checkpointCnt;) { if (m_checkpoints[i] is MoveCheckpoint cp && cp.targetGrid != g) { var d = cp.GetNextDirection(here); return MapUtil.SimilarDirection(d,moveDir) ? cp.GetNextTurn(g) : d; } i = _PeekNextCursor(i,out bool advanced); if (!advanced) break; } var n=m_route.GetTargetNextMap(pathCostProfile)[g.row,g.col]; if (MapUtil.SimilarDirection(n.GetSafeNextDirection(),moveDir)) return n.nextTurn; return n.GetSafeNextDirection(); }
    [Rva(0x8e9610)] public Vector2 PredictFuturePosition(float predictDist, bool updateCursor, bool skipDisappearCheckpoint) { throw new NoImpl(0x8e9610); }
    [Rva(0x8e9350)] public Vector2 PredictFuturePositionAlongPath(float predictDist, out int predictedCursorIndex) { throw new NoImpl(0x8e9350); }
    [Rva(0x8eb360)] public bool _ShouldStopBeforeCheckpointTarget(int curCursor) { throw new NoImpl(0x8eb360); }
    [Rva(0x8ea2d0)] public bool TryGetDistanceToNextCheckpoint(out float distance) { throw new NoImpl(0x8ea2d0); }
    [Rva(0x8e9d80)] public bool TryGetCheckpointTargetPos(int cursorOffset, out GridPosition targetGrid) { throw new NoImpl(0x8e9d80); }
    [Rva(0x8ea4d0)] public bool TryGetNextAppearCheckpoint(out int nextMoveCp, out Vector2 mapPos) { throw new NoImpl(0x8ea4d0); }
    [Rva(0x8ea020)] public bool TryGetDistanceToMapPosInCheckpointsAhead(GridPosition gridPos, out float distance) { throw new NoImpl(0x8ea020); }
    [Rva(0x8ea8f0)] public bool _CheckNextCpShouldNotSkip(int cur_cursor) { throw new NoImpl(0x8ea8f0); }
    [Rva(0x8e91f0)] public void OnTick(FP deltaTime, bool checkReached) { if (m_cursor >= m_route.checkpointCnt) return; var checkpoint = m_checkpoints[m_cursor]; checkpoint.OnTick(deltaTime); if (checkReached && checkpoint.CheckReached(GetLocatorPosition())) _MoveNext(); }
    [Rva(0x8e8240)] public CheckpointType GetCurCheckpointType() { throw new NoImpl(0x8e8240); }
    [Rva(0x8ea650)] public bool TrySkipIfCurrentCheckpointIsWaitForSeconds(bool _useSkipInsteadOfSetToZero) { throw new NoImpl(0x8ea650); }
    [Rva(0x8eaab0)] public GridPosition _GetNextGrid(GridPosition gridPos) { int i = m_cursor; while (i < m_route.checkpointCnt) { var cp = m_checkpoints[i]; if (cp is MoveCheckpoint move) return move.GetNextGrid(gridPos); i = cp.NextCursor(i); } return m_route.GetTargetNextMap(pathCostProfile)[gridPos.row,gridPos.col].GetSafeNextGrid(); }
    [Rva(0x8e8300)] public override Vector2 GetLocatorPosition() { return m_obj.mapPosition + m_offset; }
    [Rva(0x8e8af0)] public GridPosition GetNextGrid(GridPosition gridPos) { throw new NoImpl(0x8e8af0); }
    protected DirectionCursor() { } // Placeholder: for subclasses and for loading snapshots
}
