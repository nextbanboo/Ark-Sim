using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening;

public partial struct Color2
{
    public Color ca;
    public Color cb;

    [Rva(0x44e8450)] public Color2(Color ca, Color cb) : this() { throw new NoImpl(0x44e8450); }
    [Rva(0x44e8460)] public static Color2 operator +(Color2 c1, Color2 c2) { throw new NoImpl(0x44e8460); }
    [Rva(0x44e8640)] public static Color2 operator -(Color2 c1, Color2 c2) { throw new NoImpl(0x44e8640); }
    [Rva(0x44e8570)] public static Color2 operator *(Color2 c1, float f) { throw new NoImpl(0x44e8570); }
}
