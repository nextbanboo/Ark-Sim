using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MoveController : MonoBehaviour
{
    public const int OBSTACLE_AVOID_TICK_PERIOD = 3;
    public const float OBSTACLE_AVOID_FORCE_FACTOR = 1f;
    public const float MIN_OBSTACLE_AVOID_INFLUENCE_FACTOR = 0.5f;
    public const int SEPARATION_TICK_PERIOD = 3;
    public const float SEPARATION_FORCE_FACTOR = 3f;
    public const float SEPARATION_RADIUS = 0.25f;
    public const float MIN_SEPARATION_SUM_DELTA = 0.0500000007f;
    public const float TILE_NEAR_THRESHOLD = 0.25f;
    public float _steeringFactor;
    public float _maxSteeringForce;
    public float _halfBodyWidth;
    public float m_steeringFactor;
    public IMovable m_target;
    public Vector2 m_footOffset;
    public Vector2 m_lastVelocity;
    public Vector2 m_lastObstacleAvoidForce;
    public Vector2 m_lastSeparationForce;
    public PeriodicTicker m_obstacleAvoidTicker;
    public PeriodicTicker m_separationTicker;

    public virtual float moveSpeed
    {
        [Rva(0x9594f0)] get { throw new NoImpl(0x9594f0); }
    }
    public Vector2 velocity
    {
        [Rva(0x9596b0)] get { return m_lastVelocity; }
        [Rva(0x959790)] set { m_lastVelocity = value; }
    }
    public float steeringFactor
    {
        [Rva(0x959650)] get { return m_steeringFactor; }
        [Rva(0x959720)] set { m_steeringFactor = value; }
    }
    public Vector2 footOffset
    {
        [Rva(0x959420)] get { return m_footOffset; }
    }
    public float halfBodyWidth
    {
        [Rva(0x959490)] get { return _halfBodyWidth; }
    }
    [Rva(0x9579c0)] public void Reset(IMovable target) { m_target = target; m_steeringFactor = _steeringFactor; m_lastVelocity = Vector2.zero; m_lastObstacleAvoidForce = Vector2.zero; m_lastSeparationForce = Vector2.zero; m_obstacleAvoidTicker.Reset(false); m_separationTicker.m_tickCount = 0; }
    [Rva(0x957800)] public virtual void OnStart() { var foot = m_target.footMapPosition; m_footOffset = foot - m_target.mapPosition; }
    [Rva(0x957180)] public virtual Vector2 CalculateMoveDelta(Vector2 direction, float deltaTime, out bool isHanging) { if (MathUtil.LE(moveSpeed,0f) || !m_target.canMove) { isHanging = true; return Vector2.zero; } var previous = m_lastVelocity; direction.Normalize(); Vector2 force = Vector2.zero; CalculateIsHanging(direction,ref force); isHanging = MathUtil.IsZero(direction) && MathUtil.IsZero(force); force = _CalculateSteeringForce(force,direction); var v = new Vector2(force.x * deltaTime + previous.x, force.y * deltaTime + previous.y); m_lastVelocity = Vector2.ClampMagnitude(v, moveSpeed); return new Vector2(m_lastVelocity.x * deltaTime, m_lastVelocity.y * deltaTime); }
    [Rva(0x957570)] public Vector2 CalculateTotalForce(Vector2 direction, out bool isHanging) { throw new NoImpl(0x957570); }
    [Rva(0x958210)] public virtual Vector2 _CalculateSteeringForce(Vector2 moveForce, Vector2 direction) {
        bool enabled = BattleOptions.STEERING_ENABLED;
        float speed = moveSpeed;
        float limit = enabled ? _maxSteeringForce : 100f;
        float factor = enabled ? m_steeringFactor : 100f;
        Vector2 correction = (direction * speed - m_lastVelocity) * factor;
        return Vector2.ClampMagnitude(correction + moveForce, limit);
    }
    [Rva(0x956ea0)] public virtual void CalculateIsHanging(Vector2 direction, ref Vector2 resultForce) { if (m_obstacleAvoidTicker.Tick()) { var mapPos=m_target.offsetMapPosition; var foot=m_target.mapPosition+m_footOffset; var f=_CalculateObstacleAvoidForce(mapPos,foot,m_target.pathMotionMode); float dot=f.y*direction.y + f.x*direction.x; m_lastObstacleAvoidForce=new Vector2(f.x - dot*direction.x, f.y - dot*direction.y); m_obstacleAvoidTicker.Next(); } float ratio=m_lastVelocity.magnitude/moveSpeed; float factor=0.5f <= ratio ? ratio : 0.5f; resultForce = new Vector2(factor*m_lastObstacleAvoidForce.x + resultForce.x, factor*m_lastObstacleAvoidForce.y + resultForce.y); }
    [Rva(0x957b30)] public Vector2 _CalculateObstacleAvoidForce(Vector2 mapPos, Vector2 footPos, MotionMode motionMode) {
        var map = Map.instance;
        var grid = GridPosition.FromVectorPosition(mapPos);
        var force = Vector2.zero;
        if (!map.CheckGridValid(grid))
            return force;
        var passable = map.GetPassableMap(motionMode);
        Vector2 center = grid.asLocalPosition;
        if (!passable[grid.row, grid.col])
        {
            float best = float.MaxValue;
            for (int i = 0; i < GridPosition.GRID_EIGHT_WAYS.Length; ++i)
            {
                var cell = grid + GridPosition.GRID_EIGHT_WAYS[i];
                if (!map.CheckGridValid(cell) || !passable[cell.row, cell.col])
                    continue;
                Vector2 cellCenter = cell.asLocalPosition;
                float d2 = (mapPos - cellCenter).sqrMagnitude;
                if (d2 < best)
                {
                    force = GridPosition.GRID_EIGHT_WAYS[i].asLocalPosition;
                    best = d2;
                }
            }
            return force;
        }
        for (int i = 0; i < GridPosition.GRID_EIGHT_WAYS.Length; ++i)
        {
            var dir = GridPosition.GRID_EIGHT_WAYS[i];
            var cell = grid + dir;
            float x = dir.col * _halfBodyWidth + footPos.x;
            float y = _halfBodyWidth * 0f + footPos.y;
            if (!map.CheckGridValid(cell) || passable[cell.row, cell.col] && !(motionMode == 0 && map[cell.row, cell.col].isObstacleLike))
                continue;
            x = (x - center.x) * dir.col;
            y = (y - center.y) * dir.row;
            if (x < 0f) x = 0f;
            if (y < 0f) y = 0f;
            x = Math.Abs(dir.col) * (x - 0.25f);
            y = Math.Abs(dir.row) * (y - 0.25f);
            if (x <= 0f || y <= 0f)
            {
                if (dir.manhattan != 1 || (x <= 0f && y <= 0f))
                    continue;
            }
            else
                x = y = (y + x) * 0.5f;
            x = -x * dir.col;
            y = -y * dir.row;
            force.x = x + x + force.x;
            force.y = y + y + force.y;
        }
        return force.normalized;
    }
    [Rva(0x959290)] public Vector2 _GetFootMapPosition() { throw new NoImpl(0x959290); }
    [Rva(0x957720)] public Vector2 GetBodyEdgeOffset(Vector2 direction) { throw new NoImpl(0x957720); }
    [Rva(0x957920)] public void OnTick(FP deltaTime) { _ConveyorMove((float)deltaTime); }
    [Rva(0x958f00)] public void _ConveyorMove(float deltaTime) { if(MathUtil.LE(deltaTime,0f))return;var enemy=m_target as Enemy;if(enemy==null || enemy.isInCombat || enemy.isLevitate || enemy.isUnbalanced || enemy.attributes.GetAbnormalImmune(AbnormalFlag.TELEPORTED))return;var e=m_target as Entity;var root=e!=null?e.rootTile:null;if(root==null || !root.TryGetConveyorVelocityForEntity(e,out var v))return;var delta=_ClampConveyorDelta(v*deltaTime);if(!MathUtil.IsZero(delta))e.SetPosition(delta+e.mapPosition); }
    [Rva(0x9583d0)] public bool _CanApplyConveyorMove() { throw new NoImpl(0x9583d0); }
    [Rva(0x958bf0)] public Vector2 _ClampConveyorDelta(Vector2 delta) { throw new NoImpl(0x958bf0); }
    [Rva(0x9588e0)] public Vector2 _ClampConveyorDeltaSingleStep(Vector2 origin, Vector2 delta) { throw new NoImpl(0x9588e0); }
    [Rva(0x9586e0)] public Vector2 _ClampConveyorDeltaByBodyEdge(Vector2 origin, Vector2 delta) { throw new NoImpl(0x9586e0); }
    [Rva(0x958550)] public bool _CanConveyorEnterGrid(GridPosition gridPos) { throw new NoImpl(0x958550); }
    [Rva(0x959320)] public MoveController() { throw new NoImpl(0x959320); }
}
