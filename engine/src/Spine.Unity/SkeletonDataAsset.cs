using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial class SkeletonDataAsset : ScriptableObject
{
    public AtlasAssetBase[] atlasAssets;
    public float scale;
    public TextAsset skeletonJSON;
    public bool isUpgradingBlendModeMaterials;
    public BlendModeMaterials blendModeMaterials;
    public List<SkeletonDataModifierAsset> skeletonDataModifiers;
    public string[] fromAnimation;
    public string[] toAnimation;
    public float[] duration;
    public float defaultMix;
    public RuntimeAnimatorController controller;
    public SkeletonData skeletonData;
    public AnimationStateData stateData;

    public bool IsLoaded
    {
        [Rva(0x26a3680)] get { throw new NoImpl(0x26a3680); }
    }
    [Rva(0x646b200)] public void Reset() { throw new NoImpl(0x646b200); }
    [Rva(0x646b320)] public static SkeletonDataAsset CreateRuntimeInstance(TextAsset skeletonDataFile, AtlasAssetBase atlasAsset, bool initialize, float scale) { throw new NoImpl(0x646b320); }
    [Rva(0x646b240)] public static SkeletonDataAsset CreateRuntimeInstance(TextAsset skeletonDataFile, AtlasAssetBase[] atlasAssets, bool initialize, float scale) { throw new NoImpl(0x646b240); }
    [Rva(0x646b200)] public void Clear() { throw new NoImpl(0x646b200); }
    [Rva(0x646b5c0)] public AnimationStateData GetAnimationStateData() { if (stateData == null) GetSkeletonData(false); return stateData; }
    [Rva(0x646b760)] public SkeletonData GetSkeletonData(bool quiet) { if (skeletonJSON != null && skeletonData != null) return skeletonData; throw new NoImpl(0x646b760); }
    [Rva(0x646c000)] public void InitializeWithData(SkeletonData sd) { throw new NoImpl(0x646c000); }
    [Rva(0x646b480)] public void FillStateData() { throw new NoImpl(0x646b480); }
    [Rva(0x646b5f0)] public Atlas[] GetAtlasArray() { throw new NoImpl(0x646b5f0); }
    [Rva(0x646c250)] public static SkeletonData ReadSkeletonData(byte[] bytes, AttachmentLoader attachmentLoader, float scale) { throw new NoImpl(0x646c250); }
    [Rva(0x646c190)] public static SkeletonData ReadSkeletonData(string text, AttachmentLoader attachmentLoader, float scale) { throw new NoImpl(0x646c190); }
    [Rva(0x646c3a0)] public SkeletonDataAsset() { throw new NoImpl(0x646c3a0); }
}
