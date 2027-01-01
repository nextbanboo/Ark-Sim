using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class ProjectileProbElimateBehaviour : ProjectileAuraAbility.ProjectileAuraBehaviour, IEffectSource
{
    public bool _eliminateOnEnter;
    public string _effectOnEliminatePos;
    public string _audioSignalWhenEliminate;
    public FP m_prob;

    [Rva(0x109f4d0)] public override void SetData(Blackboard blackboard) { base.SetData(blackboard);m_prob=(FP)blackboard.GetFloatOrDefault("prob",1f,true); }
    [Rva(0x109f220)] public override void OnProjectileEnter(Projectile projectile) { base.OnProjectileEnter(projectile);if(_eliminateOnEnter&&projectile.eliminatable&&BattleController.randomImp.Dice(m_prob))_DoElimateProjectile(projectile); }
    [Rva(0x109f310)] public override void OnProjectileExit(Projectile projectile) { base.OnProjectileExit(projectile);if(!_eliminateOnEnter&&projectile.eliminatable&&BattleController.randomImp.Dice(m_prob))_DoElimateProjectile(projectile); }
    [Rva(0x109f5c0)] public void _DoElimateProjectile(Projectile projectile) { var pos=projectile.transform.position;if(!projectile.TryEliminate())return;if(!string.IsNullOrEmpty(_audioSignalWhenEliminate))BattleController.PlayAudioAtPos("ON_CUSTOM_TRIGGER",_audioSignalWhenEliminate,pos,owner);if(!string.IsNullOrEmpty(_effectOnEliminatePos))BattleController.instance.CreateEffectAtWorldPos(_effectOnEliminatePos,pos,owner,1f,0); }
    [Rva(0x109f400)] public override void PreloadSpecialAudioSignals(string abilityId, string tmplId, Action<string, string> preloader) { throw new NoImpl(0x109f400); }
    [Rva(0x109f180)] public void GatherEffects(List<string> effects) { throw new NoImpl(0x109f180); }
    [Rva(0x109f790)] public ProjectileProbElimateBehaviour() { throw new NoImpl(0x109f790); }
}
