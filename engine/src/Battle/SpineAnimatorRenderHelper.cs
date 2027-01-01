using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class SpineAnimatorRenderHelper : SingletonWithMonoHost<SpineAnimatorRenderHelper, BattleController>, IDisposable
{
    public Dictionary<SpineAnimatorEffectType, SpineAnimatorEffect> s_effectCache;
    public Dictionary<IFaceConfiguration, FacePropertyBlockHolder> s_faceBlockCache;

    [Rva(0x6424b0)] [Visual] public SpineAnimatorRenderHelper() { }
    [Rva(0x641980)] [Visual] public void _ApplyEffect(SpineAnimator animator, SpineAnimatorEffect.Param param) { }
    [Rva(0x641fa0)] [Visual] public SpineAnimatorEffect _GetEffect(SpineAnimatorEffectType effectType) { return default; }
    [Rva(0x641cc0)] [Visual] public static SpineAnimatorEffect _CreateEffect(SpineAnimatorEffectType effectType) { return default; }
    [Rva(0x6417f0)] [Visual] public void Dispose() { }
    [Rva(0x6421d0)] [Visual] public FacePropertyBlockHolder _GetOrCreateFaceBlockHolder(IFaceConfiguration face) { return default; }
    [Rva(0x641890)] [Visual] public static void SetFloatToPropertyBlock(IFaceConfiguration face, int propertyId, float value, int materialIndex) { }
    [Rva(0x6420a0)] [Visual] public static int _GetMaterialCount(Renderer renderer) { return default; }
    [Rva(0x640ec0)] [Visual] public static void ApplyPropertyBlock(IFaceConfiguration face, int materialIndex) { }
    [Rva(0x641490)] [Visual] public static void ClearFacePropertyBlocks(IFaceConfiguration face) { }
    [Rva(0x640c50)] [Visual] public static void ApplyDitherEffect(SpineAnimator animator, bool enabled, float intensity, string faceKey, int materialIndex) { }
    [Rva(0x640a20)] [Visual] public static void ApplyBaselineEffect(SpineAnimator animator, float baselineHeight, string faceKey, int materialIndex) { }
    [Rva(0x641230)] [Visual] public static void ApplySleepTileEffect(SpineAnimator animator, float fadeHeight, float onSleepTile, string faceKey, int materialIndex) { }

    public partial class FacePropertyBlockHolder
    {
        public MaterialPropertyBlock commonBlock;
        public Dictionary<int, MaterialPropertyBlock> materialBlocks;
        public Dictionary<int, float> m_commonFloatProperties;
        public Dictionary<int, HashSet<int>> m_explicitPerMaterialFloats;

        [Rva(0x637c70)] [Visual] public MaterialPropertyBlock GetMaterialPropertyBlock(int materialIndex) { return default; }
        [Rva(0x637e70)] [Visual] public void SetFloat(int propertyId, float value, int materialIndex) { }
        [Rva(0x637bd0)] [Visual] public void Clear() { }
        [Rva(0x6381c0)] [Visual] public FacePropertyBlockHolder() { }
    }

    public sealed partial class __c__DisplayClass4_0
    {
        public SpineAnimatorEffect effect;
        public SpineAnimator animator;
        public SpineAnimatorEffect.Param param;

        [Rva(0x52acc0)] [Visual] public __c__DisplayClass4_0() { }
        [Rva(0x64e1a0)] [Visual] public void __ApplyEffect_b__0(IFaceConfiguration face) { }
    }
}
