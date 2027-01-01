using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public abstract partial class CurveTimeline : Timeline
{
    public const float LINEAR = 0f;
    public const float STEPPED = 1f;
    public const float BEZIER = 2f;
    public const int BEZIER_SIZE = 19;
    public float[] curves;

    public int FrameCount
    {
        [Rva(0x6430440)] get { return curves.Length/BEZIER_SIZE+1; }
    }
    public abstract int PropertyId { get; }
    [Rva(0x6430380)] public CurveTimeline(int frameCount) { if(frameCount<=0) throw new ArgumentOutOfRangeException("frameCount must be > 0: "); curves=new float[unchecked(frameCount*BEZIER_SIZE-BEZIER_SIZE)]; }
    public abstract void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> firedEvents, float alpha, MixBlend blend, MixDirection direction);
    [Rva(0x6430300)] public void SetLinear(int frameIndex) { curves[unchecked(frameIndex*BEZIER_SIZE)]=LINEAR; }
    [Rva(0x6430340)] public void SetStepped(int frameIndex) { curves[unchecked(frameIndex*BEZIER_SIZE)]=STEPPED; }
    [Rva(0x64300d0)] public float GetCurveType(int frameIndex) { int i=unchecked(frameIndex*BEZIER_SIZE); if(i==curves.Length) return LINEAR; float v=curves[i]; return v==LINEAR ? LINEAR : v==STEPPED ? STEPPED : BEZIER; }
    [Rva(0x6430130)] public void SetCurve(int frameIndex, float cx1, float cy1, float cx2, float cy2) { float tx=((-cx1)+(-cx1)+cx2)*0.03f, ty=((-cy1)+(-cy1)+cy2)*0.03f; float dddfx=((cx1-cx2)*3f+1f)*0.006f, dddfy=((cy1-cy2)*3f+1f)*0.006f; float ddfx=(tx+tx)+dddfx, ddfy=(ty+ty)+dddfy; float dfx=(cx1*0.3f+tx)+dddfx*0.16666667f, dfy=(cy1*0.3f+ty)+dddfy*0.16666667f; int i=unchecked(frameIndex*BEZIER_SIZE); curves[i]=BEZIER; float x=dfx,y=dfy; for(int n=i+1,end=n+18;n<end;n+=2) {curves[n]=x; curves[n+1]=y; dfx+=ddfx; dfy+=ddfy; ddfx+=dddfx; ddfy+=dddfy; x+=dfx; y+=dfy;} }
    [Rva(0x642ff10)] public float GetCurvePercent(int frameIndex, float percent) { throw new NoImpl(0x642ff10); }
    protected CurveTimeline() { } // Placeholder: for subclasses and for loading snapshots
}
