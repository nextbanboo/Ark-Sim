using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class BounceHitBehaviour : SelectorHitBehaviour
{
    public bool _bounceTimesAsDamageTimes;
    public float _perDamageInterval;
    public bool _allowRepetitionIfNoTarget;
    public bool _isChainLightingUse;
    public string _bounceBBKey;
    public float _atkScaleRatePerBounce;
    public bool _canSelectAllExceptTracetarget;
    public bool _dealHitWithOtherSelector;
    public bool _hitTraceTargetIfNoOtherTarget;
    public bool _useMapPosIfTargetInvalid;
    public TargetSelector _hitSelector;
    public bool _fixAllowRepetitionIfNoTarget;
    public TargetValidator _bounceConditionValidator;
    public bool _sortTargetsByHitCountAsc;
    public bool _notApplyBounceAtkScale;
    public bool _onlyApplyAppendAtkScaleAfterStartBounceOnce;
    public string _bounceAtkScaleBlackboard;
    public bool _overWriteAtkScale;
    public string _baseAtkScaleBlackboard;
    public string _overwritedMainEffectAfterFirstHit;
    public bool _assignHasStartBounceToBB;
    public bool _dontHitWhenTargetDead;
    public int m_bounceTimes;
    public bool m_validatorsInited;
    public BouncedAdvancedMovement m_movement;
    public List<ObjectPtr<Entity>> m_targetsList;
    public float m_maxBounceDamageDuration;
    public List<CoroutineId> m_coroutineIdList;
    public int m_allBounceTime;
    public FP m_atkScaleRatePerBounce;
    public FP m_atkScale;
    public bool m_hasStartBounce;
    public Dictionary<ObjectPtr<Entity>, int> m_targetCountDict;
    public float m_perDamageInterval;

    public bool needApplyBounceAtkScale
    {
        [Rva(0xdee7e0)] get { return _notApplyBounceAtkScale == false; }
    }
    public bool notChainLightingUse
    {
        [Rva(0xdee840)] get { return _isChainLightingUse == false; }
    }
    public bool BounceTimesAsDamageTimes
    {
        [Rva(0xdee720)] get { return _bounceTimesAsDamageTimes; }
    }
    public bool DealHitWithOtherSelector
    {
        [Rva(0xdee780)] get { return _dealHitWithOtherSelector; }
    }
    [Rva(0xded540)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start,target,projectile);m_targetsList.Clear();m_coroutineIdList.Clear();m_atkScaleRatePerBounce=FP.One;m_validatorsInited=false;m_hasStartBounce=false;if(_assignHasStartBounceToBB && projectile.blackboard!=null)projectile.blackboard.Assign("first_bounce_flag",0f);if(_sortTargetsByHitCountAsc)m_targetCountDict.Clear();if(_hitSelector!=null){_hitSelector.SetData(projectile.blackboard);_hitSelector.Reset(source,projectile.ability,null);}if(projectile!=null && projectile.blackboard!=null){string key=_isChainLightingUse?"max_target":string.IsNullOrEmpty(_bounceBBKey)?"times":_bounceBBKey;int n=projectile.blackboard.GetIntOrDefault(key,0,false)-1;m_bounceTimes=n>=0?n:0;m_allBounceTime=m_bounceTimes;m_perDamageInterval=projectile.blackboard.GetFloatOrDefault(string.Format("{0}{1}","chain.","interval"),_perDamageInterval,false);m_maxBounceDamageDuration=m_bounceTimes*m_perDamageInterval;m_atkScaleRatePerBounce=projectile.blackboard.GetFpOrDefault(string.Format("{0}{1}","chain.","atk_scale"),(FP)_atkScaleRatePerBounce,false);m_atkScale=string.IsNullOrEmpty(_baseAtkScaleBlackboard)?(FP)1:projectile.blackboard.GetFpOrDefault("atk_scale",FP.One,false);}foreach(var b in projectile.behaviours){if(b is BouncedAdvancedMovement move){m_movement=move;break;}}if(_bounceConditionValidator!=null)_bounceConditionValidator.SetData(projectile.source,projectile.blackboard,false); }
    [Rva(0xdec5b0)] public override bool DealHitTarget(Entity target, bool force) { if(_dontHitWhenTargetDead && target!=null && !target.alive)return false;return base.DealHitTarget(target,force); }
    [Rva(0xdec6d0)] public override void DoSelectTargetToHit(Vector2 inputPos) {
        if (traceTarget != null)
            inputPos = traceTarget.mapPosition;
        else if (_useMapPosIfTargetInvalid && projectile.traceTargetMapPos.HasValue)
            inputPos = projectile.traceTargetMapPos.Value;
        
        if (traceTarget != null)
        {
            if (_dealHitWithOtherSelector && _hitSelector != null)
            {
                using (var hits = _hitSelector.FindTargets_DISPOSE(inputPos))
                    for (int i = 0; i < hits.Count; ++i)
                        DealHitTarget(hits[i], false);
            }
            else
            {
                if (_bounceTimesAsDamageTimes && m_bounceTimes > 0)
                {
                    for (int i = 1; i <= m_bounceTimes; ++i)
                    {
                        var closure = new __c__DisplayClass44_0 { __4__this = this, currentTraceTarget = traceTarget };
                        m_coroutineIdList.Add(AsyncUtil.InvokeAsyncFixedSeconds(this,
                            new System.Action(closure._DoSelectTargetToHit_b__0), i * m_perDamageInterval));
                    }
                }
                _ApplyAtkScale();
                DealHitTarget(traceTarget, false);
            }
        }
        
        if (_canSelectAllExceptTracetarget)
            m_targetsList.Clear();
        if (!_sortTargetsByHitCountAsc)
            m_targetsList.Add(ObjectPtr.Wrap(traceTarget));
        else
        {
            var ptr = ObjectPtr.Wrap(traceTarget);
            if (m_targetCountDict.ContainsKey(ptr))
                m_targetCountDict[ptr] = m_targetCountDict[ptr] + 1;
            else
                m_targetCountDict.Add(ptr, 1);
        }
        if (_bounceConditionValidator != null &&
            (traceTarget == null || !_bounceConditionValidator.Validate(traceTarget)))
        {
            _DoEndBounce();
            return;
        }
        if (!m_hasStartBounce && !string.IsNullOrEmpty(_overwritedMainEffectAfterFirstHit))
            projectile.ReplaceMainEffect(_overwritedMainEffectAfterFirstHit);
        
        bool noTarget = true;
        if (m_bounceTimes > 0)
        {
            using (var choices = selector.FindTargets_DISPOSE(inputPos))
            {
                if (_sortTargetsByHitCountAsc)
                {
                    if (Torappu.CollectionExtensions.SafeCount(choices) > 0)
                    {
                        choices.Sort(new Comparison<Entity>(_DoSelectTargetToHit_b__44_1));
                        if (Torappu.CollectionExtensions.SafeCount(choices) > 1)
                            choices.Remove(traceTarget);
                        m_movement.ChangeTraceTarget(choices[0]);
                        noTarget = false;
                    }
                }
                else
                {
                    for (int i = 0; i < choices.Count; ++i)
                    {
                        if (m_targetsList.Contains(choices[i]))
                            continue;
                        m_movement.ChangeTraceTarget(choices[i]);
                        noTarget = false;
                        break;
                    }
                    if (noTarget && _allowRepetitionIfNoTarget && choices.Count > (_fixAllowRepetitionIfNoTarget ? 0 : 1))
                    {
                        for (int i = 0; i < choices.Count; ++i)
                        {
                            if (choices[i] == traceTarget)
                                continue;
                            m_movement.ChangeTraceTarget(choices[i]);
                            noTarget = false;
                            break;
                        }
                    }
                    else if (noTarget && _hitTraceTargetIfNoOtherTarget && traceTarget != null)
                        DealHitTarget(traceTarget, false);
                }
            }
        }
        if (m_bounceTimes < 1 || noTarget)
            _DoEndBounce();
        --m_bounceTimes;
        m_hasStartBounce = true;
        if (_assignHasStartBounceToBB && projectile.blackboard != null)
            projectile.blackboard.Assign("first_bounce_flag", 1f);
    }
    [Rva(0xdedf70)] public void _ApplyAtkScale() { if(_notApplyBounceAtkScale)return;var origin=m_atkScale;if(m_hasStartBounce){int times=m_allBounceTime-m_bounceTimes;origin=(!_onlyApplyAppendAtkScaleAfterStartBounceOnce || times<1)?BattleUtil.MergeScaleMultipleTimes(origin,m_atkScaleRatePerBounce,times):m_atkScaleRatePerBounce;}if(!string.IsNullOrEmpty(_bounceAtkScaleBlackboard))projectile.blackboard.Assign(_bounceAtkScaleBlackboard,origin);projectile.ApplyAtkScaleToDamageNode(origin,false,_overWriteAtkScale,false); }
    [Rva(0xdee2b0)] public bool _StopBounceByTraceTargetValidate() { throw new NoImpl(0xdee2b0); }
    [Rva(0xdee0b0)] public void _DoEndBounce() { m_movement.EndBounce();if(m_movement.comeBack)m_movement.DoComeBack();else _StopProjectile(); }
    [Rva(0xdee3d0)] public void _StopProjectile() { if(MathUtil.GT(m_maxBounceDamageDuration,0f))AsyncUtil.InvokeAsyncFixedSeconds(this,new System.Action(__StopProjectile_b__48_0),m_maxBounceDamageDuration);else Stop(); }
    [Rva(0xded480)] public override void GatherEffects(List<string> effects) { throw new NoImpl(0xded480); }
    [Rva(0xdee500)] public BounceHitBehaviour() { throw new NoImpl(0xdee500); }
    [Rva(0xdedbd0)] public int _DoSelectTargetToHit_b__44_1(Entity a, Entity b) { throw new NoImpl(0xdedbd0); }
    [Rva(0xdede10)] public void __StopProjectile_b__48_0() { foreach(var id in m_coroutineIdList)BattleController.StopBattleCoroutine(this,id);Stop(); }
}
