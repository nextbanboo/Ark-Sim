using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class LaserProjectile : LinkProjectile
{
    public bool _unlimitedAlreadyHit;
    public bool _ignoreTargetDead;
    public bool _hitIgnoreAttached;

    [Rva(0x94e7e0)] public override IEnumerator DoLink(Entity target) { return new _DoLink_d__3(0){__4__this=this,target=target}; }
    [Rva(0x94e8b0)] public override int GetMaxHitNum() { return 128; }
    [Rva(0x94e750)] public override bool CheckTargetAlreadyHitAndUpdate(Entity target) { return !_unlimitedAlreadyHit && base.CheckTargetAlreadyHitAndUpdate(target); }
    [Rva(0x94e910)] public override void OnHitTarget(Entity target) { if(isStopped)return;UpdateAlreadyHit(target);if(!m_isAttachedToTarget && !_hitIgnoreAttached){BattleController.StartBattleCoroutine(this,DoLink(target));return;}OnBehavioursHitTarget(target);_actionController.OnHitTarget(target);if(type!=Type.ONLY_GRAPHIC)BattleController.PlayAudioAtPos("ON_PROJECTILE_HIT",audioSignalKey,worldPosition,source); }
    [Rva(0x94eb50)] public LaserProjectile() { throw new NoImpl(0x94eb50); }
    [Rva(0x94e570)] public IEnumerator __n__0(Entity target) { return base.DoLink(target); }

    public sealed partial class _DoLink_d__3 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public LaserProjectile __4__this;
        public Entity target;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _DoLink_d__3(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x960d00)] public bool MoveNext()
        {
            int state = __1__state;
            LaserProjectile owner = __4__this;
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
            }
            if (owner.isValid && !owner.isStopped && (owner._ignoreTargetDead || BattleUtil.ValidAndAlive(owner.m_linkTarget)) && BattleUtil.ValidAndAlive(owner.m_source))
            {
                __2__current = Yields.sharedWaitForFixedUpdate;
                __1__state = 2;
                return true;
            }
            owner.StopMe();
            return false;
        }
        [Rva(0x960ee0)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _DoLink_d__3() { } // Placeholder: for subclasses and for loading snapshots
    }
}
