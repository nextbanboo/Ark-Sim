using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class HarpoonProjectile : LinkProjectile
{
    public float WAIT_CHECK_HIGNLAND;
    public int _pullForceLevel;
    public float _pullSourceOffset;
    public bool _stopAfterPulledBack;
    public bool _ignoreTargetMess;
    public bool _stopWhenCollideWithHighLand;
    public bool _notInfluencedByBlock;
    public bool _pullToPosInBB;
    public int m_pullForceLevel;
    public Vector2 m_pullBackDestination;
    public bool m_isPullStopped;
    public FP m_targetTime;

    public int pullForceLevel
    {
        [Rva(0x94e6f0)] get { return m_pullForceLevel; }
    }
    [Rva(0x94e460)] public override void OnReset() { base.OnReset();m_isPullStopped=false;m_targetTime=(FP)0; }
    [Rva(0x94ded0)] public override void OnInit(float initHeight) { base.OnInit(initHeight);var s=m_source.Lock();if(_pullToPosInBB && blackboard.TryGetFP("col",out var col) && blackboard.TryGetFP("row",out var row))m_pullBackDestination=new Vector2((float)col,(float)row);else m_pullBackDestination=s!=null?s.mapPosition+SharedConsts.FOUR_WAYS[(int)s.direction]*_pullSourceOffset:mapPosition;
        m_pullForceLevel=_pullForceLevel;if(blackboard!=null)m_pullForceLevel=blackboard.GetIntOrDefault("force",m_pullForceLevel,false); }
    [Rva(0x94e1d0)] public override void OnProjectileStop() { base.OnProjectileStop();if(m_isAttachedToTarget && BattleUtil.ValidAndAlive(m_linkTarget)){m_isAttachedToTarget=false;var enemy=m_linkTarget.Lock() as Enemy;if(enemy!=null){if(_stopWhenCollideWithHighLand)enemy.eventPool.Remove(Entity.Event.ON_COLLIDE_WITH_HIGHLAND,_StopCollideHighLand);if(type!=Type.ONLY_GRAPHIC)enemy.EndPull(this);m_isPullStopped=true;var c=source as Character;if(c!=null)c.SearchBlockeeImmediate();}}BattleController.StopAllBattleCoroutines(this,true); }
    [Rva(0x94e5b0)] public void _StopCollideHighLand(object obj) { throw new NoImpl(0x94e5b0); }
    [Rva(0x94e500)] public void SetPullForceLevel(int level) { m_pullForceLevel = level; }
    [Rva(0x94de00)] public override IEnumerator DoLink(Entity rawTarget) { return new _DoLink_d__19(0){__4__this=this,rawTarget=rawTarget}; }
    [Rva(0x94e680)] public HarpoonProjectile() { throw new NoImpl(0x94e680); }
    [Rva(0x94e570)] public IEnumerator __n__0(Entity target) { return base.DoLink(target); }

    public sealed partial class _DoLink_d__19 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Entity rawTarget;
        public HarpoonProjectile __4__this;
        public Enemy _target_5__2;
        public float _forcePerSecond_5__3;
        public float _totalDistance_5__4;
        public bool _firstTouch_5__5;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DoLink_d__19(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x960230)] public bool MoveNext() {
        var owner = __4__this;
        switch (__1__state)
        {
            case 0:
                __1__state = -1;
                _target_5__2 = rawTarget as Enemy;
                if (_target_5__2 == null)
                {
                    __2__current = Yields.sharedWaitForFixedUpdate;
                    __1__state = 1;
                }
                else
                {
                    __2__current = new LinkProjectile._DoLink_d__46(0) { __4__this = owner, target = rawTarget };
                    __1__state = 2;
                }
                return true;
            case 1:
                __1__state = -1;
                return false;
            case 2:
            {
                __1__state = -1;
                int level = owner.m_pullForceLevel;
                int mass = owner._ignoreTargetMess ? 0 : _target_5__2.massLevel;
                owner.EnsureLifeTime((float)(level - mass) > -2f ? owner.linkDuration : (FP)0.5f, false);
                owner.m_targetTime = owner.currentTime + (FP)owner.WAIT_CHECK_HIGNLAND;
                if (owner._stopWhenCollideWithHighLand)
                    _target_5__2.eventPool.On(Entity.Event.ON_COLLIDE_WITH_HIGHLAND, owner._StopCollideHighLand);
                if (owner.type == Projectile.Type.ONLY_GRAPHIC)
                    return false;
                var source = owner.source;
                int extra = source != null ? source.baseForceLevel : 0;
                _forcePerSecond_5__3 = BattleFormula.CalculatePullForce(owner.m_pullForceLevel + extra, _target_5__2.massLevel);
                if (MathUtil.LE(_forcePerSecond_5__3, 0f))
                {
                    owner.StopMe();
                    return false;
                }
                _totalDistance_5__4 = (_target_5__2.mapPosition - owner.m_pullBackDestination).magnitude;
                _firstTouch_5__5 = true;
                break;
            }
            case 3:
            {
                __1__state = -1;
                var delta = _target_5__2.mapPosition - owner.m_pullBackDestination;
                float force = BattleUtil.CalculatePullAttenuationFactor(delta, _totalDistance_5__4) * _forcePerSecond_5__3;
                float epsilon = owner._pullToPosInBB ? owner._pullSourceOffset + 0.05f : 0.05f;
                if (MathUtil.CheckDistance(_target_5__2.mapPosition, owner.m_pullBackDestination, epsilon) ||
                    (!owner._notInfluencedByBlock && BattleUtil.CheckTargetWithinBlockRange(_target_5__2, owner.source as Character, true)))
                {
                    if (!owner.m_isPullStopped && _target_5__2.TryEarlyStopPull(owner))
                        owner.m_isPullStopped = true;
                    if (owner._stopAfterPulledBack)
                    {
                        owner.StopMe();
                        return false;
                    }
                    force = 0f;
                }
                var dir = delta.normalized;
                bool pulling = _firstTouch_5__5 ? _target_5__2.BeginPull(owner, dir, force)
                                                : _target_5__2.StillPull(owner, dir, force);
                if (!pulling)
                {
                    owner.StopMe();
                    return false;
                }
                _firstTouch_5__5 = false;
                if (owner._keepHitTarget)
                    owner.DealHitTarget(_target_5__2, true);
                break;
            }
            default:
                return false;
        }
        if (owner.isValid && BattleUtil.ValidAndAlive(owner.m_linkTarget) && BattleUtil.ValidAndAlive(owner.m_source))
        {
            __2__current = Yields.sharedWaitForFixedUpdate;
            __1__state = 3;
            return true;
        }
        owner.StopMe();
        return false;
    }
        [Rva(0x960a50)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DoLink_d__19() { } // Placeholder: for subclasses and for loading snapshots
    }
}
