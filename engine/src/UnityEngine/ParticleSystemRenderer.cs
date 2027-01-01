using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class ParticleSystemRenderer : Renderer
{
    public ParticleSystemRenderSpace alignment
    {
        [Rva(0x6f31430)] [Visual] get { return default; }
        [Rva(0x6f31a70)] [Visual] set { }
    }
    public ParticleSystemRenderMode renderMode
    {
        [Rva(0x6f318b0)] [Visual] get { return default; }
        [Rva(0x6f31f90)] [Visual] set { }
    }
    public ParticleSystemMeshDistribution meshDistribution
    {
        [Rva(0x6f31710)] [Visual] get { return default; }
        [Rva(0x6f31d70)] [Visual] set { }
    }
    public ParticleSystemSortMode sortMode
    {
        [Rva(0x6f31970)] [Visual] get { return default; }
        [Rva(0x6f32070)] [Visual] set { }
    }
    public float lengthScale
    {
        [Rva(0x6f31610)] [Visual] get { return default; }
        [Rva(0x6f31c90)] [Visual] set { }
    }
    public float velocityScale
    {
        [Rva(0x6f31a30)] [Visual] get { return default; }
        [Rva(0x6f32150)] [Visual] set { }
    }
    public float cameraVelocityScale
    {
        [Rva(0x6f314b0)] [Visual] get { return default; }
        [Rva(0x6f31b00)] [Visual] set { }
    }
    public float normalDirection
    {
        [Rva(0x6f317d0)] [Visual] get { return default; }
        [Rva(0x6f31e50)] [Visual] set { }
    }
    public float shadowBias
    {
        [Rva(0x6f31930)] [Visual] get { return default; }
        [Rva(0x6f32020)] [Visual] set { }
    }
    public float sortingFudge
    {
        [Rva(0x6f319b0)] [Visual] get { return default; }
        [Rva(0x6f320b0)] [Visual] set { }
    }
    public float minParticleSize
    {
        [Rva(0x6f31790)] [Visual] get { return default; }
        [Rva(0x6f31e00)] [Visual] set { }
    }
    public float maxParticleSize
    {
        [Rva(0x6f31690)] [Visual] get { return default; }
        [Rva(0x6f31d20)] [Visual] set { }
    }
    public Vector3 pivot
    {
        [Rva(0x6f31860)] [Visual] get { return default; }
        [Rva(0x6f31f40)] [Visual] set { }
    }
    public Vector3 flip
    {
        [Rva(0x6f31580)] [Visual] get { return default; }
        [Rva(0x6f31bf0)] [Visual] set { }
    }
    public SpriteMaskInteraction maskInteraction
    {
        [Rva(0x6f31650)] [Visual] get { return default; }
        [Rva(0x6f31ce0)] [Visual] set { }
    }
    public Material trailMaterial
    {
        [Rva(0x6f319f0)] [Visual] get { return default; }
        [Rva(0x6f32100)] [Visual] set { }
    }
    public Material oldTrailMaterial
    {
        [Rva(0x6f31ea0)] [Visual] set { }
    }
    public bool enableGPUInstancing
    {
        [Rva(0x6f314f0)] [Visual] get { return default; }
        [Rva(0x6f31b50)] [Visual] set { }
    }
    public bool allowRoll
    {
        [Rva(0x6f31470)] [Visual] get { return default; }
        [Rva(0x6f31ab0)] [Visual] set { }
    }
    public bool freeformStretching
    {
        [Rva(0x6f315d0)] [Visual] get { return default; }
        [Rva(0x6f31c40)] [Visual] set { }
    }
    public bool rotateWithStretchDirection
    {
        [Rva(0x6f318f0)] [Visual] get { return default; }
        [Rva(0x6f31fd0)] [Visual] set { }
    }
    public Mesh mesh
    {
        [Rva(0x6f31750)] [Visual] get { return default; }
        [Rva(0x6f31db0)] [Visual] set { }
    }
    public int meshCount
    {
        [Rva(0x6f316d0)] [Visual] get { return default; }
    }
    public int activeVertexStreamsCount
    {
        [Rva(0x6f313f0)] [Visual] get { return default; }
    }
    [Rva(0x6f30830)] [Visual] public void EnableVertexStreams(ParticleSystemVertexStreams streams) { }
    [Rva(0x6f30820)] [Visual] public void DisableVertexStreams(ParticleSystemVertexStreams streams) { }
    [Rva(0x6f30640)] [Visual] public bool AreVertexStreamsEnabled(ParticleSystemVertexStreams streams) { return default; }
    [Rva(0x6f30890)] [Visual] public ParticleSystemVertexStreams GetEnabledVertexStreams(ParticleSystemVertexStreams streams) { return default; }
    [Rva(0x6f30bd0)] [Visual] public void Internal_SetVertexStreams(ParticleSystemVertexStreams streams, bool enabled) { }
    [Rva(0x6f30940)] [Visual] public ParticleSystemVertexStreams Internal_GetEnabledVertexStreams(ParticleSystemVertexStreams streams) { return default; }
    [Rva(0x6f308f0)] [Visual] public int GetMeshes(Mesh[] meshes) { return default; }
    [Rva(0x6f31330)] [Visual] public void SetMeshes(Mesh[] meshes, int size) { }
    [Rva(0x6f31390)] [Visual] public void SetMeshes(Mesh[] meshes) { }
    [Rva(0x6f308a0)] [Visual] public int GetMeshWeightings(float[] weightings) { return default; }
    [Rva(0x6f31270)] [Visual] public void SetMeshWeightings(float[] weightings, int size) { }
    [Rva(0x6f312d0)] [Visual] public void SetMeshWeightings(float[] weightings) { }
    [Rva(0x6f306d0)] [Visual] public void BakeMesh(Mesh mesh, bool useTransform) { }
    [Rva(0x6f30660)] [Visual] public void BakeMesh(Mesh mesh, Camera camera, bool useTransform) { }
    [Rva(0x6f30740)] [Visual] public void BakeTrailsMesh(Mesh mesh, bool useTransform) { }
    [Rva(0x6f307b0)] [Visual] public void BakeTrailsMesh(Mesh mesh, Camera camera, bool useTransform) { }
    [Rva(0x6f31220)] [Visual] public void SetActiveVertexStreams(List<ParticleSystemVertexStream> streams) { }
    [Rva(0x6f30840)] [Visual] public void GetActiveVertexStreams(List<ParticleSystemVertexStream> streams) { }
    [Rva(0x8eeaf0)] [Visual] public ParticleSystemRenderer() { }
}
