using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class ScaleableHitBehaviour : Torappu.Battle.Projectiles.HitBehaviour
{
    public bool _applyExtraAtkScale;
    public float _atkScale;
    public string _atkScaleKey;
    public bool _updateAppendAtkScaleEachHit;
    public string _checkValidViaBBKey;
    public bool _applyAtkScaleTraceTgt;
    public string _atkScaleKeyTraceTgt;
    public bool _applyAtkScaleExcludeTraceTgt;
    public string _atkScaleKeyExcludeTraceTgt;
    public bool _applyAtkScaleCheckTargetNum;
    public Torappu.CompareType _compareTargetNumType;
    public string _atkScaleKeyCheckTargetNum;
    public float m_extraAtkScale;
    public float m_atkScaleToTraceTgt;
    public float m_atkScaleExcludeTraceTgt;
    public float m_atkScaleCheckTargetNum;
    public bool m_isValid;
    public int m_checkTargetNum;

    [Rva(0xe1c910)] public override void Init(Torappu.Battle.ILocatable start, Torappu.Battle.ILocatable target, Torappu.Battle.Projectile projectile) { { base.Init(start, target, projectile); m_extraAtkScale = _atkScale; m_isValid = true; var bb = projectile.blackboard; if (bb == null) return; m_extraAtkScale = bb.GetFloatOrDefault(_atkScaleKey, _atkScale, false); if (_applyAtkScaleTraceTgt && !string.IsNullOrEmpty(_atkScaleKeyTraceTgt)) m_atkScaleToTraceTgt = bb.GetFloatOrDefault(_atkScaleKeyTraceTgt, 1f, false); if (_applyAtkScaleExcludeTraceTgt && !string.IsNullOrEmpty(_atkScaleKeyExcludeTraceTgt)) m_atkScaleExcludeTraceTgt = bb.GetFloatOrDefault(_atkScaleKeyExcludeTraceTgt, 1f, false); if (!string.IsNullOrEmpty(_checkValidViaBBKey)) m_isValid = !MathUtil.IsZero(bb.GetFpOrDefault(_checkValidViaBBKey, (FP)0, true)); if (_applyAtkScaleCheckTargetNum) { m_checkTargetNum = bb.GetIntOrDefault("cnt", 0, false); m_atkScaleCheckTargetNum = bb.GetFloatOrDefault(_atkScaleKeyCheckTargetNum, 1f, false); } } }
    [Rva(0xe1c860)] public override void DealHitTarget(Torappu.Battle.Entity target, bool force) { { if (!m_isValid) return; OnBeforeHitTarget(target); base.DealHitTarget(target, force); } }
    [Rva(0xe1cc00)] public void OnBeforeHitTarget(Torappu.Battle.Entity target) { { FP s = (FP)1f; if (_applyAtkScaleTraceTgt && target == (traceTarget as UnityEngine.Object)) s = BattleUtil.MergeScale(s, (FP)m_atkScaleToTraceTgt); if (_applyAtkScaleExcludeTraceTgt && target != (traceTarget as UnityEngine.Object)) s = BattleUtil.MergeScale(s, (FP)m_atkScaleExcludeTraceTgt); if (_applyExtraAtkScale) { if (_updateAppendAtkScaleEachHit && projectile.blackboard != null) m_extraAtkScale = projectile.blackboard.GetFloatOrDefault(_atkScaleKey, _atkScale, false); s = BattleUtil.MergeScale(s, (FP)m_extraAtkScale); } if (_applyAtkScaleCheckTargetNum && MathUtil.CompareFP((FP)currentFoundTargetNum, (FP)m_checkTargetNum, _compareTargetNumType)) s = BattleUtil.MergeScale(s, (FP)m_atkScaleCheckTargetNum); projectile.ApplyAtkScaleToDamageNode(s, false, false, false); } }
    [Rva(0xe1cf70)] public ScaleableHitBehaviour() { throw new NoImpl(0xe1cf70); }
    public bool applyAtkScaleTraceTgt { [Rva(0xe1d1b0)] get { { return _applyAtkScaleTraceTgt; } } }
    public bool applyAtkScaleExcludeTraceTgt { [Rva(0xe1d150)] get { { return _applyAtkScaleExcludeTraceTgt; } } }
    public bool applyAtkScaleCheckTargetNum { [Rva(0xe1d0f0)] get { { return _applyAtkScaleCheckTargetNum; } } }
}
