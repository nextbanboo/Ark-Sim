using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class GroupedMovement : Torappu.Battle.BasicMovement
{
    public List<Torappu.Battle.BasicMovement> _movements;
    public Torappu.Battle.Projectiles.MovementSwitchController _controller;
    public bool m_movementAdjustable;

    [Rva(0xe3db50)] public override void Init(Torappu.Battle.ILocatable start, Torappu.Battle.ILocatable target, Torappu.Battle.Projectile projectile) { { if (_movements == null || _movements.Count <= 0) DLog.LogError("GroupMovement: no movement found in this group-movement!"); if (_controller == null) DLog.LogError("GroupMovement: no movement controller found in this group-movement!"); foreach (var m in _movements) m.Init(start, target, projectile); base.Init(start, target, projectile); _CalcMovementAdjustable(); _controller.Init(start, target, projectile, this); } }
    [Rva(0xe3e070)] public override void OnInit(Torappu.Battle.ILocatable start, Torappu.Battle.ILocatable target) { { } }
    [Rva(0xe3e010)] public override void OnInitPose() { { } }
    [Rva(0xe3daf0)] public override void DealReached() { { } }
    [Rva(0xe3e0f0)] public override void OnProjectileBorn() { { foreach (var m in _movements) m.OnProjectileBorn(); } }
    [Rva(0xe3e330)] public override void OnTick(Torappu.FP deltaTime) { { _controller.OnTick(deltaTime); curMovement.OnTick(deltaTime); } }
    [Rva(0xe3e420)] public override void SwitchTraceTarget(Torappu.Battle.ILocatable newTarget) { { if (curBasicMovement != null) curBasicMovement.SwitchTraceTarget(newTarget); } }
    [Rva(0xe3df60)] public override void OnHitTarget(Torappu.Battle.Entity target) { { curMovement.OnHitTarget(target); } }
    [Rva(0xe3e250)] public override void OnProjectileStop() { { base.OnProjectileStop(); curMovement.OnProjectileStop(); _controller.OnStop(); } }
    [Rva(0xe3e530)] public void _CalcMovementAdjustable() { { m_movementAdjustable = true; for (int i = 0; i < CollectionExtensions.SafeCount(_movements); i++) m_movementAdjustable &= _movements[i].movementAdjustable; } }
    [Rva(0xe3e670)] public GroupedMovement() { throw new NoImpl(0xe3e670); }
    public Torappu.Battle.Projectile.Behaviour curMovement { [Rva(0xe3e820)] get { { return CollectionExtensions.SafeClampGet(_movements, _controller.curMovementIndex, null); } } }
    public Torappu.Battle.BasicMovement curBasicMovement { [Rva(0xe3e730)] get { { return curMovement as BasicMovement; } } }
    public int maxMovementIndex { [Rva(0xe3e900)] get { { return CollectionExtensions.SafeCount(_movements) - 1; } } }
    public override bool movementAdjustable { [Rva(0xe3e980)] get { { return m_movementAdjustable; } } }
}
