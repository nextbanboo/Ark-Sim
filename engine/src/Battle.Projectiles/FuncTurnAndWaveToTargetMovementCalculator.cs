using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class FuncTurnAndWaveToTargetMovementCalculator : Torappu.Battle.Projectiles.AdvancedMovement.MovementCalculator
{
    public float m_waveDistance;
    public float m_waveProgressDistance;
    public float m_waveSign;
    public float m_offsetRatio;
    public float m_distanceAttenuation;
    public Vector3 m_curPos;
    public Vector3 m_direction;
    public Vector3 m_showedDirection;
    public Vector3 m_targetPos;
    public Vector3 m_waveStartPos;
    public Vector3 m_waveDirection;
    public Vector3 m_waveNormal;
    public Torappu.Battle.Projectiles.FuncCurveMovementData m_data;

    [Rva(0xe3c170)] public override void InitInline(Vector3 pos, Vector3 dir) { { m_curPos = pos; m_targetPos = _GetTargetPosWithFixedZ(pos.z); m_direction = m_showedDirection = _GetDirectionWithFixedZ(dir, pos); m_data = ownerMovement.GetComponent<FuncCurveMovementData>(); m_waveSign = BattleController.randomImp.Dice(0.5f) ? 1f : -1f; m_offsetRatio = _CalcOffsetRatio(pos, m_targetPos); m_waveStartPos = pos; m_waveDirection = Vector3.zero; m_waveNormal = Vector3.zero; m_waveDistance = 0f; m_waveProgressDistance = 0f; m_distanceAttenuation = 0f; _RefreshWaveParams(); m_distanceAttenuation = MathUtil.IsZero(m_data.distanceX) ? 1f : Mathf.Clamp01(m_waveDistance / m_data.distanceX); if (!MathUtil.IsZero(m_waveDirection)) m_direction = m_showedDirection = m_waveDirection; } }
    [Rva(0xe3ca70)] public override void OnTickInline(Torappu.FP deltaTime) { { if (m_data == null || MathUtil.IsZero(deltaTime)) return; _UpdateWave(deltaTime.AsFloat()); } }
    [Rva(0xe3d450)] public void _UpdateWave(float deltaTime) { { if (MathUtil.IsZero(m_waveDistance)) { m_curPos = m_targetPos; m_showedDirection = m_waveDirection; return; } float p = Mathf.Clamp01(m_waveProgressDistance / m_waveDistance); m_waveProgressDistance = Mathf.Min(m_waveDistance, m_data.curve.Evaluate(p) * m_data.speed * deltaTime + m_waveProgressDistance); p = Mathf.Clamp01(m_waveProgressDistance / m_waveDistance); var next = Vector3.Lerp(m_waveStartPos, m_targetPos, p); next = MathUtil.GE(p, 1f) ? m_targetPos : next + m_waveNormal * _EvaluateOffset(p); m_showedDirection = next - m_curPos; if (!MathUtil.IsZero(m_showedDirection)) m_direction = m_showedDirection.normalized; m_curPos = next; } }
    [Rva(0xe3d2b0)] public void _RefreshWaveParams() { { m_waveStartPos = m_curPos; m_waveDirection = _GetDirectionToTarget(m_waveStartPos); m_waveDistance = (m_targetPos - m_waveStartPos).magnitude; m_waveProgressDistance = 0f; m_waveNormal = new Vector3(-m_waveDirection.y, m_waveDirection.x, 0f); if (MathUtil.IsZero(m_waveNormal)) m_waveNormal = Vector3.up; } }
    [Rva(0xe3d120)] public Vector3 _GetTargetPosWithFixedZ(float z) { { var p = ownerMovement.GetTraceTargetMapPosition(); return new Vector3(p.x, p.y, z); } }
    [Rva(0xe3cfa0)] public Vector3 _GetDirectionWithFixedZ(Vector3 dir, Vector3 pos) { { var d = new Vector3(dir.x, dir.y, 0f); return MathUtil.IsZero(d) ? _GetDirectionToTarget(pos) : d.normalized; } }
    [Rva(0xe3cd00)] public float _EvaluateOffset(float progress) { { return m_data.offsetCurve.Evaluate(Mathf.Clamp01(progress)) * m_waveSign * m_data.offsetScale * m_offsetRatio * m_distanceAttenuation; } }
    [Rva(0xe3cb90)] public float _CalcOffsetRatio(Vector3 sourcePos, Vector3 targetPos) { { float x = Mathf.Abs(targetPos.x - sourcePos.x), y = Mathf.Abs(targetPos.y - sourcePos.y); if (MathUtil.IsZero(x) || MathUtil.IsZero(y)) return 0f; return Mathf.Clamp01(Mathf.Min(y / x, x / y)); } }
    [Rva(0xe3ce30)] public Vector3 _GetDirectionToTarget(Vector3 pos) { { var d = m_targetPos - pos; return MathUtil.IsZero(d) ? Vector3.zero : d.normalized; } }
    [Rva(0xe3d8e0)] public FuncTurnAndWaveToTargetMovementCalculator() { throw new NoImpl(0xe3d8e0); }
    public override Vector3 direction { [Rva(0xe3da00)] get { { return MathUtil.IsZero(m_showedDirection) ? m_direction : m_showedDirection.normalized; } } }
    public override Vector3 curPos { [Rva(0xe3d980)] get { { return m_curPos; } } }
}
