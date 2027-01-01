using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class MeshAnimator : UnitAnimator
{
    public Animation _animation;
    public Transform _muzzleTransform;
    public Transform _hitTransform;
    public Transform _headTransform;
    public Transform _graphicFootTransform;
    public Transform _specialPoint0;
    public Transform _specialPoint1;
    public Transform _specialPoint2;
    public Transform _specialPoint3;
    public Transform _specialPoint4;
    public Transform _specialPoint5;
    public Transform _specialPoint6;
    public Transform _specialPoint7;
    public Transform _specialPoint8;
    public Transform _specialPoint9;
    public Transform _specialPoint10;
    public Transform _specialPoint11;
    public Transform _specialPoint12;
    public Transform _specialPoint13;
    public Transform _specialPoint14;
    public Transform _specialPoint15;
    public AnimationData[] _animations;
    public bool _enableShowDamageFlash;
    public bool _enableRotate;
    public bool _rotateMeshOnly;
    public Transform _meshTransform;
    public bool _justRotateHandler;
    public bool _useMaterialTintColorAsDefaultColor;
    public bool _fixedTweenEndColor;
    public Renderer[] _constRenders;
    public bool _hitTransformStable;
    public bool _enableThemeTintColor;
    public bool _enableEmissionColor;
    public bool _checkMissing;
    public bool _useGraphicFootAsFootTransform;
    public CharacterSkinHooker m_skinHooker;
    public Color m_defaultColor;
    public Color m_defaultEmissionColor;
    public bool m_defaultEmissionEnable;
    public Renderer[] m_renderers;
    public bool m_initDataFlag;
    public Dictionary<string, AnimationData> m_animationDict;
    public DG.Tweening.Tween m_lastTween;
    public CurrentAniState m_currentAniState;

    public override CharacterSkinHooker skinHooker
    {
        [Rva(0x631520)] get { return m_skinHooker; }
    }
    public override Color color
    {
        [Rva(0x630ba0)] [Visual] get { return m_defaultColor; } // The material colour is not stored; the original also returns this when there is no material
        [Rva(0x631580)] [Visual] set { }
    }
    public override Color emissionColor
    {
        [Rva(0x630ca0)] [Visual] get { return default; }
        [Rva(0x631680)] [Visual] set { }
    }
    public override Transform graphicTransform
    {
        [Rva(0x630f80)] get { return transform; }
    }
    public override Transform muzzleTransform
    {
        [Rva(0x6311f0)] get { return _muzzleTransform == null ? footTransform : _muzzleTransform; }
    }
    public override Transform hitTransform
    {
        [Rva(0x6310b0)] get { if (BattleController.isDeterministic && _hitTransform == null && _hitTransformStable) return transform; return _hitTransform == null ? footTransform : _hitTransform; }
    }
    public override Transform footTransform
    {
        [Rva(0x630e20)] get { return _useGraphicFootAsFootTransform ? graphicFootTransform : renderer.transform; }
    }
    public override Transform graphicFootTransform
    {
        [Rva(0x630ed0)] get { return _graphicFootTransform == null ? base.graphicFootTransform : _graphicFootTransform; }
    }
    public override Transform headTransform
    {
        [Rva(0x630fe0)] get { return _headTransform == null ? footTransform : _headTransform; }
    }
    public override Transform shadowTransform
    {
        [Rva(0x6314a0)] get { return footTransform; }
    }
    public Renderer renderer
    {
        [Rva(0x6312c0)] get { _InitRenderersIfNot(); return m_renderers[0]; }
    }
    public virtual Animation animation
    {
        [Rva(0x630ae0)] get { return _animation; }
    }
    [Rva(0x62eea0)] public override void Init(Unit host) { base.Init(host); InitAnimationDataIfNot(); }
    [Rva(0x62e730)] [Visual] public override void EnableVisualPart(bool enable) { }
    [Rva(0x62ea80)] public override CurrentAniState GetCurrentAniState() { return m_currentAniState; }
    [Rva(0x62e590)] [Visual] public override void DoResetColor(UnitAnimator oldAnimator) { }
    [Rva(0x62fba0)] public override void Stop() { base.Stop(); if (animation != null) animation.Stop(); }
    [Rva(0x62f8a0)] public override float PlayAnimationInternal(string animKey, bool forceFromStart, float speed) { return PlayAnimation(GetAnimationData(animKey, false), forceFromStart, speed); }
    [Rva(0x62e4b0)] public override bool ContainsAnimationInternal(string animKey, bool allowEmpty) { var data = GetAnimationData(animKey, true); if (allowEmpty) return data != null; return data != null && data.valid && !string.IsNullOrEmpty(data.animName); }
    [Rva(0x62e9b0)] public override bool GetAnimationTimeInternal(string animKey, out float time) { var data = GetAnimationData(animKey, true); if (data == null) { time = 0f; return false; } time = data.time / data.speed; return true; }
    [Rva(0x62e8e0)] public override bool GetAnimationTimeInternal(string animKey, out float time, out float speed) { var data = GetAnimationData(animKey, true); if (data == null) { time = 0f; speed = 1f; return false; } time = data.time / data.speed; speed = data.speed; return true; }
    [Rva(0x62f560)] [Visual] public override void OnTakeDamage(ref Modifier modifier) { } // Hit flash only; the recorder skips it too
    [Rva(0x62f4c0)] public override void OnFinish() { if (m_lastTween != null) { DG.Tweening.TweenExtensions.Kill(m_lastTween, false); m_lastTween = null; } base.OnFinish(); }
    [Rva(0x62eb10)] public override Transform GetMountPoint(Entity.MountPointType mountPointType)
    {
        switch ((int)mountPointType)
        {
            case 0: return footTransform; case 1: return hitTransform; case 2: return muzzleTransform; case 3: return headTransform;
            case 5: return _specialPoint0; case 6: return _specialPoint1; case 8: return _specialPoint2; case 9: return _specialPoint3; case 10: return _specialPoint4; case 11: return _specialPoint5; case 12: return _specialPoint6; case 13: return _specialPoint7; case 14: return _specialPoint8; case 15: return _specialPoint9; case 16: return _specialPoint10; case 17: return _specialPoint11; case 18: return _specialPoint12; case 19: return _specialPoint13; case 20: return _specialPoint14; case 21: return _specialPoint15;
            default: return null;
        }
    }
    [Rva(0x62fcb0)] public override bool TryHookEffect(string originEffectKey, out string newEffectKey) { if (m_skinHooker != null && m_skinHooker.TryHookEffect(originEffectKey, out newEffectKey)) return true; newEffectKey = null; return false; }
    [Rva(0x62e420)] public override void Awake() { base.Awake(); m_skinHooker = GetComponent<CharacterSkinHooker>(); }
    // The model animation is visual only; just the returned duration is kept here
    [Rva(0x62f960)] public float PlayAnimation(AnimationData data, bool forceFromStart, float speed)
    {
        if (data == null || !data.valid) return 0f;
        m_currentAniState.playSpeed = speed; m_currentAniState.animKey = data.animName;
        return data.time / (speed * data.speed);
    }
    [Rva(0x62e800)] public AnimationData GetAnimationData(string animKey, bool ignoreInvalid) { if (!m_animationDict.TryGetValue(animKey, out var data)) return null; return ignoreInvalid || data.valid ? data : null; }
    [Rva(0x62ed80)] public void InitAnimationDataIfNot() { if (m_initDataFlag) return; m_initDataFlag = true; foreach (var data in _animations) m_animationDict.Add(data.animKey, data); UpdateAnimationData(_checkMissing); }
    [Rva(0x62fe80)] public void UpdateAnimationData(bool checkMissing) { foreach(var p in m_animationDict){var d=p.Value;var clip=animation==null?null:animation.GetClip(d.animName);if(clip!=null){d.time=clip.length;d.clip=clip;d.valid=true;}else if(checkMissing)DLog.LogError("Missing animation: "+p.Key);else d.valid=false;} }
    [Rva(0x62e6d0)] public override void DoUpdateFaceSign(int faceSign) { }
    [Rva(0x6301a0)] public void _InitRenderersIfNot() { m_renderers ??= GetComponentsInChildren<Renderer>(); } // The rest reads the material colour; visual only
    [Rva(0x62f030)] public override void OnFaceChanged(Vector2 newDir, Vector2 oldDir, bool force, bool isIdle)
    {
        if (!_enableRotate) return; // The turning part RotateHandlerAnimatorBehaviour is not in the skeleton; battles that reach it will miss its rotation
        if (_justRotateHandler) return;
        int k = (int)MapUtil.GetDeltaDirection((SharedConsts.Direction)0, CalculateDirection(newDir, oldDir));
        var t = _rotateMeshOnly && _meshTransform != null ? _meshTransform : graphicTransform;
        t.localRotation = Quaternion.Euler(0f, 0f, -k * 90f);
    }
    [Rva(0x630800)] [Visual] public void _SetEmissionColor(Color emission, bool enable) { }
    [Rva(0x630760)] public void _InitRotateHandlerIfNot() { throw new NoImpl(0x630760); }
    [Rva(0x630990)] public MeshAnimator() { throw new NoImpl(0x630990); }

    public partial class AnimationData
    {
        public string animKey;
        public string animName;
        public float speed;
        public float time;
        public bool valid;
        public AnimationClip clip;

        [Rva(0x637270)] public AnimationData() { throw new NoImpl(0x637270); }
    }
}
