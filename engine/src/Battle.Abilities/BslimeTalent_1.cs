using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class BslimeTalent_1 : AbilityStandard, IActionNodeSource, IBuffSource
{
    public BuffData[] _buffs;
    public ActionArray _projectileActions;
    public BuffData[] _projectileBuffs;
    public Projectile.Event[] _ignoredProjectileEvents;

    public override FP cooldown
    {
        [Rva(0x1014930)] get { return FP.Zero; }
    }
    public override Category category
    {
        [Rva(0x10148d0)] get { return (Category)2; }
    }
    public override SelectTargetSource selectTargetSource
    {
        [Rva(0x10149b0)] get { return (SelectTargetSource)0; }
    }
    public override bool alwaysIncludeTarget
    {
        [Rva(0x1014870)] get { return false; }
    }
    [Rva(0x1014010)] public override void GatherActionNodes(List<Torappu.Battle.Action.ActionNode> results) { throw new NoImpl(0x1014010); }
    [Rva(0x1014460)] public override IList<Torappu.Battle.Action.ActionNode> GetEventActions(Event ev) { return null; }
    [Rva(0x1014530)] public override IList<Torappu.Battle.Action.ActionNode> GetProjectileActions(Projectile.Event ev, Projectile projectile) { if (_ignoredProjectileEvents != null && _ignoredProjectileEvents.Length != 0 && System.Array.IndexOf(_ignoredProjectileEvents, ev) >= 0) return null; if ((uint)ev > 2) return null; PreprocessActionsForProjectile(_projectileActions.Value); return _projectileActions.Value; }
    [Rva(0x10144d0)] public override IList<BuffData> GetPassiveBuffs() { return _buffs; }
    [Rva(0x1014400)] public override IList<BuffData> GetActiveBuffs() { return _projectileBuffs; }
    [Rva(0x1014700)] public override IEnumerator OnWaitForPreDelay() { return new _OnWaitForPreDelay_d__17(0); }
    [Rva(0x1014670)] public override IEnumerator OnWaitForPostDelay() { return new _OnWaitForPostDelay_d__18(0); }
    [Rva(0x1014360)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x1014360); }
    [Rva(0x10140b0)] public void GatherProjectileFromBuffs(BuffData[] buffs, List<string> projectiles) { throw new NoImpl(0x10140b0); }
    [Rva(0x1014790)] public BslimeTalent_1() { _buffs = new BuffData[0]; _projectileActions = new ActionArray(); }

    public sealed partial class _OnWaitForPreDelay_d__17 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPreDelay_d__17(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x104b770)] public bool MoveNext() { if (__1__state == 0) { __1__state = -1; __2__current = Yields.sharedWaitForFixedUpdate; __1__state = 1; return true; } if (__1__state == 1) __1__state = -1; return false; }
        [Rva(0x104b800)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPreDelay_d__17() { } // Placeholder: for subclasses and for loading snapshots
    }

    public sealed partial class _OnWaitForPostDelay_d__18 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public _OnWaitForPostDelay_d__18(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] void IDisposable.Dispose() { }
        [Rva(0x104b100)] public bool MoveNext() { if (__1__state == 0) { __1__state = -1; __2__current = Yields.sharedWaitForFixedUpdate; __1__state = 1; return true; } if (__1__state == 1) __1__state = -1; return false; }
        [Rva(0x104b190)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected _OnWaitForPostDelay_d__18() { } // Placeholder: for subclasses and for loading snapshots
    }
}
