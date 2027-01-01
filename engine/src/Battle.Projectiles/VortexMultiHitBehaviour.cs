using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Projectiles;

public partial class VortexMultiHitBehaviour : SelectorHitBehaviour, IEffectSource
{
    public float _pullDuration;
    public string _castEffect;
    public int m_pullForceLevel;
    public List<FP> m_pullRemainingTimeList;

    [Rva(0xe2cff0)] public int RegisterPullRemainingTime() { throw new NoImpl(0xe2cff0); }
    [Rva(0xe2d160)] public IEnumerator _DoPull(Enemy target) { throw new NoImpl(0xe2d160); }
    [Rva(0xe2ce10)] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime);for(int i=0;i<m_pullRemainingTimeList.Count;i++){m_pullRemainingTimeList[i]-=deltaTime;if(m_pullRemainingTimeList[i]<(FP)0)m_pullRemainingTimeList[i]=(FP)0;} }
    [Rva(0xe2cb20)] public override void DoSelectTargetToHit(Vector2 inputPos) { base.DoSelectTargetToHit(inputPos);if(!string.IsNullOrEmpty(_castEffect))BattleController.instance.CreateEffect(_castEffect,projectile,source,1f); }
    [Rva(0xe2c8b0)] public override bool DealHitTarget(Entity target, bool force) { var hit=base.DealHitTarget(target,true);if(hit && target is Enemy enemy)BattleController.StartBattleCoroutine(this,new __DoPull_d__5(0){__4__this=this,target=enemy});return hit; }
    [Rva(0xe2ccf0)] public override void Init(ILocatable start, ILocatable target, Projectile projectile) { base.Init(start,target,projectile);if(projectile.blackboard!=null)m_pullForceLevel=projectile.blackboard.GetIntOrDefault("force",0,false);m_pullRemainingTimeList.Clear(); }
    [Rva(0xe2cc40)] public void GatherEffects(List<string> effects) { throw new NoImpl(0xe2cc40); }
    [Rva(0xe2d230)] public VortexMultiHitBehaviour() { throw new NoImpl(0xe2d230); }

    public sealed partial class __DoPull_d__5 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public VortexMultiHitBehaviour __4__this;
        public Enemy target;
        public float _forcePerSecond_5__2;
        public float _totalDistance_5__3;
        public bool _firstTouch_5__4;
        public ObjectPtr<Enemy> _targetPtr_5__5;
        public int _index_5__6;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoPull_d__5(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0xe2c110)] public bool MoveNext() {
        var owner = __4__this;
        switch (__1__state)
        {
            case 0:
            {
                __1__state = -1;
                int extra = owner.source != null ? owner.source.baseForceLevel : 0;
                _forcePerSecond_5__2 = BattleFormula.CalculatePullForce(owner.m_pullForceLevel + extra, target.massLevel);
                if (MathUtil.LE(_forcePerSecond_5__2, 0f))
                {
                    __2__current = Yields.sharedWaitForFixedUpdate;
                    __1__state = 1;
                    return true;
                }
                _totalDistance_5__3 = (target.mapPosition - owner.projectile.mapPosition).magnitude;
                _firstTouch_5__4 = true;
                _targetPtr_5__5 = ObjectPtr.Wrap(target);
                owner.m_pullRemainingTimeList.Add((FP)owner._pullDuration);
                _index_5__6 = owner.m_pullRemainingTimeList.Count - 1;
                break;
            }
            case 1:
                __1__state = -1;
                return false;
            case 2:
            {
                __1__state = -1;
                if (MathUtil.LE(owner.m_pullRemainingTimeList[_index_5__6], (FP)0))
                {
                    target.TryEarlyStopPull(owner.projectile);
                    target.EndPull(owner.projectile);
                    return false;
                }
                var delta = target.mapPosition - owner.projectile.mapPosition;
                float force = BattleUtil.CalculatePullAttenuationFactor(delta, _totalDistance_5__3) * _forcePerSecond_5__2;
                if (MathUtil.CheckDistance(target.mapPosition, owner.projectile.mapPosition, 0.05f))
                {
                    target.TryEarlyStopPull(owner.projectile);
                    force = 0f;
                }
                var dir = delta.normalized;
                bool pulling = _firstTouch_5__4 ? target.BeginPull(owner.projectile, dir, force)
                                                : target.StillPull(owner.projectile, dir, force);
                if (!pulling)
                {
                    target.EndPull(owner.projectile);
                    return false;
                }
                _firstTouch_5__4 = false;
                break;
            }
            default:
                return false;
        }
        if (owner.projectile.isValid && BattleUtil.ValidAndAlive(_targetPtr_5__5))
        {
            __2__current = Yields.sharedWaitForFixedUpdate;
            __1__state = 2;
            return true;
        }
        target.EndPull(owner.projectile);
        return false;
    }
        [Rva(0xe2c860)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoPull_d__5() { } // Placeholder: for subclasses and for loading snapshots
    }
}
