using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class SkinnedMeshRenderer : Renderer
{
    public SkinQuality quality
    {
        [Rva(0x6eb6040)] [Visual] get { return default; }
        [Rva(0x6eb6260)] [Visual] set { }
    }
    public bool updateWhenOffscreen
    {
        [Rva(0x6eb6140)] [Visual] get { return default; }
        [Rva(0x6eb6390)] [Visual] set { }
    }
    public bool forceMatrixRecalculationPerRender
    {
        [Rva(0x6eb6000)] [Visual] get { return default; }
        [Rva(0x6eb6210)] [Visual] set { }
    }
    public Transform rootBone
    {
        [Rva(0x6eb6080)] [Visual] get { return default; }
        [Rva(0x6eb62a0)] [Visual] set { }
    }
    public Transform[] bones
    {
        [Rva(0x6eb5fc0)] [Visual] get { return default; }
        [Rva(0x6eb61c0)] [Visual] set { }
    }
    public Mesh sharedMesh
    {
        [Rva(0x6eb60c0)] [Visual] get { return default; }
        [Rva(0x6eb62f0)] [Visual] set { }
    }
    public bool skinnedMotionVectors
    {
        [Rva(0x6eb6100)] [Visual] get { return default; }
        [Rva(0x6eb6340)] [Visual] set { }
    }
    public GraphicsBuffer.Target vertexBufferTarget
    {
        [Rva(0x6eb6180)] [Visual] get { return default; }
        [Rva(0x6eb63e0)] [Visual] set { }
    }
    [Rva(0x6eb5d30)] [Visual] public float GetBlendShapeWeight(int index) { return default; }
    [Rva(0x6eb5f70)] [Visual] public void SetBlendShapeWeight(int index, float value) { }
    [Rva(0x6eb5c80)] [Visual] public void BakeMesh(Mesh mesh) { }
    [Rva(0x6eb5cd0)] [Visual] public void BakeMesh(Mesh mesh, bool useScale) { }
    [Rva(0x6eb5eb0)] [Visual] public GraphicsBuffer GetVertexBuffer() { return default; }
    [Rva(0x6eb5db0)] [Visual] public GraphicsBuffer GetPreviousVertexBuffer() { return default; }
    [Rva(0x6eb5e70)] [Visual] public GraphicsBuffer GetVertexBufferImpl() { return default; }
    [Rva(0x6eb5d70)] [Visual] public GraphicsBuffer GetPreviousVertexBufferImpl() { return default; }
    [Rva(0x52c1c0)] [Visual] public SkinnedMeshRenderer() { }
}
