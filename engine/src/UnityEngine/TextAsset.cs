using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class TextAsset : Object
{
    public byte[] bytes
    {
        [Rva(0x6ee4ae0)] [Visual] get { return default; }
    }
    public string text
    {
        [Rva(0x6ee4920)] [Visual] get { return default; }
    }
    public long dataSize
    {
        [Rva(0x6ee4800)] [Visual] get { return default; }
    }
    [Rva(0x6ee4840)] [Visual] public byte[] GetPreviewBytes(int maxByteCount) { return default; }
    [Rva(0x6ee48d0)] [Visual] public static void Internal_CreateInstance(TextAsset self, string text) { }
    [Rva(0x6ee47c0)] [Visual] public nint GetDataPtr() { return default; }
    [Rva(0x6ee4800)] [Visual] public long GetDataSize() { return default; }
    [Rva(0x6ee4920)] [Visual] public override string ToString() { return default; }
    [Rva(0x6ee4960)] [Visual] public TextAsset() { }
    [Rva(0x6ee49d0)] [Visual] public TextAsset(string text) { }
    [Rva(0x6ee4a50)] [Visual] public TextAsset(CreateOptions options, string text) { }
    [Visual] public Unity.Collections.NativeArray<T> GetData<T>() where T : struct { return default; }
    [Rva(0x6ee4880)] [Visual] public string GetPreview(int maxChars) { return default; }
    [Rva(0x6ee4550)] [Visual] public static string DecodeString(byte[] bytes) { return default; }

    public enum CreateOptions
    {
        None = 0,
        CreateNativeObject = 1,
    }
}
