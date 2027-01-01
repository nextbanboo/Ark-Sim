using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class RectTransform : Transform
{
    public static ReapplyDrivenProperties reapplyDrivenProperties;

    public Rect rect
    {
        [Rva(0x6edd490)] [Visual] get { return default; }
    }
    public Vector2 anchorMin
    {
        [Rva(0x6edcf80)] [Visual] get { return default; }
        [Rva(0x6edd720)] [Visual] set { }
    }
    public Vector2 anchorMax
    {
        [Rva(0x6edcee0)] [Visual] get { return default; }
        [Rva(0x6edd690)] [Visual] set { }
    }
    public Vector2 anchoredPosition
    {
        [Rva(0x6edd0d0)] [Visual] get { return default; }
        [Rva(0x6edd890)] [Visual] set { }
    }
    public Vector2 sizeDelta
    {
        [Rva(0x6edd530)] [Visual] get { return default; }
        [Rva(0x6eddf00)] [Visual] set { }
    }
    public Vector2 pivot
    {
        [Rva(0x6edd3f0)] [Visual] get { return default; }
        [Rva(0x6edde70)] [Visual] set { }
    }
    public Vector3 anchoredPosition3D
    {
        [Rva(0x6edcfd0)] [Visual] get { return default; }
        [Rva(0x6edd760)] [Visual] set { }
    }
    public Vector2 offsetMin
    {
        [Rva(0x6edd2c0)] [Visual] get { return default; }
        [Rva(0x6eddbb0)] [Visual] set { }
    }
    public Vector2 offsetMax
    {
        [Rva(0x6edd1a0)] [Visual] get { return default; }
        [Rva(0x6edd960)] [Visual] set { }
    }
    public Object drivenByObject
    {
        [Rva(0x6edd120)] [Visual] get { return default; }
        [Rva(0x6edd8d0)] [Visual] set { }
    }
    public DrivenTransformProperties drivenProperties
    {
        [Rva(0x6edd160)] [Visual] get { return default; }
        [Rva(0x6edd920)] [Visual] set { }
    }
    [Rva(0x6edb900)] [Visual] public void ForceUpdateRectTransforms() { }
    [Rva(0x6edb940)] [Visual] public void GetLocalCorners(Vector3[] fourCornersArray) { }
    [Rva(0x6edc100)] [Visual] public void GetWorldCorners(Vector3[] fourCornersArray) { }
    [Rva(0x6edc480)] [Visual] public void SetInsetAndSizeFromParentEdge(Edge edge, float inset, float size) { }
    [Rva(0x6edc940)] [Visual] public void SetSizeWithCurrentAnchors(Axis axis, float size) { }
    [Rva(0x6edc420)] [Visual] public static void SendReapplyDrivenProperties(RectTransform driven) { }
    [Rva(0x6edbc60)] [Visual] public Rect GetRectInParentSpace() { return default; }
    [Rva(0x6edbad0)] [Visual] public Vector2 GetParentSize() { return default; }
    [Rva(0x6ecce70)] [Visual] public RectTransform() { }

    public enum Edge
    {
        Left = 0,
        Right = 1,
        Top = 2,
        Bottom = 3,
    }

    public enum Axis
    {
        Horizontal = 0,
        Vertical = 1,
    }

    public delegate void ReapplyDrivenProperties(RectTransform driven);
}
