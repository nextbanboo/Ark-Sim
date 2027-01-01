using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Texture2D : Texture
{
    public const int streamingMipmapsPriorityMin = -128;
    public const int streamingMipmapsPriorityMax = 127;

    public TextureFormat format
    {
        [Rva(0x6eb90d0)] [Visual] get { return default; }
    }
    public static Texture2D whiteTexture
    {
        [Rva(0x6eb9150)] [Visual] get { return default; }
    }
    public static Texture2D blackTexture
    {
        [Rva(0x6eb90a0)] [Visual] get { return default; }
    }
    public override bool isReadable
    {
        [Rva(0x6eb9110)] [Visual] get { return default; }
    }
    [Rva(0x6eb79a0)] [Visual] public static bool Internal_CreateImpl(Texture2D mono, int w, int h, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, TextureColorSpace colorSpace, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, nint nativeTex) { return default; }
    [Rva(0x6eb7a00)] [Visual] public static void Internal_Create(Texture2D mono, int w, int h, int mipCount, UnityEngine.Experimental.Rendering.GraphicsFormat format, TextureColorSpace colorSpace, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, nint nativeTex) { }
    [Rva(0x6eb7100)] [Visual] public void ApplyImpl(bool updateMipmaps, bool makeNoLongerReadable) { }
    [Rva(0x6eb8000)] [Visual] public bool ReinitializeImpl(int width, int height) { return default; }
    [Rva(0x6eb8310)] [Visual] public void SetPixelImpl(int image, int mip, int x, int y, Color color) { }
    [Rva(0x6eb74c0)] [Visual] public Color GetPixelImpl(int image, int mip, int x, int y) { return default; }
    [Rva(0x6eb7300)] [Visual] public Color GetPixelBilinearImpl(int image, int mip, float u, float v) { return default; }
    [Rva(0x6eb8050)] [Visual] public bool ReinitializeWithFormatImpl(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, bool hasMipMap) { return default; }
    [Rva(0x6eb7df0)] [Visual] public void ReadPixelsImpl(Rect source, int destX, int destY, bool recalculateMipMaps) { }
    [Rva(0x6eb84b0)] [Visual] public void SetPixelsImpl(int x, int y, int w, int h, Color[] pixel, int miplevel, int frame) { }
    [Rva(0x6eb7ae0)] [Visual] public bool LoadRawTextureDataImpl(nint data, ulong size) { return default; }
    [Rva(0x6eb7960)] [Visual] public nint GetWritableImageData(int frame) { return default; }
    [Rva(0x6eb7920)] [Visual] public ulong GetRawImageDataSize() { return default; }
    [Rva(0x6eb8250)] [Visual] public void SetAllPixels32(Color32[] colors, int miplevel) { }
    [Rva(0x6eb78c0)] [Visual] public Color[] GetPixels(int x, int y, int blockWidth, int blockHeight, int miplevel) { return default; }
    [Rva(0x6eb76a0)] [Visual] public Color[] GetPixels(int x, int y, int blockWidth, int blockHeight) { return default; }
    [Rva(0x6eb7620)] [Visual] public Color32[] GetPixels32(int miplevel) { return default; }
    [Rva(0x6eb7660)] [Visual] public Color32[] GetPixels32() { return default; }
    [Rva(0x6eb7d10)] [Visual] public Rect[] PackTextures(Texture2D[] textures, int padding, int maximumAtlasSize, bool makeNoLongerReadable) { return default; }
    [Rva(0x6eb7ca0)] [Visual] public Rect[] PackTextures(Texture2D[] textures, int padding, int maximumAtlasSize) { return default; }
    [Rva(0x6eb8880)] [Visual] public bool ValidateFormat(TextureFormat format, int width, int height) { return default; }
    [Rva(0x6eb8740)] [Visual] public bool ValidateFormat(UnityEngine.Experimental.Rendering.GraphicsFormat format, int width, int height) { return default; }
    [Rva(0x6eb8970)] [Visual] public Texture2D(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags, int mipCount, nint nativeTex) { }
    [Rva(0x6eb8f70)] [Visual] public Texture2D(int width, int height, UnityEngine.Experimental.Rendering.DefaultFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags) { }
    [Rva(0x6eb8e00)] [Visual] public Texture2D(int width, int height, UnityEngine.Experimental.Rendering.GraphicsFormat format, UnityEngine.Experimental.Rendering.TextureCreationFlags flags) { }
    [Rva(0x6eb8bb0)] [Visual] public Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear, nint nativeTex) { }
    [Rva(0x6eb8f40)] [Visual] public Texture2D(int width, int height, TextureFormat textureFormat, int mipCount, bool linear) { }
    [Rva(0x6eb9020)] [Visual] public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain, bool linear) { }
    [Rva(0x6eb9060)] [Visual] public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain) { }
    [Rva(0x6eb8ea0)] [Visual] public Texture2D(int width, int height) { }
    [Rva(0x6eb8390)] [Visual] public void SetPixel(int x, int y, Color color) { }
    [Rva(0x6eb8510)] [Visual] public void SetPixels(int x, int y, int blockWidth, int blockHeight, Color[] colors, int miplevel) { }
    [Rva(0x6eb8670)] [Visual] public void SetPixels(Color[] colors, int miplevel) { }
    [Rva(0x6eb85d0)] [Visual] public void SetPixels(Color[] colors) { }
    [Rva(0x6eb7540)] [Visual] public Color GetPixel(int x, int y) { return default; }
    [Rva(0x6eb7380)] [Visual] public Color GetPixelBilinear(float u, float v) { return default; }
    [Rva(0x6eb7b40)] [Visual] public void LoadRawTextureData(nint data, int size) { }
    [Visual] public Unity.Collections.NativeArray<T> GetRawTextureData<T>() where T : struct { return default; }
    [Rva(0x6eb7160)] [Visual] public void Apply(bool updateMipmaps, bool makeNoLongerReadable) { }
    [Rva(0x6eb7210)] [Visual] public void Apply() { }
    [Rva(0x6eb80c0)] [Visual] public bool Reinitialize(int width, int height) { return default; }
    [Rva(0x6eb8170)] [Visual] public bool Reinitialize(int width, int height, TextureFormat format, bool hasMipMap) { return default; }
    [Rva(0x6eb7f30)] [Visual] public void ReadPixels(Rect source, int destX, int destY, bool recalculateMipMaps) { }
    [Rva(0x6eb7e60)] [Visual] public void ReadPixels(Rect source, int destX, int destY) { }
    [Rva(0x6eb8250)] [Visual] public void SetPixels32(Color32[] colors, int miplevel) { }
    [Rva(0x6eb8460)] [Visual] public void SetPixels32(Color32[] colors) { }
    [Rva(0x6eb7710)] [Visual] public Color[] GetPixels(int miplevel) { return default; }
    [Rva(0x6eb77f0)] [Visual] public Color[] GetPixels() { return default; }
    protected Texture2D() { } // Placeholder: for subclasses and for loading snapshots
}
