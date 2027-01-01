using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class PreviewCursor : BObject, IMovable, ILocatable
{
    public float _height;
    public float _moveSpeed;
    public bool _faceToDirection;
    public int _times;
    public Transform _bodyTransform;
    public float _delayToRecycle;
    public Transform _defaultEffect;
    public System.Action m_onFinishOnce;
    public DirectionCursor m_cursor;
    public int m_remainingTime;
    public bool m_reached;
    public Vector2 m_direction;
    public TrailRenderer[] m_trails;
    public ObjectPtr<Torappu.Battle.Effects.Effect> m_effect;

    public float moveSpeed
    {
        [Rva(0xb7e9d0)] get { return _moveSpeed; }
    }
    public MotionMode pathMotionMode { get; set; }
    public Vector2 footMapPosition
    {
        [Rva(0xaf0e00)] get { return mapPosition; }
    }
    public Vector2 offsetMapPosition
    {
        [Rva(0xaf0e00)] get { return mapPosition; }
    }
    public bool canMove
    {
        [Rva(0x5477a0)] get { return true; }
    }
    public DirectionCursor cursor
    {
        [Rva(0xb7e9c0)] get { return m_cursor; }
    }
    [Rva(0xb7da80)] public void Spawn(Route route, Scheduler.SchedulerSnapshot snapshot, System.Action onFinish, string overrideEffect)
    {
        Init(SideType.NONE, PlayerSide.DEFAULT, route.GetSpawnPosition(), _height); _TryCreateOverrideEffect(overrideEffect);
        m_cursor = new DirectionCursor(route, snapshot, Vector2.zero, this, true, false, !route.CheckContainsOffsetCheckpoint(1e-05f), false);
        m_onFinishOnce = onFinish; m_remainingTime = _times; Born(); _CollectTrails(); _ResetTrails();
    }
    [Rva(0xb7d8f0)] public override void OnTick(FP fixedDeltaTime)
    {
        if (m_reached) return; m_cursor.OnTick(fixedDeltaTime, true);
        if (!m_cursor.CheckReached()) { _UpdateMovement((float)fixedDeltaTime); return; }
        m_reached = true;
        if (--m_remainingTime < 1) { DestroyMe(_delayToRecycle); return; }
        AsyncUtil.InvokeAsyncFixedSeconds(this, _Reborn, _delayToRecycle);
    }
    [Rva(0xb7d860)] public override void OnRecycle() { _OnFinish(); BattleController.instance.UnregisterBObject(this); instanceUid = 0; }
    [Rva(0xb7d880)] public override void OnReset() { m_onFinishOnce = null; m_reached = false; m_direction = Vector2.zero; }
    [Rva(0xb7d820)] public override void OnDisappearChanged(bool newValue) { base.OnDisappearChanged(newValue); _UpdateHeight(); if (!newValue) _ResetTrails(); }
    [Rva(0xb7e400)] public void _TryCreateOverrideEffect(string effect)
    {
        if (string.IsNullOrEmpty(effect)) return; m_effect = BattleController.instance.CreateEffect(effect, _bodyTransform, null, true, 1f);
        if (m_effect.isValid && _defaultEffect != null) GameObjectUtil.SetActiveIfNecessary(_defaultEffect.gameObject, false);
    }
    [Rva(0xb7e2e0)] public void _TryClearOverrideEffect()
    {
        if (!m_effect.isValid) return; m_effect.Lock().FinishMe(true); m_effect = (Torappu.Battle.Effects.Effect)null; if (_defaultEffect != null) GameObjectUtil.SetActiveIfNecessary(_defaultEffect.gameObject, true);
    }
    [Rva(0xb7e140)] public void _Reborn()
    {
        m_reached = false; foreach (var trail in GetComponentsInChildren<TrailRenderer>()) trail.Clear();
        SetPosition(m_cursor.route.GetSpawnPosition()); _UpdateHeight(); m_cursor.Reset();
    }
    [Rva(0xb7deb0)] public void _FaceTo(Vector2 direction) { _bodyTransform.localRotation = Quaternion.Euler(0f, 0f, _Crt.Atan2f(direction.y, direction.x) * 57.29578f - 90f); }
    [Rva(0xb7e680)] public void _UpdateMovement(float deltaTime)
    {
        Vector2 target = m_cursor.GetNextTarget(), offset = target - mapPosition, direction; float step = _moveSpeed;
        if (offset.y * offset.y + offset.x * offset.x <= MathUtil.Square(step * deltaTime)) { direction = (target - mapPosition).normalized; SetPosition(target); }
        else
        {
            direction = m_cursor.GetNextDirection();
            if (!MathUtil.IsZero(direction)) { m_direction = direction.normalized; var here = mapPosition; step = _moveSpeed; SetPosition(new Vector2(step * m_direction.x * deltaTime + here.x, step * m_direction.y * deltaTime + here.y)); }
        }
        _UpdateHeight(); if (_faceToDirection) _FaceTo(direction);
    }
    [Rva(0xb7e550)] public void _UpdateHeight()
    {
        if (m_cursor.route.motionMode == MotionMode.FLY) return; if (Map.instance.TryGetTile(GridPosition.FromVectorPosition(mapPosition), out var tile)) SetHeight(tile.height + _height, false);
    }
    [Rva(0xb7e260)] public void _ResetTrails() { for (int i = 0; i < m_trails.Length; i++) if (m_trails[i] != null) m_trails[i].Clear(); }
    [Rva(0xb7df80)] public void _OnFinish() { if (m_onFinishOnce != null) { m_onFinishOnce(); m_onFinishOnce = null; } _TryClearOverrideEffect(); _ClearTrailRefs(); }
    [Rva(0xb7de60)] public void _CollectTrails() { m_trails = GetComponentsInChildren<TrailRenderer>(); }
    [Rva(0xb7ddc0)] public void _ClearTrailRefs() { for (int i = 0; i < m_trails.Length; i++) m_trails[i] = null; }
    [Rva(0xb7d760)] public void Awake() { if (_bodyTransform == null) _bodyTransform = transform; else m_trails = GetComponentsInChildren<TrailRenderer>(); }
    [Rva(0xb7e9b0)] public PreviewCursor() { _times = 1; }
}
