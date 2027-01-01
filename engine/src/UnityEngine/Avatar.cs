using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Avatar : Object
{
    public bool isValid
    {
        [Rva(0x6e8d2e0)] [Visual] get { return default; }
    }
    public bool isHuman
    {
        [Rva(0x6e8d2a0)] [Visual] get { return default; }
    }
    public HumanDescription humanDescription
    {
        [Rva(0x6e8d240)] [Visual] get { return default; }
    }
    [Rva(0x6e8d1a0)] [Visual] public Avatar() { }
    [Rva(0x6e8d0f0)] [Visual] public void SetMuscleMinMax(int muscleId, float min, float max) { }
    [Rva(0x6e8d150)] [Visual] public void SetParameter(int parameterId, float value) { }
    [Rva(0x6e8c910)] [Visual] public float GetAxisLength(int humanId) { return default; }
    [Rva(0x6e8cac0)] [Visual] public Quaternion GetPreRotation(int humanId) { return default; }
    [Rva(0x6e8ca20)] [Visual] public Quaternion GetPostRotation(int humanId) { return default; }
    [Rva(0x6e8cb60)] [Visual] public Quaternion GetZYPostQ(int humanId, Quaternion parentQ, Quaternion q) { return default; }
    [Rva(0x6e8cc30)] [Visual] public Quaternion GetZYRoll(int humanId, Vector3 uvw) { return default; }
    [Rva(0x6e8c980)] [Visual] public Vector3 GetLimitSign(int humanId) { return default; }
    [Rva(0x6e8ccf0)] [Visual] public float Internal_GetAxisLength(int humanId) { return default; }
    [Rva(0x6e8cee0)] [Visual] public Quaternion Internal_GetPreRotation(int humanId) { return default; }
    [Rva(0x6e8ce30)] [Visual] public Quaternion Internal_GetPostRotation(int humanId) { return default; }
    [Rva(0x6e8cfa0)] [Visual] public Quaternion Internal_GetZYPostQ(int humanId, Quaternion parentQ, Quaternion q) { return default; }
    [Rva(0x6e8d080)] [Visual] public Quaternion Internal_GetZYRoll(int humanId, Vector3 uvw) { return default; }
    [Rva(0x6e8cd80)] [Visual] public Vector3 Internal_GetLimitSign(int humanId) { return default; }
}
