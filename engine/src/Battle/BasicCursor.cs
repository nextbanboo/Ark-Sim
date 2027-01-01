using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BasicCursor
{
    public Route m_route;
    public int m_cursor;
    public Vector2 m_cachedDirection;
    public Checkpoint[] m_checkpoints;
    public BObject m_obj;
    public IPathCostProfileProvider m_pathCostProfileProvider;

    public PathCostProfile pathCostProfile
    {
        [Rva(0x8e7800)] get { return m_pathCostProfileProvider == null ? PathCostProfile.None : m_pathCostProfileProvider.pathCostProfile; }
    }
    public bool ignoreAllButMoveCp { get; set; }
    public bool visitEveryTileCenter { get; set; }
    public bool visitEveryNodeCenter { get; set; }
    public MotionMode motionMode
    {
        [Rva(0x8e7790)] get { throw new NoImpl(0x8e7790); }
    }
    public Route route
    {
        [Rva(0x8e79e0)] get { return m_route; }
    }
    public Scheduler.SchedulerSnapshot snapshot { get; set; }
    public IBattleRandom random
    {
        [Rva(0x8e78d0)] get { throw new NoImpl(0x8e78d0); }
    }
    public virtual bool alwaysCheckCurrentPoint
    {
        [Rva(0x8e76d0)] get { return false; }
    }
    public bool visitEveryNodeStably { get; set; }
    [Rva(0x8e71c0)] public BasicCursor(Route route, Scheduler.SchedulerSnapshot snapshot, BObject obj, bool ignoreAllButMoveCp, bool visitEveryTileCenter, bool visitEveryNodeCenter) { m_cachedDirection=Vector2.zero;m_obj=obj;m_pathCostProfileProvider=obj as IPathCostProfileProvider;m_route=route;this.visitEveryTileCenter=visitEveryTileCenter || m_route.m_data.visitEveryTileCenter;this.visitEveryNodeCenter=visitEveryNodeCenter || m_route.m_data.visitEveryNodeCenter;visitEveryNodeStably=(route.m_data.checkpoints?.Length??0)==0;this.snapshot=snapshot;this.ignoreAllButMoveCp=ignoreAllButMoveCp;int n=route.m_data.checkpoints?.Length??0;m_checkpoints=new Checkpoint[n];for(int i=0;i<n;++i)m_checkpoints[i]=_CreateCheckpoint(route.m_data.checkpoints[i],route.GetCheckpointNextMap(i),i);Reset(); }
    [Rva(0x8e6280)] public void OnRouteChanged(Route route) { m_route = route;
        visitEveryTileCenter = m_route.m_data.visitEveryTileCenter || visitEveryTileCenter;
        visitEveryNodeCenter = m_route.m_data.visitEveryNodeCenter || visitEveryNodeCenter;
        var data = route.m_data;
        int n = data.checkpoints?.Length ?? 0;
        visitEveryNodeStably = n == 0;
        m_checkpoints = new Checkpoint[n];
        for (int i = 0; i < n; i++)
            m_checkpoints[i] = _CreateCheckpoint(data.checkpoints[i], route.GetCheckpointNextMap(i), i);
        Reset(); }
    [Rva(0x8e65c0)] public virtual void Reset() { m_cursor = -1; m_cachedDirection = Vector2.zero; _MoveNext(); }
    [Rva(0x8e5f90)] public virtual Vector2 GetLocatorPosition() { throw new NoImpl(0x8e5f90); }
    [Rva(0x8e5ee0)] public virtual Vector2 GetContDirectionAfterEnd() { return m_route.GetContDirectionAfterEnd(); }
    [Rva(0x8e66e0)] public void SkipNextCheckPoint(bool skipWait) { throw new NoImpl(0x8e66e0); }
    [Rva(0x8e6e40)] public void _MoveNext() { if (m_cursor >= m_route.checkpointCnt) return; m_cursor = m_cursor < 0 ? m_cursor + 1 : m_checkpoints[m_cursor].NextCursor(m_cursor); if (ignoreAllButMoveCp) while (m_cursor < m_route.checkpointCnt) { var cp = m_checkpoints[m_cursor]; int t = (int)cp.data.type; if (t == 0 || t == 8 || t == 5 || t == 6 || t == 10) break; m_cursor = cp.NextCursor(m_cursor); } if (m_cursor < m_route.checkpointCnt) m_checkpoints[m_cursor].OnBegin(); }
    [Rva(0x8e70e0)] public int _PeekNextCursor(int cursor, out bool advanced) { int next = m_checkpoints[cursor].NextCursor(cursor); advanced = next != cursor; return next; }
    [Rva(0x8e67b0)] public Checkpoint _CreateCheckpoint(RouteData.CheckpointData data, Route.Node[,] nextMap, int checkpointIndex) {
        return data.type switch
        {
            CheckpointType.MOVE => new MoveCheckpoint(data, nextMap, checkpointIndex, this),
            CheckpointType.WAIT_FOR_SECONDS => new WaitForSecondsCheckpoint(data, this),
            CheckpointType.WAIT_FOR_PLAY_TIME => new WaitForPlayTimeCheckpoint(data, this),
            CheckpointType.WAIT_CURRENT_FRAGMENT_TIME => new WaitCurrentFragmentTimeCheckpoint(data, this),
            CheckpointType.WAIT_CURRENT_WAVE_TIME => new WaitCurrentWaveTimeCheckpoint(data, this),
            CheckpointType.DISAPPEAR => new DisappearCheckpoint(data, this),
            CheckpointType.APPEAR_AT_POS => new AppearAtPosCheckpoint(data, this),
            CheckpointType.ALERT => new AlertCheckpoint(data, this),
            CheckpointType.PATROL_MOVE => new PatrolMoveCheckpoint(data, nextMap, checkpointIndex, this),
            CheckpointType.WAIT_BOSSRUSH_WAVE => new WaitBossrushWaveCheckPoint(data, this),
            CheckpointType.MAP_OFFSET_MOVE => new MapOffsetMoveCheckpoint(data, nextMap, checkpointIndex, this),
            _ => throw new NotImplementedException()
        };
    }
    [Rva(0x8e6080)] public void IgnoreAllButMoveCp(bool value) { throw new NoImpl(0x8e6080); }
    [Rva(0x8e6670)] public void SkipCheckPoint() { throw new NoImpl(0x8e6670); }
    protected BasicCursor() { } // Placeholder: for subclasses and for loading snapshots

    public abstract partial class Checkpoint
    {
        public CheckpointType type
        {
            [Rva(0x8e7ed0)] get { throw new NoImpl(0x8e7ed0); }
        }
        public virtual bool needUpdateLocationAfterReached
        {
            [Rva(0x522190)] get { return default; }
        }
        public RouteData.CheckpointData data { get; set; }
        public BasicCursor cursor { get; set; }
        public BObject obj
        {
            [Rva(0x8e7e40)] get { throw new NoImpl(0x8e7e40); }
        }
        public Route route
        {
            [Rva(0x8e7e60)] get { throw new NoImpl(0x8e7e60); }
        }
        [Rva(0x52eff0)] public Checkpoint(RouteData.CheckpointData data, BasicCursor cursor) { this.data = data; this.cursor = cursor; }
        public abstract Vector2 GetNextDirection(Vector2 pos);
        public abstract GridPosition GetNextGrid(GridPosition grid);
        public abstract bool CheckReached(Vector2 pos);
        public abstract bool CheckReached(GridPosition grid);
        [Rva(0x527f60)] public virtual void OnTick(FP deltaTime) { }
        [Rva(0x527f60)] public virtual void OnBegin() { }
        [Rva(0x527f60)] public virtual void OnEnd() { }
        [Rva(0x8e7e30)] public virtual int NextCursor(int cur_cursor) { return cur_cursor + 1; }
        protected Checkpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public abstract partial class PosRelatedCheckpoint : Checkpoint
    {
        public abstract GridPosition targetGrid { get; }
        public abstract Vector2 targetPos { get; }
        [Rva(0x52eff0)] public PosRelatedCheckpoint(RouteData.CheckpointData data, BasicCursor cursor) : base(data, cursor) { }
        protected PosRelatedCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class MoveCheckpoint : PosRelatedCheckpoint
    {
        public Vector2 m_offset;
        public Route.Node[,] m_nextmap;
        public int m_checkpointIndex;

        public override GridPosition targetGrid
        {
            [Rva(0x8e5e30)] get { return data.position; }
        }
        public override Vector2 targetPos
        {
            [Rva(0x8fd1b0)] get { return data.position.asLocalPosition + m_offset; }
        }
        public Route.Node[,] moveNextMap
        {
            [Rva(0x8fd0f0)] get { var profile = cursor.pathCostProfile; return profile == PathCostProfile.None ? m_nextmap : cursor.m_route.GetCheckpointNextMap(m_checkpointIndex, profile); }
        }
        [Rva(0x8fd070)] public MoveCheckpoint(RouteData.CheckpointData data, Route.Node[,] nextMap, int checkpointIndex, BasicCursor cursor) { this.data = data; this.cursor = cursor; m_nextmap = nextMap; m_checkpointIndex = checkpointIndex; }
        [Rva(0x8fcb10)] public override Vector2 GetNextDirection(Vector2 pos) { var g = GridPosition.FromVectorPosition(pos); var n = moveNextMap[g.row, g.col]; if (!n.isValid) return Vector2.zero; var next = n.GetSafeNextPosition(); if (n.GetSafeNextGrid() == targetGrid) next += m_offset; return (next - pos).normalized; }
        [Rva(0x8fcd50)] public override GridPosition GetNextGrid(GridPosition grid) { return moveNextMap[grid.row,grid.col].GetSafeNextGrid(); }
        [Rva(0x8fcdc0)] public Vector2 GetNextTurn(GridPosition grid) { return moveNextMap[grid.row,grid.col].nextTurn; }
        [Rva(0x8fc6d0)] public override bool CheckReached(Vector2 pos) { var g = GridPosition.FromVectorPosition(pos); if (!cursor.alwaysCheckCurrentPoint && (!cursor.m_route.m_map.CheckGridValid(g) || !m_nextmap[g.row,g.col].isValid)) return true; var target = targetPos; float d = data.reachDistance; float radius = 0.05f <= d ? d : 0.05f; return MathUtil.CheckDistance(pos, target, radius); }
        [Rva(0x8fc550)] public override bool CheckReached(GridPosition grid) { throw new NoImpl(0x8fc550); }
        [Rva(0x8fc8f0)] public float GetEstimatedDistToFinal(Vector2 pos) { var g=GridPosition.FromVectorPosition(pos); if (Map.instance.CheckGridValid(g)) { var node=m_nextmap[g.row,g.col]; if (node.isValid) { var center=g.asLocalPosition; var d=node.GetSafeNextDirection(); return (center.y-pos.y)*d.y + (center.x-pos.x)*d.x + node.distToFinal; } } return (targetPos-pos).magnitude; }
        [Rva(0x8fced0)] public Vector2 WalkAlongPath(Vector2 pos, float predictDist, bool stopBeforeTarget, out float remainingDist, out bool reachedTarget) { throw new NoImpl(0x8fced0); }
        [Rva(0x8fce30)] public override void OnBegin() { m_offset = data.randomizeReachOffset ? cursor.random.RandomVector2(data.reachOffset) : data.reachOffset; }
        protected MoveCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }

    public partial class WaitForSecondsCheckpoint : Checkpoint
    {
        public FP m_time;

        public bool isReached
        {
            [Rva(0x8ff810)] get { return m_time <= FP.Zero; }
        }
        [Rva(0x52eff0)] public WaitForSecondsCheckpoint(RouteData.CheckpointData data, BasicCursor cursor) : base(data, cursor) { }
        [Rva(0x5223b0)] public override Vector2 GetNextDirection(Vector2 pos) { return Vector2.zero; }
        [Rva(0x8e5c00)] public override GridPosition GetNextGrid(GridPosition grid) { throw new NoImpl(0x8e5c00); }
        [Rva(0x8ff810)] public override bool CheckReached(Vector2 pos) { return m_time <= FP.Zero; }
        [Rva(0x8ff810)] public override bool CheckReached(GridPosition grid) { return m_time <= FP.Zero; }
        [Rva(0x8ff870)] public override void OnBegin() { m_time = (FP)data.time; }
        [Rva(0x8ff8e0)] public override void OnTick(FP deltaTime) { m_time = TSMath.Max(FP.Zero, m_time - deltaTime); }
        [Rva(0x8ff990)] public void Skip() { throw new NoImpl(0x8ff990); }
        protected WaitForSecondsCheckpoint() { } // Placeholder: for subclasses and for loading snapshots
    }
}
