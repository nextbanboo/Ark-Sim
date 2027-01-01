using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public abstract partial class SpineAnimatorEffect
{
    public abstract SpineAnimatorEffectType EffectType { get; }
    public abstract void Apply(SpineAnimator animator, IFaceConfiguration face, Param param);
    [Rva(0x6409c0)] public SpineAnimatorEffect() { }

    public partial struct Param : IDisposable
    {
        public SpineAnimatorEffectType effectType;
        public string faceKey;
        public int materialIndex;
        public Hypergryph.ToolKits.GenericPool<Dictionary<string, float>>.Ref floatParamsRef;

        [Rva(0x63cda0)] public void _CheckParams() { throw new NoImpl(0x63cda0); }
        [Rva(0x63cc00)] public void Dispose() { throw new NoImpl(0x63cc00); }
        [Rva(0x63cc40)] public void SetFloatParam(string key, float value) { if(floatParamsRef.inst==null)floatParamsRef=GenericDictPool<string,float>.Get();floatParamsRef.inst[key]=value; }
        [Rva(0x63cd10)] public bool TryGetFloat(string key, out float value) { value = 0f; if (floatParamsRef.inst == null) return false; return floatParamsRef.inst.TryGetValue(key, out value); }
    }
}
