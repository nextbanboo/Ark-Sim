using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class Route
{
    public static GridPosition[] s_sharedSingleNode;
    public Map m_map;
    public RouteData m_data;
    public IPathFinding m_pathFinder;
    public Node[,] m_targetNextMap;
    public Node[][,] m_checkpointsNextMap;
    public Dictionary<PathCostProfile, ProfiledNextMaps> m_profiledNextMaps;

    public Map map
    {
        [Rva(0x52e660)] get { return m_map; }
    }
    public MotionMode motionMode
    {
        [Rva(0x912620)] get { return m_data.motionMode; }
    }
    public int checkpointCnt
    {
        [Rva(0x912600)] get { return m_checkpointsNextMap.Length; }
    }
    public RouteData data
    {
        [Rva(0x523c50)] get { return m_data; }
    }
    [Rva(0x912460)] public Route(RouteData data, Map map, IPathFinding pathFinder) { m_data=data;m_map=map;m_pathFinder=pathFinder;m_targetNextMap=_CreateNextMap();int n=data.checkpoints?.Length??0;m_checkpointsNextMap=new Node[n][,];for(int i=0;i<n;++i){var t=(int)data.checkpoints[i].type;if(t==0 || t==8 || t==10)m_checkpointsNextMap[i]=_CreateNextMap();} }
    [Rva(0x910cf0)] public void ReconstructRoute(RouteData data) { m_data = data;
        m_profiledNextMaps = null;
        m_targetNextMap = _CreateNextMap();
        m_checkpointsNextMap = new Node[data.checkpoints?.Length ?? 0][,];
        for (int i = 0; i < m_checkpointsNextMap.Length; i++)
            if ((int)data.checkpoints[i].type is 0 or 8 or 10)
                m_checkpointsNextMap[i] = _CreateNextMap();
        ReconstructNextMap(); }
    [Rva(0x910280)] public float GetDistToFinal() { var pos=m_data.startPosition;if(!Map.instance.CheckGridValid(pos))return -1f;var m=m_checkpointsNextMap.Length==0?m_targetNextMap:m_checkpointsNextMap[0];return m[pos.row,pos.col].distToFinal; }
    [Rva(0x9101a0)] public float GetDistToFinal(GridPosition position) { throw new NoImpl(0x9101a0); }
    [Rva(0x910580)] public int GetIndexInMap(bool useExtraRoute) { throw new NoImpl(0x910580); }
    [Rva(0x910510)] public bool GetIndexInMap(out int routeIndex) { throw new NoImpl(0x910510); }
    [Rva(0x910b80)] public void ReconstructNextMap() { _ReconstructNextMapInto(m_targetNextMap,m_checkpointsNextMap,PathCostProfile.None);if(m_profiledNextMaps!=null)foreach(var p in m_profiledNextMaps)_ReconstructNextMapInto(p.Value.targetNextMap,p.Value.checkpointsNextMap,p.Key); }
    [Rva(0x912120)] public void _ReconstructNextMapInto(Node[,] targetNextMap, Node[][,] checkpointsNextMap, PathCostProfile costProfile) { _GenerateNextMap(m_data.endPosition,targetNextMap,costProfile);_GenerateNextTurn(m_data.endPosition,targetNextMap,null);RouteData.CheckpointData warp=null;for(int i=checkpointsNextMap.Length-1;i>=0;--i){var map=checkpointsNextMap[i];var cp=m_data.checkpoints[i];if(map==null){if((int)cp.type==6)warp=cp;continue;}_GenerateNextMap(cp.position,map,costProfile);_GenerateNextTurn(m_data.checkpoints[i].position,map,warp==null?targetNextMap:null);var pos=(warp??m_data.checkpoints[i]).position;int tail=targetNextMap==null?0:targetNextMap[pos.row,pos.col].distToFinal;for(int r=0;r<m_map.height;++r)for(int c=0;c<m_map.width;++c)if(map[r,c].isValid)map[r,c].distToFinal=map[r,c].distance+tail;targetNextMap=map;warp=null;} }
    [Rva(0x910370)] public float GetEstimatedDistToFinalWithoutCheckpoints(Vector2 pos) { return _GetEstimatedDistToFinalWithoutCheckpoints(pos,out _,out _,out _); }
    [Rva(0x9105c0)] public Vector2 GetPredictFuturePositionWithoutCheckpoints(Vector2 pos, float predictDist) { throw new NoImpl(0x9105c0); }
    [Rva(0x910e80)] public Vector2 WalkAlongPath(PathTarget target, Vector2 pos, float predictDist, bool stopBeforeTarget, out float remainingDist, out bool reachedTarget) { throw new NoImpl(0x910e80); }
    [Rva(0x9103c0)] public Vector2 GetFuturePositionAlongPathWithoutCheckpoints(Vector2 pos, float predictDist) { throw new NoImpl(0x9103c0); }
    [Rva(0x910af0)] public Vector2 GetSpawnPosition() { return new Vector2(m_data.startPosition.col, m_data.startPosition.row); }
    [Rva(0x910970)] public Vector2 GetSpawnOffset() { Vector2 delta = m_map.random.RandomVector2(m_data.spawnRandomRange); return delta + m_data.spawnOffset; }
    [Rva(0x90ffc0)] public Vector2 GetContDirectionAfterEnd() { var p = m_data.endPosition; if (p.col < 1) return Vector2.left; if (m_map.width <= p.col+1) return Vector2.right; if (p.row < 1) return Vector2.down; return p.row+1 < m_map.height ? Vector2.zero : Vector2.up; }
    [Rva(0x90fcb0)] public bool CheckReached(Vector2 pos) { if (GridPosition.FromVectorPosition(pos) != m_data.endPosition) return false; var end = m_data.endPosition.asLocalPosition; float y = end.y - pos.y, x = end.x - pos.x; return y*y + x*x <= 0.05f * 0.05f; }
    [Rva(0x90fe20)] public bool CheckReached(Vector2 pos, float dist) { throw new NoImpl(0x90fe20); }
    [Rva(0x90fdb0)] public bool CheckReached(GridPosition gridPos) { throw new NoImpl(0x90fdb0); }
    [Rva(0x90f870)] public bool CheckReachable(bool avoidObstacleLike, bool ignoreStartTile) { var p=m_data.startPosition;for(int i=0;i<m_data.checkpoints.Length;++i){var c=m_data.checkpoints[i];if((int)c.type==6)p=c.position;}var n=m_targetNextMap[p.row,p.col];int cost=n.distance;if(ignoreStartTile)cost-=m_map.GetTile(p).moveCost;return n.distance>=0 && n.tile!=null && (!avoidObstacleLike || cost<1000); }
    [Rva(0x90fa90)] public bool CheckReachable(Vector2 pos) { throw new NoImpl(0x90fa90); }
    [Rva(0x90fbd0)] public bool CheckReachable(GridPosition gridPos) { return m_map.CheckGridValid(gridPos) && m_targetNextMap[gridPos.row,gridPos.col].distance>=0 && m_targetNextMap[gridPos.row,gridPos.col].tile!=null; }
    [Rva(0x90f560)] public void AddMapOffsetMoveCkReachOffset(Vector2 offset) { throw new NoImpl(0x90f560); }
    [Rva(0x90f7e0)] public bool CheckContainsOffsetCheckpoint(float tolerance) { if (m_data.checkpoints != null) foreach (var p in m_data.checkpoints) { if (tolerance < MathF.Abs(p.reachOffset.x) || tolerance < MathF.Abs(p.reachOffset.y)) return true; } return false; }
    [Rva(0x90ff30)] public Node[,] GetCheckpointNextMap(int index) { return m_checkpointsNextMap[index]; }
    [Rva(0x90ff60)] public Node[,] GetCheckpointNextMap(int index, PathCostProfile profile) { return (profile==PathCostProfile.None?m_checkpointsNextMap:_GetOrCreateProfiledNextMaps(profile).checkpointsNextMap)[index]; }
    [Rva(0x5222c0)] public Node[,] GetTargetNextMap() { return m_targetNextMap; }
    [Rva(0x910b50)] public Node[,] GetTargetNextMap(PathCostProfile profile) { return profile == 0 ? m_targetNextMap : _GetOrCreateProfiledNextMaps(profile).targetNextMap; }
    [Rva(0x911ed0)] public ProfiledNextMaps _GetOrCreateProfiledNextMaps(PathCostProfile profile) { if(m_profiledNextMaps==null)m_profiledNextMaps=new Dictionary<PathCostProfile,ProfiledNextMaps>();if(m_profiledNextMaps.TryGetValue(profile,out var maps))return maps;maps=new ProfiledNextMaps{targetNextMap=_CreateNextMap(),checkpointsNextMap=new Node[m_checkpointsNextMap.Length][,]};for(int i=0;i<m_checkpointsNextMap.Length;i++)if(m_checkpointsNextMap[i]!=null)maps.checkpointsNextMap[i]=_CreateNextMap();m_profiledNextMaps.Add(profile,maps);_ReconstructNextMapInto(maps.targetNextMap,maps.checkpointsNextMap,profile);return maps; }
    [Rva(0x9114b0)] public Node[,] _CreateNextMap() { return new Node[m_map.height,m_map.width]; }
    [Rva(0x911530)] public void _GenerateNextMap(GridPosition target, Node[,] nextMap, PathCostProfile costProfile) { m_pathFinder.GenerateNextMap(new PathRequest{targetPos=target,motionMode=m_data.motionMode,allowDiagonalMove=m_data.allowDiagonalMove,costProfile=costProfile},nextMap); }
    [Rva(0x9113b0)] public void _ComplementFinalDistance(Node[,] currentNextMap, Node[,] nextNextMap, GridPosition targetPosInNext) { throw new NoImpl(0x9113b0); }
    [Rva(0x9116d0)] public void _GenerateNextTurn(GridPosition currentTarget, Node[,] currentNextMap, Node[,] nextNextMap)
    {
        for (int r = 0; r < m_map.height; r++)
            for (int c = 0; c < m_map.width; c++)
                currentNextMap[r, c].isInOpenList = false;
        bool hasNext = nextNextMap != null;
        Node nextTarget = hasNext ? nextNextMap[currentTarget.row, currentTarget.col] : default;
        currentNextMap[currentTarget.row, currentTarget.col].isInOpenList = true;
        currentNextMap[currentTarget.row, currentTarget.col].nextTurn = hasNext ? nextTarget.nextTurn : Vector2.zero;
        for (int r = 0; r < m_map.height; r++)
            for (int c = 0; c < m_map.width; c++)
                _GetNextTurn(currentNextMap, new GridPosition(r, c), hasNext, in nextTarget);
    }
    [Rva(0x911ba0)] public Vector2 _GetNextTurn(Node[,] currentNextMap, GridPosition nodePos, bool hasTargetInNext, in Node targetNodeInNext)
    {
        ref Node node = ref currentNextMap[nodePos.row, nodePos.col];
        if (node.isInOpenList) return node.nextTurn;
        node.isInOpenList = true;
        if (!node.hasNext)
        {
            node.nextTurn = Vector2.zero;
        }
        else if (hasTargetInNext && node.next == targetNodeInNext.pos)
        {
            var target = targetNodeInNext;
            Vector2 nextDirection = target.GetSafeNextDirection();
            Vector2 direction = node.GetSafeNextDirection();
            float dy = nextDirection.y - direction.y;
            float dx = nextDirection.x - direction.x;
            node.nextTurn = 9.9999994e-11f <= dy * dy + dx * dx ? nextDirection : targetNodeInNext.nextTurn;
        }
        else
        {
            GridPosition nextPos = node.next;
            Vector2 nextDirection = currentNextMap[nextPos.row, nextPos.col].GetSafeNextDirection();
            Vector2 direction = node.GetSafeNextDirection();
            float dy = nextDirection.y - direction.y;
            float dx = nextDirection.x - direction.x;
            if (9.9999994e-11f <= dy * dy + dx * dx)
                node.nextTurn = currentNextMap[nextPos.row, nextPos.col].GetSafeNextDirection();
            else
                node.nextTurn = _GetNextTurn(currentNextMap, nextPos, hasTargetInNext, in targetNodeInNext);
        }
        return node.nextTurn;
    }
    [Rva(0x911940)] public float _GetEstimatedDistToFinalWithoutCheckpoints(Vector2 pos, out GridPosition gridPos, out Node curNode, out bool curNodeFound)
    {
        curNode = default;
        curNodeFound = false;
        gridPos = GridPosition.FromVectorPosition(pos);
        if (m_map.CheckGridValid(gridPos))
        {
            curNode = m_targetNextMap[gridPos.row, gridPos.col];
            curNodeFound = true;
            if (curNode.distance >= 0 && curNode.tile != null)
            {
                int d = curNode.distToFinal;
                var center = gridPos.asLocalPosition;
                var direction = curNode.GetSafeNextDirection();
                return (center.y - pos.y) * direction.y + (center.x - pos.x) * direction.x + (float)d;
            }
        }
        return (m_data.endPosition.asLocalPosition - pos).magnitude;
    }
    static Route() { } // .cctor 0x9123f0: static data is imported from original memory
    protected Route() { } // Placeholder: for subclasses and for loading snapshots

    public partial struct Node
    {
        public GridPosition pos;
        public Tile tile;
        public Vector2 nextTurn;
        public GridPosition next;
        public bool hasNext;
        public int distance;
        public int distToFinal;
        public bool isInOpenList;

        public bool isValid
        {
            [Rva(0x90e670)] get { return distance >= 0 && tile != null; }
        }
        [Rva(0x90e620)] public void Reset(GridPosition pos, Tile tile) { this.pos=pos;this.tile=tile;next=pos;hasNext=false;distance=-1;distToFinal=-1;isInOpenList=false; }
        [Rva(0x90e3e0)] public Vector2 GetSafeNextPosition() { return (distance >= 0 && tile != null && hasNext ? next : pos).asLocalPosition; }
        [Rva(0x90e360)] public GridPosition GetSafeNextGrid() { return distance >= 0 && tile != null && hasNext ? next : pos; }
        [Rva(0x90e230)] public Vector2 GetSafeNextDirection() { if (distance >= 0 && tile != null && hasNext) return (next.asLocalPosition - pos.asLocalPosition).normalized; return Vector2.zero; }
        [Rva(0x90e4b0)] public bool IsPassableGoTo(MotionMode mode, GridPosition direction) { return tile!=null && tile.IsPassableGoTo(mode,MapUtil.GetFourWayDirection(direction)); }
        [Rva(0x90e580)] public bool IsPassableGoTo(MotionMode mode, SharedConsts.Direction direction) { return tile!=null && tile.IsPassableGoTo(mode,direction); }
        [Rva(0x90e160)] public bool CheckObstacleLikeOrInvalid(MotionMode mode) { throw new NoImpl(0x90e160); }
        [Rva(0x90dff0)] public bool CheckObstacleLikeOrInvalid(MotionMode mode, PathCostProfile profile) { if(distance<0 || tile==null)return true;if(mode!=MotionMode.WALK)return false;return profile!=0 ? tile.GetMoveCost(profile)>999 : tile.isObstacleLike; }
    }

    public partial class ProfiledNextMaps
    {
        public Node[,] targetNextMap;
        public Node[][,] checkpointsNextMap;

        [Rva(0x52acc0)] public ProfiledNextMaps() { }
    }

    public partial struct PathTarget
    {
        public Node[,] nextMap;
        public GridPosition grid;
        public Vector2 pos;

        [Rva(0x90e850)] public PathTarget(Node[,] nextMap, GridPosition grid, Vector2 pos) : this() { throw new NoImpl(0x90e850); }
    }
}
