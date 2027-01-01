using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Renderer : Component
{
    public bool castShadows
    {
        [Rva(0x6eb33b0)] [Visual] get { return default; }
        [Rva(0x6eb3df0)] [Visual] set { }
    }
    public bool motionVectors
    {
        [Rva(0x6eb37b0)] [Visual] get { return default; }
        [Rva(0x6eb40e0)] [Visual] set { }
    }
    public bool useLightProbes
    {
        [Rva(0x6eb3c10)] [Visual] get { return default; }
        [Rva(0x6eb4550)] [Visual] set { }
    }
    public Bounds bounds
    {
        [Rva(0x6eb3350)] [Visual] get { return default; }
        [Rva(0x6eb3da0)] [Visual] set { }
    }
    public Bounds localBounds
    {
        [Rva(0x6eb3660)] [Visual] get { return default; }
        [Rva(0x6eb4050)] [Visual] set { }
    }
    public bool enabled
    {
        [Rva(0x6eb33f0)] get { return _enabled; }
        [Rva(0x6eb3e40)] set { _enabled = value; }
    }
    public bool isVisible
    {
        [Rva(0x6eb34b0)] [Visual] get { return default; }
    }
    public UnityEngine.Rendering.ShadowCastingMode shadowCastingMode
    {
        [Rva(0x6eb3a10)] [Visual] get { return default; }
        [Rva(0x6eb4370)] [Visual] set { }
    }
    public bool receiveShadows
    {
        [Rva(0x6eb3910)] [Visual] get { return default; }
        [Rva(0x6eb4260)] [Visual] set { }
    }
    public bool forceRenderingOff
    {
        [Rva(0x6eb3430)] [Visual] get { return default; }
        [Rva(0x6eb3e90)] [Visual] set { }
    }
    public bool staticShadowCaster
    {
        [Rva(0x6eb2900)] [Visual] get { return default; }
        [Rva(0x6eb2fd0)] [Visual] set { }
    }
    public MotionVectorGenerationMode motionVectorGenerationMode
    {
        [Rva(0x6eb3770)] [Visual] get { return default; }
        [Rva(0x6eb40a0)] [Visual] set { }
    }
    public UnityEngine.Rendering.LightProbeUsage lightProbeUsage
    {
        [Rva(0x6eb3530)] [Visual] get { return default; }
        [Rva(0x6eb3f30)] [Visual] set { }
    }
    public UnityEngine.Rendering.ReflectionProbeUsage reflectionProbeUsage
    {
        [Rva(0x6eb3950)] [Visual] get { return default; }
        [Rva(0x6eb42b0)] [Visual] set { }
    }
    public uint renderingLayerMask
    {
        [Rva(0x6eb39d0)] [Visual] get { return default; }
        [Rva(0x6eb4330)] [Visual] set { }
    }
    public int rendererPriority
    {
        [Rva(0x6eb3990)] [Visual] get { return default; }
        [Rva(0x6eb42f0)] [Visual] set { }
    }
    public UnityEngine.Experimental.Rendering.RayTracingMode rayTracingMode
    {
        [Rva(0x6eb3830)] [Visual] get { return default; }
        [Rva(0x6eb4180)] [Visual] set { }
    }
    public string sortingLayerName
    {
        [Rva(0x6eb3b10)] [Visual] get { return default; }
        [Rva(0x6eb4470)] [Visual] set { }
    }
    public int sortingLayerID
    {
        [Rva(0x6eb3ad0)] [Visual] get { return default; }
        [Rva(0x6eb4430)] [Visual] set { }
    }
    public int sortingOrder
    {
        [Rva(0x6eb3b50)] [Visual] get { return default; }
        [Rva(0x6eb44c0)] [Visual] set { }
    }
    public int sortingGroupID
    {
        [Rva(0x6eb3a50)] [Visual] get { return default; }
        [Rva(0x6eb43b0)] [Visual] set { }
    }
    public int sortingGroupOrder
    {
        [Rva(0x6eb3a90)] [Visual] get { return default; }
        [Rva(0x6eb43f0)] [Visual] set { }
    }
    public bool allowOcclusionWhenDynamic
    {
        [Rva(0x6eb32c0)] [Visual] get { return default; }
        [Rva(0x6eb3d00)] [Visual] set { }
    }
    public Transform staticBatchRootTransform
    {
        [Rva(0x6eb3bd0)] [Visual] get { return default; }
        [Rva(0x6eb4500)] [Visual] set { }
    }
    public int staticBatchIndex
    {
        [Rva(0x6eb3b90)] [Visual] get { return default; }
    }
    public bool isPartOfStaticBatch
    {
        [Rva(0x6eb3470)] [Visual] get { return default; }
    }
    public Matrix4x4 worldToLocalMatrix
    {
        [Rva(0x6eb3ca0)] [Visual] get { return default; }
    }
    public Matrix4x4 localToWorldMatrix
    {
        [Rva(0x6eb3710)] [Visual] get { return default; }
    }
    public GameObject lightProbeProxyVolumeOverride
    {
        [Rva(0x6eb34f0)] [Visual] get { return default; }
        [Rva(0x6eb3ee0)] [Visual] set { }
    }
    public Transform probeAnchor
    {
        [Rva(0x6eb37f0)] [Visual] get { return default; }
        [Rva(0x6eb4130)] [Visual] set { }
    }
    public int lightmapIndex
    {
        [Rva(0x6eb3570)] [Visual] get { return default; }
        [Rva(0x6eb3f70)] [Visual] set { }
    }
    public int realtimeLightmapIndex
    {
        [Rva(0x6eb3870)] [Visual] get { return default; }
        [Rva(0x6eb41c0)] [Visual] set { }
    }
    public Vector4 lightmapScaleOffset
    {
        [Rva(0x6eb35b0)] [Visual] get { return default; }
        [Rva(0x6eb3fc0)] [Visual] set { }
    }
    public Vector4 realtimeLightmapScaleOffset
    {
        [Rva(0x6eb38b0)] [Visual] get { return default; }
        [Rva(0x6eb4210)] [Visual] set { }
    }
    public Material[] materials
    {
        [Rva(0x6eb2a30)] [Visual] get { return default; }
        [Rva(0x6eb3130)] [Visual] set { }
    }
    public Material material
    {
        [Rva(0x6eb2ab0)] [Visual] get { return default; }
        [Rva(0x6eb3180)] [Visual] set { }
    }
    public Material sharedMaterial
    {
        [Rva(0x6eb2d00)] [Visual] get { return default; }
        [Rva(0x6eb3180)] [Visual] set { }
    }
    public Material[] sharedMaterials
    {
        [Rva(0x6eb2cc0)] [Visual] get { return default; }
        [Rva(0x6eb3130)] [Visual] set { }
    }
    [Rva(0x6eb2f50)] [Visual] public void ResetBounds() { }
    [Rva(0x6eb2f90)] [Visual] public void ResetLocalBounds() { }
    [Rva(0x6eb3270)] [Visual] public void SetStaticLightmapST(Vector4 st) { }
    [Rva(0x6eb2ab0)] [Visual] public Material GetMaterial() { return default; }
    [Rva(0x6eb2d00)] [Visual] public Material GetSharedMaterial() { return default; }
    [Rva(0x6eb3180)] [Visual] public void SetMaterial(Material m) { }
    [Rva(0x6eb2a30)] [Visual] public Material[] GetMaterialArray() { return default; }
    [Rva(0x6eb2810)] [Visual] public void CopyMaterialArray(Material[] m) { }
    [Rva(0x6eb2860)] [Visual] public void CopySharedMaterialArray(Material[] m) { }
    [Rva(0x6eb3130)] [Visual] public void SetMaterialArray(Material[] m) { }
    [Rva(0x6eb2f00)] [Visual] public void Internal_SetPropertyBlock(MaterialPropertyBlock properties) { }
    [Rva(0x6eb2c70)] [Visual] public void Internal_GetPropertyBlock(MaterialPropertyBlock dest) { }
    [Rva(0x6eb2ea0)] [Visual] public void Internal_SetPropertyBlockMaterialIndex(MaterialPropertyBlock properties, int materialIndex) { }
    [Rva(0x6eb2c10)] [Visual] public void Internal_GetPropertyBlockMaterialIndex(MaterialPropertyBlock dest, int materialIndex) { }
    [Rva(0x6eb2e60)] [Visual] public bool HasPropertyBlock() { return default; }
    [Rva(0x6eb2f00)] [Visual] public void SetPropertyBlock(MaterialPropertyBlock properties) { }
    [Rva(0x6eb2ea0)] [Visual] public void SetPropertyBlock(MaterialPropertyBlock properties, int materialIndex) { }
    [Rva(0x6eb2c70)] [Visual] public void GetPropertyBlock(MaterialPropertyBlock properties) { }
    [Rva(0x6eb2c10)] [Visual] public void GetPropertyBlock(MaterialPropertyBlock properties, int materialIndex) { }
    [Rva(0x6eb28b0)] [Visual] public void GetClosestReflectionProbesInternal(object result) { }
    [Rva(0x6eb2900)] [Visual] public bool GetIsStaticShadowCaster() { return default; }
    [Rva(0x6eb2fd0)] [Visual] public void SetIsStaticShadowCaster(bool value) { }
    [Rva(0x6eb31d0)] [Visual] public void SetStaticBatchInfo(int firstSubMesh, int subMeshCount) { }
    [Rva(0x6eb2940)] [Visual] public int GetLightmapIndex(UnityEngineInternal.LightmapType lt) { return default; }
    [Rva(0x6eb3020)] [Visual] public void SetLightmapIndex(int index, UnityEngineInternal.LightmapType lt) { }
    [Rva(0x6eb29d0)] [Visual] public Vector4 GetLightmapST(UnityEngineInternal.LightmapType lt) { return default; }
    [Rva(0x6eb30d0)] [Visual] public void SetLightmapST(Vector4 st, UnityEngineInternal.LightmapType lt) { }
    [Rva(0x6eb2a70)] [Visual] public int GetMaterialCount() { return default; }
    [Rva(0x6eb2cc0)] [Visual] public Material[] GetSharedMaterialArray() { return default; }
    [Rva(0x6eb2af0)] [Visual] public void GetMaterials(List<Material> m) { }
    [Rva(0x6eb2d40)] [Visual] public void GetSharedMaterials(List<Material> m) { }
    [Rva(0x6eb28b0)] [Visual] public void GetClosestReflectionProbes(List<UnityEngine.Rendering.ReflectionProbeBlendInfo> result) { }
    [Rva(0x52c1c0)] [Visual] public Renderer() { }
}
