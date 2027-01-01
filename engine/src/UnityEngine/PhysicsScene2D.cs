using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial struct PhysicsScene2D : IEquatable<PhysicsScene2D>
{
    public int m_Handle;

    [Rva(0x6f3a590)] public override string ToString() { throw new NoImpl(0x6f3a590); }
    [Rva(0x6e752e0)] public override int GetHashCode() { throw new NoImpl(0x6e752e0); }
    [Rva(0x6f39570)] public override bool Equals(object other) { throw new NoImpl(0x6f39570); }
    [Rva(0x6e94fc0)] public bool Equals(PhysicsScene2D other) { throw new NoImpl(0x6e94fc0); }
    [Rva(0x6f3a370)] public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask) { throw new NoImpl(0x6f3a370); }
    [Rva(0x6f3a4b0)] public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { throw new NoImpl(0x6f3a4b0); }
    [Rva(0x6f3a1b0)] public static RaycastHit2D Raycast_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { throw new NoImpl(0x6f3a1b0); }
    [Rva(0x6f3a230)] public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { throw new NoImpl(0x6f3a230); }
    [Rva(0x6f39fd0)] public static int RaycastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { throw new NoImpl(0x6f39fd0); }
    [Rva(0x6f3a2d0)] public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { throw new NoImpl(0x6f3a2d0); }
    [Rva(0x6f3a0c0)] public static int RaycastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { throw new NoImpl(0x6f3a0c0); }
    [Rva(0x6f397c0)] public RaycastHit2D GetRayIntersection(Ray ray, float distance, int layerMask) { throw new NoImpl(0x6f397c0); }
    [Rva(0x6f39740)] public static RaycastHit2D GetRayIntersection_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask) { throw new NoImpl(0x6f39740); }
    [Rva(0x6f398f0)] public int GetRayIntersection(Ray ray, float distance, RaycastHit2D[] results, int layerMask) { throw new NoImpl(0x6f398f0); }
    [Rva(0x6f39660)] public static int GetRayIntersectionArray_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask, RaycastHit2D[] results) { throw new NoImpl(0x6f39660); }
    [Rva(0x6f39e10)] public int OverlapCircle(Vector2 point, float radius, ContactFilter2D contactFilter, Collider2D[] results) { throw new NoImpl(0x6f39e10); }
    [Rva(0x6f39da0)] public static int OverlapCircleArray_Internal(PhysicsScene2D physicsScene, Vector2 point, float radius, ContactFilter2D contactFilter, Collider2D[] results) { throw new NoImpl(0x6f39da0); }
    [Rva(0x6f39c90)] public int OverlapBox(Vector2 point, Vector2 size, float angle, ContactFilter2D contactFilter, Collider2D[] results) { throw new NoImpl(0x6f39c90); }
    [Rva(0x6f39c10)] public static int OverlapBoxArray_Internal(PhysicsScene2D physicsScene, Vector2 point, Vector2 size, float angle, ContactFilter2D contactFilter, Collider2D[] results) { throw new NoImpl(0x6f39c10); }
    [Rva(0x6f39b50)] public int OverlapArea(Vector2 pointA, Vector2 pointB, ContactFilter2D contactFilter, Collider2D[] results) { throw new NoImpl(0x6f39b50); }
    [Rva(0x6f399d0)] public int OverlapAreaToBoxArray_Internal(Vector2 pointA, Vector2 pointB, ContactFilter2D contactFilter, Collider2D[] results) { throw new NoImpl(0x6f399d0); }
    [Rva(0x6f36880)] public static int OverlapCollider(Collider2D collider, ContactFilter2D contactFilter, List<Collider2D> results) { throw new NoImpl(0x6f36880); }
    [Rva(0x6f39f00)] public static int OverlapColliderList_Internal(Collider2D collider, ContactFilter2D contactFilter, List<Collider2D> results) { throw new NoImpl(0x6f39f00); }
}
