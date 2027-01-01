using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Torappu.Battle;

partial class NetCatcherProjectile
{
    public sealed partial class _DoLink_d__29 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public Entity rawTarget;
        public NetCatcherProjectile __4__this;
        public Enemy _target_5__2;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DoLink_d__29(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x97bcf0)] public bool MoveNext() {
            var owner=__4__this;int state=__1__state;
            if(state==0){__1__state=-1;_target_5__2=rawTarget as Enemy;if(_target_5__2==null){__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;}else{__2__current=owner.__n__0(rawTarget);__1__state=2;}return true;}
            if(state==2){__1__state=-1;if(owner.type==Projectile.Type.ONLY_GRAPHIC)return false;__2__current=owner._DoPull(_target_5__2,owner.m_firstPullBackDestination,owner._firstPartTime,owner._DoLink_b__29_0,owner._stopAfterFirstPulledBack);__1__state=3;return true;}
            if(state==1||state==3)__1__state=-1;return false;
        }
        [Rva(0x97c000)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DoLink_d__29() { } // Placeholder: for subclasses and for loading snapshots
    }
}

partial class NetCatcherProjectile
{
    public sealed partial class __DoPull_d__33 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public NetCatcherProjectile __4__this;
        public Enemy target;
        public float duration;
        public Vector2 destination;
        public Func<bool> pullCond;
        public bool stopAfterPulledBack;
        public float _forcePerSecond_5__2;
        public float _totalDistance_5__3;
        public bool _firstTouch_5__4;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoPull_d__33(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x97c4f0)] public bool MoveNext() {
            var owner=__4__this;int state=__1__state;
            if(state==0)
            {
                __1__state=-1;owner.SetPullTime(target,duration);var from=owner.source;int extra=from!=null?from.baseForceLevel:0;_forcePerSecond_5__2=BattleFormula.CalculatePullForce(owner.m_pullForceLevel+extra,target.massLevel);
                if(MathUtil.LE(_forcePerSecond_5__2,0f)||owner.GetEffectFollowTarget()==null){owner.StopMe();__2__current=Yields.sharedWaitForFixedUpdate;__1__state=1;return true;}
                var p=target.mapPosition;_totalDistance_5__3=new Vector2(p.x-destination.x,p.y-destination.y).magnitude;_firstTouch_5__4=true;
            }
            else
            {
                if(state==1){__1__state=-1;return false;}if(state!=2)return false;__1__state=-1;if(!pullCond())return false;
                var p=target.mapPosition;var d=new Vector2(p.x-destination.x,p.y-destination.y);float force=BattleUtil.CalculatePullAttenuationFactor(d,_totalDistance_5__3)*_forcePerSecond_5__2;bool near=MathUtil.CheckDistance(target.mapPosition,destination,0.05f)||BattleUtil.CheckTargetWithinBlockRange(target,owner.source as Character,true);
                if(near){if(!owner.m_isPullStopped&&target.TryEarlyStopPull(owner))owner.m_isPullStopped=true;force=0f;}
                bool go=false;
                if(!near||!stopAfterPulledBack){var way=d.normalized;if(!_firstTouch_5__4)go=target.StillPull(owner,way,force);else if(target.BeginPull(owner,way,force)){_firstTouch_5__4=false;go=true;}}
                if(!go)return End(owner);if(owner._keepHitTarget)owner.DealHitTarget(target,true);
            }
            if(owner.isValid&&BattleUtil.ValidAndAlive(owner.m_linkTarget)&&BattleUtil.ValidAndAlive(owner.m_source)){__2__current=Yields.sharedWaitForFixedUpdate;__1__state=2;return true;}
            return End(owner);
        }
        static bool End(NetCatcherProjectile owner) { if(owner.GetEffectFollowTarget()!=null&&!owner.m_linkTarget.Lock().alive){owner.m_isFirstPart=false;owner.currentTime=owner.m_lifeTime-(FP)owner._secondPartTime;return false;}owner.StopMe();return false; }
        [Rva(0x97ccb0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoPull_d__33() { } // Placeholder: for subclasses and for loading snapshots
    }
}
