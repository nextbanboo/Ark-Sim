using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class DitherIntensitySpineAnimatorBehaviour : UnitAnimator.Behaviour
{
    public float _defaultDitherIntensity;
    public DG.Tweening.Ease _tweenEase;
    public float _tweenTime;
    public List<DitherInfoPack> _ditherInfoList;
    public SpineAnimator m_spineAnimator;
    public DG.Tweening.Tween m_ditherTween;
    public float m_currentDitherIntensity;
    public float m_targetDitherIntensity;
    public float m_cachedTargetDitherIntensity;

    [Rva(0x622a80)] [Visual] public override void Init(UnitAnimator unitAnimator) { base.Init(unitAnimator); }
    [Rva(0x622c90)] [Visual] public override void OnTick(FP deltaTime) { base.OnTick(deltaTime); }
    [Rva(0x622f90)] [Visual] public void SetDitherIntensity(float newDitherIntensity) { }
    [Rva(0x623280)] [Visual] public void _TweenDither() { }
    [Rva(0x6230a0)] [Visual] public void _ApplyCurrentDither() { }
    [Rva(0x623200)] [Visual] public void _KillDitherTween() { }
    [Rva(0x623450)] [Visual] public DitherIntensitySpineAnimatorBehaviour() { }
    [Rva(0x623080)] [Visual] public float __TweenDither_b__13_0() { return default; }
    [Rva(0x623090)] [Visual] public void __TweenDither_b__13_1(float value) { }

    public partial class DitherInfoPack
    {
        public string faceKey;
        public int materialIndex;

        [Rva(0x622a70)] [Visual] public DitherInfoPack() { }
    }
}
