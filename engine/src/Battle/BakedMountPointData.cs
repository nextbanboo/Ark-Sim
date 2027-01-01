using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial class BakedMountPointData
{
    public int bakedStepInterval;
    public int frameCount;
    public float[] trsData;

    [Rva(0x67d250)] public Vector3 GetPosition(int frame) { int b = 0, i = b + 4; bool v0 = trsData[b + 1] == 0f; float x = trsData[i + (v0 ? frame : 0)]; i += v0 ? frameCount : 1; bool v1 = trsData[b + 2] == 0f; float y = trsData[i + (v1 ? frame : 0)]; i += v1 ? frameCount : 1; bool v2 = trsData[b + 3] == 0f; float z = trsData[i + (v2 ? frame : 0)]; return new Vector3(x, y, z); }
    [Rva(0x67d370)] public Quaternion GetRotation(int frame) { int b = (int)trsData[0], i = b + 6; bool v0 = trsData[b + 2] == 0f; float x = trsData[i + (v0 ? frame : 0)]; i += v0 ? frameCount : 1; bool v1 = trsData[b + 3] == 0f; float y = trsData[i + (v1 ? frame : 0)]; i += v1 ? frameCount : 1; bool v2 = trsData[b + 4] == 0f; float z = trsData[i + (v2 ? frame : 0)]; i += v2 ? frameCount : 1; bool v3 = trsData[b + 5] == 0f; float w = trsData[i + (v3 ? frame : 0)]; return new Quaternion(x, y, z, w); }
    [Rva(0x67d580)] public Vector3 GetScale(int frame) { int b = (int)trsData[0] + (int)trsData[(int)trsData[0]+1], i = b + 6; bool v0 = trsData[b + 3] == 0f; float x = trsData[i + (v0 ? frame : 0)]; i += v0 ? frameCount : 1; bool v1 = trsData[b + 4] == 0f; float y = trsData[i + (v1 ? frame : 0)]; i += v1 ? frameCount : 1; bool v2 = trsData[b + 5] == 0f; float z = trsData[i + (v2 ? frame : 0)]; return new Vector3(x, y, z); }
    [Rva(0x52acc0)] public BakedMountPointData() { }
}
