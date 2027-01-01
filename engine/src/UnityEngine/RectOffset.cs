using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class RectOffset : IFormattable
{
    public nint m_Ptr;
    public object m_SourceStyle;

    public int left
    {
        [Rva(0x6eacca0)] [Visual] get { return default; }
        [Rva(0x6eacde0)] [Visual] set { }
    }
    public int right
    {
        [Rva(0x6eacce0)] [Visual] get { return default; }
        [Rva(0x6eace20)] [Visual] set { }
    }
    public int top
    {
        [Rva(0x6eacd20)] [Visual] get { return default; }
        [Rva(0x6eace60)] [Visual] set { }
    }
    public int bottom
    {
        [Rva(0x6eacc20)] [Visual] get { return default; }
        [Rva(0x6eacda0)] [Visual] set { }
    }
    public int horizontal
    {
        [Rva(0x6eacc60)] [Visual] get { return default; }
    }
    public int vertical
    {
        [Rva(0x6eacd60)] [Visual] get { return default; }
    }
    [Rva(0x6eacbe0)] [Visual] public RectOffset() { }
    [Rva(0x6eaca90)] [Visual] public RectOffset(object sourceStyle, nint source) { }
    [Rva(0x6eacae0)] [Visual] public RectOffset(int left, int right, int top, int bottom) { }
    [Rva(0x6eac7a0)] [Visual] public override string ToString() { return default; }
    [Rva(0x6eac7b0)] [Visual] public string ToString(string format, IFormatProvider formatProvider) { return default; }
    [Rva(0x6eac560)] [Visual] public void Destroy() { }
    [Rva(0x6eac670)] [Visual] public static nint InternalCreate() { return default; }
    [Rva(0x6eac6a0)] [Visual] public static void InternalDestroy(nint ptr) { }
    [Rva(0x6eac740)] [Visual] public Rect Remove(Rect rect) { return default; }
}
