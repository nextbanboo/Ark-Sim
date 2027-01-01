using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Light : Behaviour
{
    public int m_BakedIndex;

    public LightType type
    {
        [Rva(0x6ea1ce0)] [Visual] get { return default; }
        [Rva(0x6ea2740)] [Visual] set { }
    }
    public LightShape shape
    {
        [Rva(0x6ea1c60)] [Visual] get { return default; }
        [Rva(0x6ea26b0)] [Visual] set { }
    }
    public float spotAngle
    {
        [Rva(0x6ea1ca0)] [Visual] get { return default; }
        [Rva(0x6ea26f0)] [Visual] set { }
    }
    public float innerSpotAngle
    {
        [Rva(0x6ea17d0)] [Visual] get { return default; }
        [Rva(0x6ea21d0)] [Visual] set { }
    }
    public Color color
    {
        [Rva(0x6ea1640)] [Visual] get { return default; }
        [Rva(0x6ea2050)] [Visual] set { }
    }
    public float colorTemperature
    {
        [Rva(0x6ea15b0)] [Visual] get { return default; }
        [Rva(0x6ea1fb0)] [Visual] set { }
    }
    public bool useColorTemperature
    {
        [Rva(0x6ea1d60)] [Visual] get { return default; }
        [Rva(0x6ea27d0)] [Visual] set { }
    }
    public float intensity
    {
        [Rva(0x6ea1810)] [Visual] get { return default; }
        [Rva(0x6ea2220)] [Visual] set { }
    }
    public float bounceIntensity
    {
        [Rva(0x6ea14d0)] [Visual] get { return default; }
        [Rva(0x6ea1ec0)] [Visual] set { }
    }
    public bool useBoundingSphereOverride
    {
        [Rva(0x6ea1d20)] [Visual] get { return default; }
        [Rva(0x6ea2780)] [Visual] set { }
    }
    public Vector4 boundingSphereOverride
    {
        [Rva(0x6ea1560)] [Visual] get { return default; }
        [Rva(0x6ea1f60)] [Visual] set { }
    }
    public bool useViewFrustumForShadowCasterCull
    {
        [Rva(0x6ea1de0)] [Visual] get { return default; }
        [Rva(0x6ea2870)] [Visual] set { }
    }
    public int shadowCustomResolution
    {
        [Rva(0x6ea1a10)] [Visual] get { return default; }
        [Rva(0x6ea2460)] [Visual] set { }
    }
    public float shadowBias
    {
        [Rva(0x6ea19c0)] [Visual] get { return default; }
        [Rva(0x6ea2410)] [Visual] set { }
    }
    public float shadowNormalBias
    {
        [Rva(0x6ea1b40)] [Visual] get { return default; }
        [Rva(0x6ea2590)] [Visual] set { }
    }
    public float shadowNearPlane
    {
        [Rva(0x6ea1b00)] [Visual] get { return default; }
        [Rva(0x6ea2540)] [Visual] set { }
    }
    public bool useShadowMatrixOverride
    {
        [Rva(0x6ea1da0)] [Visual] get { return default; }
        [Rva(0x6ea2820)] [Visual] set { }
    }
    public Matrix4x4 shadowMatrixOverride
    {
        [Rva(0x6ea1aa0)] [Visual] get { return default; }
        [Rva(0x6ea24f0)] [Visual] set { }
    }
    public float range
    {
        [Rva(0x6ea1900)] [Visual] get { return default; }
        [Rva(0x6ea2340)] [Visual] set { }
    }
    public Flare flare
    {
        [Rva(0x6ea1790)] [Visual] get { return default; }
        [Rva(0x6ea2180)] [Visual] set { }
    }
    public LightBakingOutput bakingOutput
    {
        [Rva(0x6ea1480)] [Visual] get { return default; }
        [Rva(0x6ea1e70)] [Visual] set { }
    }
    public int cullingMask
    {
        [Rva(0x6ea1750)] [Visual] get { return default; }
        [Rva(0x6ea2140)] [Visual] set { }
    }
    public int renderingLayerMask
    {
        [Rva(0x6ea1980)] [Visual] get { return default; }
        [Rva(0x6ea23d0)] [Visual] set { }
    }
    public LightShadowCasterMode lightShadowCasterMode
    {
        [Rva(0x6ea1890)] [Visual] get { return default; }
        [Rva(0x6ea22c0)] [Visual] set { }
    }
    public LightShadows shadows
    {
        [Rva(0x6ea1c20)] [Visual] get { return default; }
        [Rva(0x6ea2670)] [Visual] set { }
    }
    public float shadowStrength
    {
        [Rva(0x6ea1be0)] [Visual] get { return default; }
        [Rva(0x6ea2620)] [Visual] set { }
    }
    public UnityEngine.Rendering.LightShadowResolution shadowResolution
    {
        [Rva(0x6ea1b80)] [Visual] get { return default; }
        [Rva(0x6ea25e0)] [Visual] set { }
    }
    public float shadowSoftness
    {
        [Rva(0x6ea1bd0)] [Visual] get { return default; }
        [Rva(0x527f60)] [Visual] set { }
    }
    public float shadowSoftnessFade
    {
        [Rva(0x6ea1bc0)] [Visual] get { return default; }
        [Rva(0x527f60)] [Visual] set { }
    }
    public float[] layerShadowCullDistances
    {
        [Rva(0x6ea1850)] [Visual] get { return default; }
        [Rva(0x6ea2270)] [Visual] set { }
    }
    public float cookieSize
    {
        [Rva(0x6ea16d0)] [Visual] get { return default; }
        [Rva(0x6ea20a0)] [Visual] set { }
    }
    public Texture cookie
    {
        [Rva(0x6ea1710)] [Visual] get { return default; }
        [Rva(0x6ea20f0)] [Visual] set { }
    }
    public LightRenderMode renderMode
    {
        [Rva(0x6ea1940)] [Visual] get { return default; }
        [Rva(0x6ea2390)] [Visual] set { }
    }
    public int bakedIndex
    {
        [Rva(0x5489d70)] [Visual] get { return default; }
        [Rva(0x52ce50)] [Visual] set { }
    }
    public int commandBufferCount
    {
        [Rva(0x6ea1690)] [Visual] get { return default; }
    }
    public static int pixelLightCount
    {
        [Rva(0x6ea18d0)] [Visual] get { return default; }
        [Rva(0x6ea2300)] [Visual] set { }
    }
    public float shadowConstantBias
    {
        [Rva(0x6ea1a00)] [Visual] get { return default; }
        [Rva(0x527f60)] [Visual] set { }
    }
    public float shadowObjectSizeBias
    {
        [Rva(0x6ea1a00)] [Visual] get { return default; }
        [Rva(0x527f60)] [Visual] set { }
    }
    public bool attenuate
    {
        [Rva(0x4bedfb0)] [Visual] get { return default; }
        [Rva(0x527f60)] [Visual] set { }
    }
    [Rva(0x6ea13f0)] [Visual] public void Reset() { }
    [Rva(0x6ea1240)] [Visual] public void AddCommandBuffer(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer) { }
    [Rva(0x6ea11e0)] [Visual] public void AddCommandBuffer(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ShadowMapPass shadowPassMask) { }
    [Rva(0x6ea1110)] [Visual] public void AddCommandBufferAsync(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ComputeQueueType queueType) { }
    [Rva(0x6ea1180)] [Visual] public void AddCommandBufferAsync(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer, UnityEngine.Rendering.ShadowMapPass shadowPassMask, UnityEngine.Rendering.ComputeQueueType queueType) { }
    [Rva(0x6ea1360)] [Visual] public void RemoveCommandBuffer(UnityEngine.Rendering.LightEvent evt, UnityEngine.Rendering.CommandBuffer buffer) { }
    [Rva(0x6ea13b0)] [Visual] public void RemoveCommandBuffers(UnityEngine.Rendering.LightEvent evt) { }
    [Rva(0x6ea1320)] [Visual] public void RemoveAllCommandBuffers() { }
    [Rva(0x6ea12a0)] [Visual] public UnityEngine.Rendering.CommandBuffer[] GetCommandBuffers(UnityEngine.Rendering.LightEvent evt) { return default; }
    [Rva(0x6ea12e0)] [Visual] public static Light[] GetLights(LightType type, int layer) { return default; }
    [Rva(0x52c1c0)] [Visual] public Light() { }
}
