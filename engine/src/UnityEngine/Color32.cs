using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)]
public partial struct Color32 : IFormattable
{
    [System.Runtime.InteropServices.FieldOffset(0)] public int rgba;
    [System.Runtime.InteropServices.FieldOffset(0)] public byte r;
    [System.Runtime.InteropServices.FieldOffset(1)] public byte g;
    [System.Runtime.InteropServices.FieldOffset(2)] public byte b;
    [System.Runtime.InteropServices.FieldOffset(3)] public byte a;

    [Rva(0x6cd0780)] public Color32(byte r, byte g, byte b, byte a) : this() { this.r=r; this.g=g; this.b=b; this.a=a; }
    [Rva(0x13a0030)] public static implicit operator Color32(Color c) { float r=c.r,g=c.g,b=c.b,a=c.a; r=r<0f?0f:r>1f?1f:r; g=g<0f?0f:g>1f?1f:g; b=b<0f?0f:b>1f?1f:b; a=a<0f?0f:a>1f?1f:a; return new Color32(unchecked((byte)(int)MathF.Round(r*255f,MidpointRounding.ToEven)),unchecked((byte)(int)MathF.Round(g*255f,MidpointRounding.ToEven)),unchecked((byte)(int)MathF.Round(b*255f,MidpointRounding.ToEven)),unchecked((byte)(int)MathF.Round(a*255f,MidpointRounding.ToEven))); }
    [Rva(0x6ebc720)] public static implicit operator Color(Color32 c) { return new Color(c.r/255f,c.g/255f,c.b/255f,c.a/255f); }
    [Rva(0x139ff20)] public static Color32 Lerp(Color32 a, Color32 b, float t) { if(t<0f)t=0f; else if(t>1f)t=1f; return new Color32(unchecked((byte)(int)(a.r+(b.r-a.r)*t)),unchecked((byte)(int)(a.g+(b.g-a.g)*t)),unchecked((byte)(int)(a.b+(b.b-a.b)*t)),unchecked((byte)(int)(a.a+(b.a-a.a)*t))); }
    [Rva(0x6ebc710)] public override string ToString() { return ToString(null,null); }
    [Rva(0x6ebc4c0)] public string ToString(string format, IFormatProvider formatProvider) { formatProvider ??= System.Globalization.CultureInfo.InvariantCulture.NumberFormat; return string.Format("RGBA({0}, {1}, {2}, {3})",r.ToString(format,formatProvider),g.ToString(format,formatProvider),b.ToString(format,formatProvider),a.ToString(format,formatProvider)); }
}
