using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Collider : Component
{
    public bool enabled
    {
        [Rva(0x6f3bc70)] [Visual] get { return default; }
        [Rva(0x6f3bcb0)] [Visual] set { }
    }
    public Rigidbody attachedRigidbody
    {
        [Rva(0x6f3bb80)] [Visual] get { return default; }
    }
    public bool isTrigger
    {
        [Rva(0x6f3bd00)] [Visual] set { }
    }
    public Bounds bounds
    {
        [Rva(0x6f3bc10)] [Visual] get { return default; }
    }
    public PhysicMaterial sharedMaterial
    {
        [Rva(0x6f3bd50)] [Visual] set { }
    }
    [Rva(0x6f3b960)] [Visual] public Vector3 ClosestPoint(Vector3 position) { return default; }
    [Rva(0x6f3ba30)] [Visual] public RaycastHit Raycast(Ray ray, float maxDistance, ref bool hasHit) { return default; }
    [Rva(0x6f3bab0)] [Visual] public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { hitInfo = default; return default; }
    [Rva(0x52c1c0)] [Visual] public Collider() { }
}
