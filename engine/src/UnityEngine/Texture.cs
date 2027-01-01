using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Texture : Object
{
    public static int GenerateAllMips;

    public virtual UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat
    {
        [Rva(0x6eba870)] [Visual] get { return default; }
    }
    public virtual int width
    {
        [Rva(0x6eba2b0)] [Visual] get { return default; }
        [Rva(0x6ebac10)] [Visual] set { }
    }
    public virtual int height
    {
        [Rva(0x6eba270)] [Visual] get { return default; }
        [Rva(0x6ebab70)] [Visual] set { }
    }
    public virtual UnityEngine.Rendering.TextureDimension dimension
    {
        [Rva(0x6eba2f0)] [Visual] get { return default; }
        [Rva(0x6ebaae0)] [Visual] set { }
    }
    public virtual bool isReadable
    {
        [Rva(0x6eba8c0)] [Visual] get { return default; }
    }
    public TextureWrapMode wrapMode
    {
        [Rva(0x6ebaa60)] [Visual] get { return default; }
        [Rva(0x6ebad20)] [Visual] set { }
    }
    public TextureWrapMode wrapModeU
    {
        [Rva(0x6eba9a0)] [Visual] get { return default; }
        [Rva(0x6ebac60)] [Visual] set { }
    }
    public TextureWrapMode wrapModeV
    {
        [Rva(0x6eba9e0)] [Visual] get { return default; }
        [Rva(0x6ebaca0)] [Visual] set { }
    }
    public TextureWrapMode wrapModeW
    {
        [Rva(0x6ebaa20)] [Visual] get { return default; }
        [Rva(0x6ebace0)] [Visual] set { }
    }
    public FilterMode filterMode
    {
        [Rva(0x6eba830)] [Visual] get { return default; }
        [Rva(0x6ebab30)] [Visual] set { }
    }
    public int anisoLevel
    {
        [Rva(0x6eba7f0)] [Visual] get { return default; }
        [Rva(0x6ebaaa0)] [Visual] set { }
    }
    public float mipMapBias
    {
        [Rva(0x6ebabc0)] [Visual] set { }
    }
    public Vector2 texelSize
    {
        [Rva(0x6eba950)] [Visual] get { return default; }
    }
    public ColorSpace activeTextureColorSpace
    {
        [Rva(0x6eba7b0)] [Visual] get { return default; }
    }
    [Rva(0x6eba760)] [Visual] public Texture() { }
    [Rva(0x6eba2b0)] [Visual] public int GetDataWidth() { return default; }
    [Rva(0x6eba270)] [Visual] public int GetDataHeight() { return default; }
    [Rva(0x6eba2f0)] [Visual] public UnityEngine.Rendering.TextureDimension GetDimension() { return default; }
    [Rva(0x6eba390)] [Visual] public int Internal_GetActiveTextureColorSpace() { return default; }
    [Rva(0x6eba380)] [Visual] public TextureColorSpace GetTextureColorSpace(bool linear) { return default; }
    [Rva(0x6eba330)] [Visual] public TextureColorSpace GetTextureColorSpace(UnityEngine.Experimental.Rendering.GraphicsFormat format) { return default; }
    [Rva(0x6eba580)] [Visual] public bool ValidateFormat(TextureFormat format) { return default; }
    [Rva(0x6eba3d0)] [Visual] public bool ValidateFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.FormatUsage usage) { return default; }
    [Rva(0x6eba1e0)] [Visual] public UnityException CreateNonReadableException(Texture t) { return default; }
    [Rva(0x6eba170)] [Visual] public UnityException CreateNativeArrayLengthOverflowException() { return default; }
    static Texture() { } // .cctor 0x6eba720: static data is imported from original memory
}
