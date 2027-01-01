using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Physics2D
{
    public static List<Rigidbody2D> m_LastDisabledRigidbody2D;

    public static PhysicsScene2D defaultPhysicsScene
    {
        [Rva(0x6ea0510)] get { throw new NoImpl(0x6ea0510); }
    }
    public static Vector2 gravity
    {
        [Rva(0x6f39300)] get { throw new NoImpl(0x6f39300); }
    }
    public static bool queriesHitTriggers
    {
        [Rva(0x6f39370)] get { throw new NoImpl(0x6f39370); }
    }
    public static SimulationMode2D simulationMode
    {
        [Rva(0x6f393a0)] get { throw new NoImpl(0x6f393a0); }
        [Rva(0x6f393d0)] set { throw new NoImpl(0x6f393d0); }
    }
    [Rva(0x6f39180)] public static bool Simulate(float step) { throw new NoImpl(0x6f39180); }
    [Rva(0x6f39100)] public static bool Simulate_Internal(PhysicsScene2D physicsScene, float step) { throw new NoImpl(0x6f39100); }
    [Rva(0x6f38f50)] public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction) { throw new NoImpl(0x6f38f50); }
    [Rva(0x6f38bd0)] public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance) { throw new NoImpl(0x6f38bd0); }
    [Rva(0x6f38940)] public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask) { throw new NoImpl(0x6f38940); }
    [Rva(0x6f38db0)] public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth) { throw new NoImpl(0x6f38db0); }
    [Rva(0x6f386a0)] public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth) { throw new NoImpl(0x6f386a0); }
    [Rva(0x6f38840)] public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results) { throw new NoImpl(0x6f38840); }
    [Rva(0x6f38ad0)] public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results, float distance) { throw new NoImpl(0x6f38ad0); }
    [Rva(0x6f38cb0)] public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, float distance) { throw new NoImpl(0x6f38cb0); }
    [Rva(0x6f38310)] public static RaycastHit2D GetRayIntersection(Ray ray, float distance, int layerMask) { throw new NoImpl(0x6f38310); }
    [Rva(0x6f37e90)] public static RaycastHit2D[] GetRayIntersectionAll(Ray ray) { throw new NoImpl(0x6f37e90); }
    [Rva(0x6f37d60)] public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance) { throw new NoImpl(0x6f37d60); }
    [Rva(0x6f37c30)] public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance, int layerMask) { throw new NoImpl(0x6f37c30); }
    [Rva(0x6f37b90)] public static RaycastHit2D[] GetRayIntersectionAll_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask) { throw new NoImpl(0x6f37b90); }
    [Rva(0x6f381f0)] public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results) { throw new NoImpl(0x6f381f0); }
    [Rva(0x6f37fb0)] public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance) { throw new NoImpl(0x6f37fb0); }
    [Rva(0x6f380d0)] public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance, int layerMask) { throw new NoImpl(0x6f380d0); }
    [Rva(0x6f38580)] public static int OverlapCircleNonAlloc(Vector2 point, float radius, Collider2D[] results, int layerMask) { return _Query.Circle(point, radius, results, layerMask); }
    [Rva(0x6f38480)] public static int OverlapAreaNonAlloc(Vector2 pointA, Vector2 pointB, Collider2D[] results, int layerMask) { return _Query.Area(pointA, pointB, results, layerMask); }
    static Physics2D() { } // .cctor 0x6f39230: static data is imported from original memory
    protected Physics2D() { } // Placeholder: for subclasses and for loading snapshots
}
