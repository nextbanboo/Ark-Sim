using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BaselineSpineAnimatorEffect : SpineAnimatorEffect
{
    public const string PARAM_BASELINE_Z = "_BaselineZ";
    public static int BASELINE_Z_ID;

    public override SpineAnimatorEffectType EffectType
    {
        [Rva(0x637560)] get { throw new NoImpl(0x637560); }
    }
    [Rva(0x637280)] public override void Apply(SpineAnimator animator, IFaceConfiguration face, Param param) { if(face!=null && face.renderer!=null && param.floatParamsRef.inst!=null && param.floatParamsRef.inst.TryGetValue(PARAM_BASELINE_Z,out var v)){SpineAnimatorRenderHelper.SetFloatToPropertyBlock(face,BASELINE_Z_ID,v,param.materialIndex);SpineAnimatorRenderHelper.ApplyPropertyBlock(face,param.materialIndex);} }
    [Rva(0x6374a0)] public BaselineSpineAnimatorEffect() { throw new NoImpl(0x6374a0); }
    static BaselineSpineAnimatorEffect() { } // .cctor 0x637450: static data is imported from original memory
}
