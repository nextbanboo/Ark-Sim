using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class LegacyRandom : System.Random
{
    public const int MBIG = 2147483647;
    public const int MSEED = 161803398;
    public const int MZ = 0;
    public int inext;
    public int inextp;
    public int[] SeedArray;

    [Rva(0x6861880)] public LegacyRandom() { throw new NoImpl(0x6861880); }
    [Rva(0x6861660)] public LegacyRandom(int Seed) { throw new NoImpl(0x6861660); }
    [Rva(0x643ca30)] protected override double Sample() { if(++inext>=56) inext=1; if(++inextp>=56) inextp=1; int x=unchecked(SeedArray[inext]-SeedArray[inextp]); if(x<0) x=unchecked(x+MBIG); SeedArray[inext]=x; return (double)x*4.656612875245797e-10d; }
    [Rva(0x643c9e0)] public override int Next() { throw new NoImpl(0x643c9e0); }
    [Rva(0x68615b0)] public override int Next(int maxValue) { throw new NoImpl(0x68615b0); }
    [Rva(0x68614b0)] public override int Next(int minValue, int maxValue) { if (minValue > maxValue) throw new ArgumentOutOfRangeException("Min value is greater than max value."); uint range = unchecked((uint)(maxValue - minValue)); if (range <= 1U) return minValue; double scaled = Sample() * (double)range; return unchecked(minValue + (scaled < 0d ? (int)scaled : (int)(long)scaled)); }
    [Rva(0x68613b0)] public override void NextBytes(byte[] buffer) { throw new NoImpl(0x68613b0); }
    [Rva(0x58a8dd0)] public override double NextDouble() { return Sample(); }
}
