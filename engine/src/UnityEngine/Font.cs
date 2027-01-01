using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Font : Object
{
    public static Action<Font> textureRebuilt;
    public FontTextureRebuildCallback m_FontTextureRebuildCallback;

    public Material material
    {
        [Rva(0x6f78bd0)] [Visual] get { return default; }
    }
    public bool dynamic
    {
        [Rva(0x6f78b50)] [Visual] get { return default; }
    }
    public int fontSize
    {
        [Rva(0x6f78b90)] [Visual] get { return default; }
    }
    [Rva(0x6f78a00)] [Visual] public Font() { }
    [Rva(0x6f78980)] [Visual] public static void InvokeTextureRebuilt_Internal(Font font) { }
    [Rva(0x6f788a0)] [Visual] public bool HasCharacter(char c) { return default; }
    [Rva(0x6f788f0)] [Visual] public bool HasCharacter(int c) { return default; }
    [Rva(0x6f78930)] [Visual] public static void Internal_CreateFont(Font self, string name) { }

    public delegate void FontTextureRebuildCallback();
}
