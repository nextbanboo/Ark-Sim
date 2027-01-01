using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class Hsgma2SlowDownBehaviour : Projectile.Behaviour
{
    public RotateAroundMovement m_rotateAroundMovement;
    public AuraHitBehaviour m_auraHitBehaviour;
    public bool m_isAlreadySlowDown;
    public float _slowDownRatio;
    public float _MaxRotateAngle;

    [Rva(0xe09fc0)] public override void OnProjectileBorn() { base.OnProjectileBorn();m_rotateAroundMovement=projectile.GetComponent<RotateAroundMovement>();m_auraHitBehaviour=projectile.GetComponent<AuraHitBehaviour>();m_isAlreadySlowDown=false; }
    [Rva(0xe0a300)] public override void OnTick(FP deltaTime) { if(m_rotateAroundMovement!=null && m_rotateAroundMovement.accumulatedDegree>_MaxRotateAngle)Stop();if(m_auraHitBehaviour.validTargets.Count>0 && !m_isAlreadySlowDown){m_rotateAroundMovement.aroundSpeed=(1f-_slowDownRatio)*m_rotateAroundMovement.aroundSpeed;m_isAlreadySlowDown=true;}else if(m_auraHitBehaviour.validTargets.Count==0 && m_isAlreadySlowDown){m_rotateAroundMovement.aroundSpeed/=(1f-_slowDownRatio);m_isAlreadySlowDown=false;} }
    [Rva(0xe0a0a0)] public override void OnProjectileStop() { base.OnProjectileStop();var ch=projectile.source as Character;if(ch==null || !ch.skill || !ch.skill.isAffecting)return;ch.skill.InterruptIfNot();ch.skill.ability.StopAffect();ch.skill.ability.ResetCooldown(false);ch.SwitchOutFromSkillState(); }
    [Rva(0xe0a4a0)] public Hsgma2SlowDownBehaviour() { throw new NoImpl(0xe0a4a0); }
}
