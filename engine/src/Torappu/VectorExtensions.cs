using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public static partial class VectorExtensions
{
    [Rva(0x6a56800)] public static Vector3 Inverse(Vector3 self) { throw new NoImpl(0x6a56800); }
    [Rva(0x6a567a0)] public static Vector3 GetScaled(Vector3 self, Vector3 other1) { return new Vector3(other1.x*self.x,other1.y*self.y,other1.z*self.z); }
    [Rva(0x6a566a0)] public static Vector3 GetScaled(Vector3 self, Vector3 other1, Vector3 other2) { return new Vector3(other1.x*self.x*other2.x,other1.y*self.y*other2.y,other1.z*self.z*other2.z); }
    [Rva(0x6a56710)] public static Vector3 GetScaled(Vector3 self, Vector3 other1, Vector3 other2, Vector3 other3) { return new Vector3(other1.x*self.x*other2.x*other3.x,other1.y*self.y*other2.y*other3.y,other1.z*self.z*other2.z*other3.z); }
    [Rva(0x6a568a0)] public static bool IsVisible(Vector3 self) { throw new NoImpl(0x6a568a0); }
}
