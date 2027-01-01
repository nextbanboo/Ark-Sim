using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle.Effects;

public partial class OnPlayEmitter : Effect.Behaviour, IEffectSource, IHookEffectBehaviour
{
    public string[] _effects;
    public bool _instant;
    public float _preDelay;
    public bool _useFaceVector;
    public bool _clearWhenFinish;
    public bool _keepPauseSync;
    public bool _useSourceEffectPos;
    public List<ObjectPtr<Effect>> m_effects;

    public bool instant
    {
        [Rva(0x12bf2c0)] [Visual] get { return default; }
    }
    [Rva(0x12be920)] [Visual] public override void Init(Effect effect) { base.Init(effect); }
    [Rva(0x12be5c0)] [Visual] public override void OnPlay() { }
    [Rva(0x12bf130)] [Visual] public void _OnPlayInternal() { }
    [Rva(0x12be9f0)] [Visual] public override void OnFinish() { base.OnFinish(); }
    [Rva(0x12bea70)] [Visual] public override void OnPaused(bool paused) { base.OnPaused(paused); }
    [Rva(0x12be880)] [Visual] public void GatherEffects(List<string> effects) { }
    [Rva(0x12bec30)] [Visual] public IEnumerator _DoEmitWithPreDelay() { return default; }
    [Rva(0x12bece0)] [Visual] public void _DoEmit() { }
    [Rva(0x12be820)] [Visual] public void ChangeEffectsExt(string ext) { }
    [Rva(0x12bf260)] [Visual] public OnPlayEmitter() { }

    public sealed partial class __DoEmitWithPreDelay_d__16 : IEnumerator<object>, IEnumerator, IDisposable
    {
        public int __1__state;
        public object __2__current;
        public OnPlayEmitter __4__this;

        object IEnumerator<object>.Current
        {
            get => __2__current;
        }
        object IEnumerator.Current
        {
            get => __2__current;
        }
        [Rva(0x552860)] [Visual] public __DoEmitWithPreDelay_d__16(int __1__state) { this.__1__state = __1__state; }
        [Rva(0x527f60)] [Visual] void IDisposable.Dispose() { }
        [Rva(0x12c6170)] [Visual] public bool MoveNext() { return default; }
        [Rva(0x12c6280)] [Visual] void IEnumerator.Reset() { throw new System.NotSupportedException(); }
        protected __DoEmitWithPreDelay_d__16() { } // Placeholder: for subclasses and for loading snapshots
    }
}
