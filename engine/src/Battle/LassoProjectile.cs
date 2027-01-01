using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class LassoProjectile : LinkProjectile
{
    public bool _keepWhenRallyPointLikeSwitch;

    [Rva(0x94ebb0)] public override IEnumerator DoLink(Entity target) { return new _DoLink_d__1(0){__4__this=this,target=target}; }
    [Rva(0x94f040)] public bool _ValidForLassoProjectile() { var rally=m_linkTarget.Lock() as RallyPoint;if(rally!=null)return rally.inDefaultMode;var e=m_linkTarget.Lock() as Enemy;if(e!=null)return !e.attributes.GetAbnormalFlag(AbnormalFlag.OUT_OF_GROUND);return true; }
    [Rva(0x94ec80)] public override void OnHitTarget(Entity target) { base.OnHitTarget(target);if(type!=Type.ONLY_GRAPHIC)BattleController.instance.eventPool.On((BattleEvent)0x1e,_OnRallyPointLikeSwitch); }
    [Rva(0x94edb0)] public override void OnProjectileStop() { base.OnProjectileStop();if(type!=Type.ONLY_GRAPHIC)BattleController.instance.eventPool.Remove((BattleEvent)0x1e,_OnRallyPointLikeSwitch); }
    [Rva(0x94eed0)] public void _OnRallyPointLikeSwitch(object arg) { throw new NoImpl(0x94eed0); }
    [Rva(0x94f260)] public LassoProjectile() { throw new NoImpl(0x94f260); }
    [Rva(0x94e570)] public IEnumerator __n__0(Entity target) { return base.DoLink(target); }

    public sealed partial class _DoLink_d__1 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public LassoProjectile __4__this;
        public Entity target;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DoLink_d__1(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x960aa0)] public bool MoveNext()
        {
            int state = __1__state;
            LassoProjectile owner = __4__this;
            if (state == 0)
            {
                __1__state = -1;
                __2__current = new LinkProjectile._DoLink_d__46(0) { __4__this = owner, target = target };
                __1__state = 1;
                return true;
            }
            if (state == 1)
            {
                __1__state = -1;
                owner.EnsureLifeTime(owner.m_linkDuration, false);
            }
            else
            {
                if (state != 2) return false;
                __1__state = -1;
                if (owner._keepHitTarget) owner.DealHitTarget(target, true);
            }
            if (owner.isValid && !owner.isStopped && BattleUtil.ValidAndAlive(owner.m_linkTarget) && BattleUtil.ValidAndAlive(owner.m_source) && owner._ValidForLassoProjectile())
            {
                __2__current = Yields.sharedWaitForFixedUpdate;
                __1__state = 2;
                return true;
            }
            owner.StopMe();
            return false;
        }
        [Rva(0x960cb0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DoLink_d__1() { } // Placeholder: for subclasses and for loading snapshots
    }
}
