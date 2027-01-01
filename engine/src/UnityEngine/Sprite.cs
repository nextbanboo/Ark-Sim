using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Sprite : Object
{
    public Bounds bounds
    {
        [Rva(0x6ee1e20)] [Visual] get { return default; }
    }
    public Rect rect
    {
        [Rva(0x6ee1ff0)] [Visual] get { return default; }
    }
    public Vector4 border
    {
        [Rva(0x6ee1d80)] [Visual] get { return default; }
    }
    public Texture2D texture
    {
        [Rva(0x6ee21f0)] [Visual] get { return default; }
    }
    public float pixelsPerUnit
    {
        [Rva(0x6ee1f60)] [Visual] get { return default; }
    }
    public Texture2D associatedAlphaSplitTexture
    {
        [Rva(0x6ee1cf0)] [Visual] get { return default; }
    }
    public Vector2 pivot
    {
        [Rva(0x6ee1f10)] [Visual] get { return default; }
    }
    public bool packed
    {
        [Rva(0x6ee1e80)] [Visual] get { return default; }
    }
    public SpritePackingMode packingMode
    {
        [Rva(0x6ee1a40)] [Visual] get { return default; }
    }
    public SpritePackingRotation packingRotation
    {
        [Rva(0x6ee1a80)] [Visual] get { return default; }
    }
    public Rect textureRect
    {
        [Rva(0x6ee2120)] [Visual] get { return default; }
    }
    public Vector2 textureRectOffset
    {
        [Rva(0x6ee2040)] [Visual] get { return default; }
    }
    public Vector2[] vertices
    {
        [Rva(0x6ee22b0)] [Visual] get { return default; }
    }
    public ushort[] triangles
    {
        [Rva(0x6ee2230)] [Visual] get { return default; }
    }
    public Vector2[] uv
    {
        [Rva(0x6ee2270)] [Visual] get { return default; }
    }
    [Rva(0x6ee1ca0)] [Visual] public Sprite() { }
    [Rva(0x6ee1a40)] [Visual] public int GetPackingMode() { return default; }
    [Rva(0x6ee1a80)] [Visual] public int GetPackingRotation() { return default; }
    [Rva(0x6ee1a00)] [Visual] public int GetPacked() { return default; }
    [Rva(0x6ee1c50)] [Visual] public Rect GetTextureRect() { return default; }
    [Rva(0x6ee1bb0)] [Visual] public Vector2 GetTextureRectOffset() { return default; }
    [Rva(0x6ee1910)] [Visual] public Vector4 GetInnerUVs() { return default; }
    [Rva(0x6ee19b0)] [Visual] public Vector4 GetOuterUVs() { return default; }
    [Rva(0x6ee1b10)] [Visual] public Vector4 GetPadding() { return default; }
    [Rva(0x6ee0fb0)] [Visual] public static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape) { return default; }
    [Rva(0x6ee12e0)] [Visual] public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape) { return default; }
    [Rva(0x6ee1040)] [Visual] public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border) { return default; }
    [Rva(0x6ee10a0)] [Visual] public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType) { return default; }
    [Rva(0x6ee17f0)] [Visual] public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude) { return default; }
    [Rva(0x6ee1220)] [Visual] public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit) { return default; }
    [Rva(0x6ee1170)] [Visual] public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot) { return default; }
}
