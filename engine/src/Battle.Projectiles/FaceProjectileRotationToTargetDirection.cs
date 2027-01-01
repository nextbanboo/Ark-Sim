using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class FaceProjectileRotationToTargetDirection : Projectile.Behaviour
{
    public BasicMovement m_movement;
    public Vector2 m_direction;

    // The collider hangs under the projectile, so turning changes what gets hit. This is not visual
    [Rva(0xe04b30)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start,target,projectile);m_movement=projectile.GetComponent<BasicMovement>();if(target is MountPoint mount&&mount.entity!=null){var v=SharedConsts.FOUR_WAYS[(int)mount.entity.direction];m_direction=new Vector2(v.x,v.y);return;}var d=m_movement.direction;m_direction=new Vector2(d.x,d.y); }
    [Rva(0xe04d80)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);MapUtil.FaceTo2d(projectile.transform,m_direction);MapUtil.FaceTo2d(projectile.bodyTransform,m_direction); }
    [Rva(0xe04eb0)] public FaceProjectileRotationToTargetDirection() { }
}
