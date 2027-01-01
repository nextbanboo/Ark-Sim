using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class ChainLightningHitBehaviour : SelectorHitBehaviour
{
    public float _atkScale;
    public bool _useChainPrefix;
    public bool _playChainEffectAndAudioAfterSelectTarget;
    public bool _selectTargetOnce;
    public bool _finishIfNoTarget;
    public CircleRange _rangeToLoad;
    public TargetValidator _freeJumpValidator;
    public TargetValidator _atkScaleUpValidator;
    public ChainLightningEffectBehaviour m_effect;
    public List<ObjectPtr<Entity>> m_targetsList;
    public List<Entity> m_cachedTargetsBuffer;
    public bool m_hasSelectedTargets;
    public float m_atkScale;
    public float m_atkScaleUp;
    public int m_freeJumpBonusTarget;

    public bool selectTargetOnce
    {
        [Rva(0xdf3fe0)] get { return _selectTargetOnce; }
    }
    public ChainLightningEffectBehaviour effect
    {
        [Rva(0xdf3f10)] get { if(m_effect==null)m_effect=GetComponent<ChainLightningEffectBehaviour>();return m_effect; }
    }
    public IEnumerable<ObjectPtr<Entity>> targetsList
    {
        [Rva(0xdf4040)] get { return m_targetsList; }
    }
    [Rva(0xdf2cf0)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { throw new NoImpl(0xdf2cf0); }
    [Rva(0xdf2a00)] public override void DoSelectTargetToHit(Vector2 inputPos) { if(_selectTargetOnce && m_hasSelectedTargets){m_cachedTargetsBuffer.Clear();for(int i=0;i<m_targetsList.Count;i++){var t=m_targetsList[i].Lock();if(t!=null && t.alive)m_cachedTargetsBuffer.Add(t);}_HitTargets(m_cachedTargetsBuffer);}else{using(var found=_FindTargets_DISPOSE(inputPos)){_HitTargets(found);m_hasSelectedTargets=true;}}if(_playChainEffectAndAudioAfterSelectTarget){effect.PlayLineEffect(m_targetsList);PlayChainAudio();} }
    [Rva(0xdf3710)] public void _HitTargets(IReadOnlyList<Entity> targets) { m_targetsList.Clear();int credit=0;FP scale=FP.One;for(int i=0;i<targets.Count;i++){if(_atkScaleUpValidator!=null && _atkScaleUpValidator.Validate(targets[i]))scale=BattleUtil.MergeScale(scale,(FP)m_atkScaleUp);if(i>0){if(credit>0)credit--;else if(!_IsFreeJump(targets[i-1]))scale=BattleUtil.MergeScale(scale,(FP)m_atkScale);}projectile.ApplyAtkScaleToDamageNode(scale,true,false,false);DealHitTarget(targets[i],false);m_targetsList.Add(targets[i]);if(_IsFreeJump(targets[i]))credit=m_freeJumpBonusTarget+1;} }
    [Rva(0xdf33d0)] public override void OnProjectileReached() { base.OnProjectileReached();if(!_playChainEffectAndAudioAfterSelectTarget){effect.PlayLineEffect(m_targetsList);PlayChainAudio();} }
    [Rva(0xdf3470)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);if(m_hasSelectedTargets && _finishIfNoTarget && m_targetsList.Count==0)projectile.StopMe(); }
    [Rva(0xdf3540)] public void PlayChainAudio() { if(m_targetsList==null || m_targetsList.Count<=1)return;var last=m_targetsList[m_targetsList.Count-1];if(last!=(ObjectPtr<Entity>)(Entity)null && last.isValid)projectile.PlayBehaviourAudio(last.Lock().worldPosition); }
    [Rva(0xdf3d00)] public bool _IsFreeJump(Entity target) { return _freeJumpValidator!=null && _freeJumpValidator.Validate(target); }
    [Rva(0xdf3c00)] public bool _IsAtkScaleUp(Entity target) { throw new NoImpl(0xdf3c00); }
    [Rva(0xdf3e00)] public ChainLightningHitBehaviour() { throw new NoImpl(0xdf3e00); }
}
