using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore;

public partial struct ControlPoint
{
    public Vector3 a;
    public Vector3 b;

    [Rva(0x450ebc0)] public ControlPoint(Vector3 a, Vector3 b) : this() { throw new NoImpl(0x450ebc0); }
    [Rva(0x450ebe0)] public static ControlPoint operator +(ControlPoint cp, Vector3 v) { throw new NoImpl(0x450ebe0); }
    [Rva(0x450eaa0)] public override string ToString() { throw new NoImpl(0x450eaa0); }
}
