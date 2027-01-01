using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DitherSpineAnimatorEffect : SpineAnimatorEffect
{
    public const string PARAM_USE_DITHER = "_UseDither";
    public const string PARAM_DITHER_INTENSITY = "_DitherIntensity";
    public static int USE_DITHER_ID;
    public static int DITHER_INTENSITY_ID;

    public override SpineAnimatorEffectType EffectType
    {
        [Rva(0x637b60)] get { throw new NoImpl(0x637b60); }
    }
    [Rva(0x6377b0)] public override void Apply(SpineAnimator animator, IFaceConfiguration face, Param param) {
        if (face == null || face.renderer == null) return;
        if (param.floatParamsRef.inst == null || !param.floatParamsRef.inst.TryGetValue(PARAM_USE_DITHER, out var use)) return;
        if (!param.TryGetFloat(PARAM_DITHER_INTENSITY, out var intensity)) return;
        if (intensity < 0f) intensity = 0f;
        else if (intensity > 1f) intensity = 1f;
        SpineAnimatorRenderHelper.SetFloatToPropertyBlock(face, USE_DITHER_ID, use, param.materialIndex);
        SpineAnimatorRenderHelper.SetFloatToPropertyBlock(face, DITHER_INTENSITY_ID, intensity, param.materialIndex);
        SpineAnimatorRenderHelper.ApplyPropertyBlock(face, param.materialIndex);
    }
    [Rva(0x637aa0)] public DitherSpineAnimatorEffect() { throw new NoImpl(0x637aa0); }
    static DitherSpineAnimatorEffect() { } // .cctor 0x637a20: static data is imported from original memory
}
