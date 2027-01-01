using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Abilities;

public partial class InputTargetProjectileEmitter : AbstractProjectileEmitter
{
    public string _projectileKey;
    public AbilityStandard.Event _emitEvent;
    public float _triggerDelta;
    public List<FixedPosition> m_fixedPositions;

    public bool projectileValid
    {
        [Rva(0x109c7d0)] get { throw new NoImpl(0x109c7d0); }
    }
    public Tile startTile
    {
        [Rva(0x109c830)] get {
        if (ability == null || !ability.inputTarget.Value.isValid || ability.inputTarget.Value.Lock().rootTile == null) return null;
        return ability.inputTarget.Value.Lock().rootTile;
    }
    }
    [Rva(0x109bc90)] public override void GatherProjectiles(List<string> projectiles) { throw new NoImpl(0x109bc90); }
    [Rva(0x109bd70)] public override void Init(AbilityStandard abilityStandard) { throw new NoImpl(0x109bd70); }
    [Rva(0x109c3e0)] public override void OnTick(FP deltaTime) {
        base.OnTick(deltaTime);
        if (!owner.isValid || !owner.alive) _ClearCoroutine();
    }
    [Rva(0x109be20)] public override void OnCastStart()
    {
        base.OnCastStart();
        m_fixedPositions.Clear();
        foreach (var dir in SharedConsts.FOUR_WAYS)
            m_fixedPositions.Add(new FixedPosition(startTile.mapPosition, dir));
    }
    [Rva(0x109c0e0)] public override void OnEvent(AbilityStandard.Event ev) {
        base.OnEvent(ev);
        if (ev == AbilityStandard.Event.ON_DETACHED) _ClearCoroutine();
        if (string.IsNullOrEmpty(_projectileKey) || ev != _emitEvent || startTile == null) return;
        var tile = startTile;
        if (tile == null) return;
        var positions = new List<FixedPosition>();
        positions.AddRange(m_fixedPositions);
        BattleController.StartBattleCoroutine(this, new __DoCast_d__14(0) { __4__this = this, start = tile, fixedPositions = positions });
    }
    [Rva(0x109c670)] public void _OnDetached() { throw new NoImpl(0x109c670); }
    [Rva(0x109c570)] public IEnumerator _DoCast(Tile start, List<FixedPosition> fixedPositions) { throw new NoImpl(0x109c570); }
    [Rva(0x109c4c0)] public void _ClearCoroutine() {
        if (BattleController.hasInstance) BattleController.StopAllBattleCoroutines(this, true);
    }
    [Rva(0x109c6d0)] public InputTargetProjectileEmitter() { throw new NoImpl(0x109c6d0); }

    public sealed partial class __DoCast_d__14 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public List<FixedPosition> fixedPositions;
        public InputTargetProjectileEmitter __4__this;
        public Tile start;
        public List<FixedPosition>.Enumerator __7__wrap1;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] public __DoCast_d__14(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x10a7fd0)] void IDisposable.Dispose() { throw new NoImpl(0x10a7fd0); }
        [Rva(0x10a7c50)] public bool MoveNext()
        {
            var emitter = __4__this;
            if (__1__state == 0)
            {
                __1__state = -1;
                __7__wrap1 = fixedPositions.GetEnumerator();
            }
            else if (__1__state != 1) return false;
            __1__state = -3;
            if (!__7__wrap1.MoveNext())
            {
                __1__state = -1;
                __7__wrap1.Dispose();
                __7__wrap1 = default;
                return false;
            }
            var pos = __7__wrap1.Current;
            BattleController.instance.CreateProjectile(emitter._projectileKey, emitter.owner, start, pos, emitter.ability, out _);
            __2__current = AsyncUtil.WaitForFixedSeconds(emitter._triggerDelta);
            __1__state = 1;
            return true;
        }
        [Rva(0x10a8060)] public void __m__Finally1() { throw new NoImpl(0x10a8060); }
        [Rva(0x10a7f80)] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoCast_d__14() { } // Placeholder: for subclasses and for loading snapshots
    }
}
