using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class SkeletonAnimation : SkeletonRenderer, ISkeletonAnimation, IAnimationStateComponent
{
    public AnimationState state;
    public bool wasUpdatedAfterInit;
    public UpdateBonesDelegate _BeforeApply;
    public UpdateBonesDelegate _UpdateLocal;
    public UpdateBonesDelegate _UpdateWorld;
    public UpdateBonesDelegate _UpdateComplete;
    public string _animationName;
    public bool loop;
    public float timeScale;
    public bool m_cacheFixedBoundsCenterOnce;
    public UpdateBonesDelegate BeforeApply;
    public event UpdateBonesDelegate UpdateLocal;
    public event UpdateBonesDelegate UpdateWorld;
    public event UpdateBonesDelegate UpdateComplete;

    public bool EnableManualUpdate { get; set; }
    public bool cacheFixedBoundsCenterOnce
    {
        [Rva(0x646add0)] get { return m_cacheFixedBoundsCenterOnce; }
        [Rva(0x646b1e0)] set { m_cacheFixedBoundsCenterOnce = value; if (value) fixedBoundsCenter = null; }
    }
    public AnimationState AnimationState
    {
        [Rva(0x646ad80)] get { Initialize(false, false); return state; }
    }
    public string AnimationName
    {
        [Rva(0x646ad20)] get { if (!valid) return _animationName; var e = state.GetCurrent(0); return e == null ? null : e.Animation.Name; }
        [Rva(0x646b0a0)] set { Initialize(false, false); if (_animationName == value) { var e = state.GetCurrent(0); if (e != null && e.Loop == loop) return; } _animationName = value; if (string.IsNullOrEmpty(value)) { state.ClearTrack(0); return; } var an = skeletonDataAsset.GetSkeletonData(false).FindAnimation(value); if (an != null) state.SetAnimation(0, an, loop); }
    }
    [Rva(0x646a7d0)] public void TorappuOnly_SetRawAnimationName(string animationName) { throw new NoImpl(0x646a7d0); }
    [Rva(0x646a360)] public static SkeletonAnimation AddToGameObject(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, bool quiet) { throw new NoImpl(0x646a360); }
    [Rva(0x646a760)] public static SkeletonAnimation NewSkeletonAnimationGameObject(SkeletonDataAsset skeletonDataAsset, bool quiet) { throw new NoImpl(0x646a760); }
    [Rva(0x646a4e0)] public override void ClearState() { base.ClearState(); state?.ClearTracks(); }
    [Rva(0x646a5c0)] public override void Initialize(bool overwrite, bool quiet) {
        if (valid && !overwrite) return; base.Initialize(overwrite, quiet); if (!valid) return;
        state = new AnimationState(skeletonDataAsset.GetAnimationStateData()); wasUpdatedAfterInit = false;
        if (string.IsNullOrEmpty(_animationName)) return; var animation = skeletonDataAsset.GetSkeletonData(false).FindAnimation(_animationName); if (animation != null) state.SetAnimation(0, animation, loop);
    }
    [Rva(0x646a850)] public void Update() { if (!EnableManualUpdate) Update(Time.deltaTime); }
    [Rva(0x646a890)] public void Update(float deltaTime) {
        if (!valid || state == null) return; wasUpdatedAfterInit = true; if ((int)updateMode < 1) return;
        UpdateAnimationStatus(deltaTime); if ((int)updateMode != 1) ApplyAnimation();
    }
    [Rva(0x646a7f0)] public void UpdateAnimationStatus(float deltaTime) { deltaTime *= timeScale; skeleton.Update(deltaTime); state.Update(deltaTime); }
    [Rva(0x646a3e0)] public void ApplyAnimation() {
        // Battles do not look at bones: only advance time and fire events. The original engine host saves work the same way (skipPose in native/src/loop.cpp)
        _BeforeApply?.Invoke(this); state.ApplyEventTimelinesOnly(skeleton); _UpdateLocal?.Invoke(this); if (_UpdateWorld != null) _UpdateWorld(this); _UpdateComplete?.Invoke(this);
    }
    [Rva(0x646a710)] public override void LateUpdate() { if (!wasUpdatedAfterInit) Update(0f); m_cacheFixedBoundsCenterOnce = false; }
    [Rva(0x646aa00)] public SkeletonAnimation() { throw new NoImpl(0x646aa00); }
}
