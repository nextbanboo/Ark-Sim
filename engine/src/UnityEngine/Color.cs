using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct Color : IEquatable<Color>, IFormattable
{
    public float r;
    public float g;
    public float b;
    public float a;

    public static Color red
    {
        [Rva(0x6ebdcd0)] get { return new Color(1f,0f,0f,1f); }
    }
    public static Color green
    {
        [Rva(0x6ebdba0)] get { return new Color(0f,1f,0f,1f); }
    }
    public static Color blue
    {
        [Rva(0x6ebda30)] get { return new Color(0f,0f,1f,1f); }
    }
    public static Color white
    {
        [Rva(0x43be840)] get { return new Color(1f,1f,1f,1f); }
    }
    public static Color black
    {
        [Rva(0x6ebda20)] get { return new Color(0f,0f,0f,1f); }
    }
    public static Color yellow
    {
        [Rva(0x6ebdce0)] get { return new Color(1f,0.9215686321258545f,0.01568627543747425f,1f); }
    }
    public static Color cyan
    {
        [Rva(0x6ebda50)] get { return new Color(0f,1f,1f,1f); }
    }
    public static Color magenta
    {
        [Rva(0x6ebdca0)] get { return new Color(1f,0f,1f,1f); }
    }
    public static Color gray
    {
        [Rva(0x6ebdb50)] get { return new Color(0.5f,0.5f,0.5f,1f); }
    }
    public static Color grey
    {
        [Rva(0x6ebdb50)] get { return new Color(0.5f,0.5f,0.5f,1f); }
    }
    public static Color clear
    {
        [Rva(0x6ebda40)] get { return default; }
    }
    public float grayscale
    {
        [Rva(0x6ebdb60)] get { return (g*0.587f+r*0.299f)+b*0.114f; }
    }
    public Color linear
    {
        [Rva(0x6ebdbb0)] get { Color c=this;for(int i=0;i<3;i++){float v=c[i]; c[i]=v<=0.04045f?v/12.92f:v<1f?MathF.Pow((v+0.055f)/1.055f,2.4f):v==1f?1f:MathF.Pow(v,2.2f);}return c; }
    }
    public Color gamma
    {
        [Rva(0x6ebda60)] get { Color c=this;for(int i=0;i<3;i++){float v=c[i]; c[i]=v<=0f?0f:v<=0.0031308f?12.92f*v:v<1f?1.055f*MathF.Pow(v,0.4166666865348816f)-0.055f:v==1f?1f:MathF.Pow(v,0.4545454680919647f);}return c; }
    }
    public float maxColorComponent
    {
        [Rva(0x6ebdcb0)] get { float x=r>g?r:g;return x>b?x:b; }
    }
    public float this[int index]
    {
        [Rva(0x12334a0)] get { return index switch {0=>r,1=>g,2=>b,3=>a,_=>throw new IndexOutOfRangeException("Invalid Color index("+index+")!")}; }
        [Rva(0x6ebdfd0)] set { switch(index){case 0:r=value;break;case 1:g=value;break;case 2:b=value;break;case 3:a=value;break;default:throw new IndexOutOfRangeException("Invalid Color index("+index+")!");} }
    }
    [Rva(0x6d2fb90)] public Color(float r, float g, float b, float a) : this() { this.r=r;this.g=g;this.b=b;this.a=a; }
    [Rva(0x6ebda00)] public Color(float r, float g, float b) : this() { this.r=r;this.g=g;this.b=b;a=1f; }
    [Rva(0x6ebd770)] public override string ToString() { return ToString(null,null); }
    [Rva(0x6ebd9f0)] public string ToString(string format) { return ToString(format,null); }
    [Rva(0x6ebd780)] public string ToString(string format, IFormatProvider formatProvider) { if(string.IsNullOrEmpty(format))format="F3"; formatProvider??=System.Globalization.CultureInfo.InvariantCulture.NumberFormat; return string.Format("RGBA({0}, {1}, {2}, {3})", r.ToString(format,formatProvider),g.ToString(format,formatProvider),b.ToString(format,formatProvider),a.ToString(format,formatProvider)); }
    [Rva(0x12333f0)] public override int GetHashCode() { return ((Vector4)this).GetHashCode(); }
    [Rva(0x6ebd010)] public override bool Equals(object other) { return other is Color c && Equals(c); }
    [Rva(0x6ebd110)] public bool Equals(Color other) { return r.Equals(other.r) && g.Equals(other.g) && b.Equals(other.b) && a.Equals(other.a); }
    [Rva(0x6ebdcf0)] public static Color operator +(Color a, Color b) { return new Color(a.r+b.r,a.g+b.g,a.b+b.b,a.a+b.a); }
    [Rva(0x6ebdf70)] public static Color operator -(Color a, Color b) { return new Color(a.r-b.r,a.g-b.g,a.b-b.b,a.a-b.a); }
    [Rva(0x6ebdf10)] public static Color operator *(Color a, Color b) { return new Color(a.r*b.r,a.g*b.g,a.b*b.b,a.a*b.a); }
    [Rva(0x6ebde70)] public static Color operator *(Color a, float b) { return new Color(b*a.r,b*a.g,b*a.b,b*a.a); }
    [Rva(0x6ebdec0)] public static Color operator *(float b, Color a) { return new Color(b*a.r,b*a.g,b*a.b,b*a.a); }
    [Rva(0x6ebdd50)] public static Color operator /(Color a, float b) { return new Color(a.r/b,a.g/b,a.b/b,a.a/b); }
    [Rva(0x6ebdd70)] public static bool operator ==(Color lhs, Color rhs) { return (Vector4)lhs == (Vector4)rhs; }
    [Rva(0x6ebde00)] public static bool operator !=(Color lhs, Color rhs) { return !((Vector4)lhs == (Vector4)rhs); }
    [Rva(0x6ebd4f0)] public static Color Lerp(Color a, Color b, float t) { if(t<0f)t=0f;else if(t>1f)t=1f; return LerpUnclamped(a,b,t); }
    [Rva(0x6ebd470)] public static Color LerpUnclamped(Color a, Color b, float t) { return new Color((b.r-a.r)*t+a.r,(b.g-a.g)*t+a.g,(b.b-a.b)*t+a.b,(b.a-a.a)*t+a.a); }
    [Rva(0x6ebd5e0)] public Color RGBMultiplied(float multiplier) { return new Color(multiplier*r,multiplier*g,multiplier*b,a); }
    [Rva(0x6ebcfd0)] public Color AlphaMultiplied(float multiplier) { return new Color(r,g,b,multiplier*a); }
    [Rva(0x6ebd590)] public Color RGBMultiplied(Color multiplier) { return new Color(r*multiplier.r,g*multiplier.g,b*multiplier.b,a); }
    [Rva(0x6ebdde0)] public static implicit operator Vector4(Color c) { return new Vector4(c.r,c.g,c.b,c.a); }
    [Rva(0x6ebdde0)] public static implicit operator Color(Vector4 v) { return new Color(v.x,v.y,v.z,v.w); }
    [Rva(0x6ebd6e0)] public static void RGBToHSV(Color rgbColor, out float H, out float S, out float V) { if(rgbColor.b>rgbColor.g && rgbColor.b>rgbColor.r)RGBToHSVHelper(4f,rgbColor.b,rgbColor.r,rgbColor.g,out H,out S,out V); else if(rgbColor.g>rgbColor.r)RGBToHSVHelper(2f,rgbColor.g,rgbColor.b,rgbColor.r,out H,out S,out V); else RGBToHSVHelper(0f,rgbColor.r,rgbColor.g,rgbColor.b,out H,out S,out V); }
    [Rva(0x6ebd630)] public static void RGBToHSVHelper(float offset, float dominantcolor, float colorone, float colortwo, out float H, out float S, out float V) { V=dominantcolor; if(dominantcolor==0f){S=0f;H=0f;return;} float min=colorone>colortwo?colortwo:colorone;float diff=dominantcolor-min;float h=colorone-colortwo; if(diff==0f){S=0f;}else{S=diff/dominantcolor;h=h/diff;} H=(h+offset)/6f; if(H<0f)H+=1f; }
    [Rva(0x6ebd190)] public static Color HSVToRGB(float H, float S, float V) { return HSVToRGB(H,S,V,true); }
    [Rva(0x6ebd1c0)] public static Color HSVToRGB(float H, float S, float V, bool hdr) { if(S==0f)return new Color(V,V,V,1f); if(V==0f)return new Color(0f,0f,0f,1f); float h=H*6f; int k=(int)MathF.Floor(h); float f=h-k,p=(1f-S)*V,q=(1f-f*S)*V,t=(1f-(1f-f)*S)*V; Color c=new Color(0f,0f,0f,1f); switch(k){case -1:case 5:c=new Color(V,p,q,1f);break;case 6:case 0:c=new Color(V,t,p,1f);break;case 1:c=new Color(q,V,p,1f);break;case 2:c=new Color(p,V,t,1f);break;case 3:c=new Color(p,q,V,1f);break;case 4:c=new Color(t,p,V,1f);break;} if(!hdr){for(int i=0;i<3;i++){float v=c[i];c[i]=v<0f?0f:v>1f?1f:v;}} return c; }
}
