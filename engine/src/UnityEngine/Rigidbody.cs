using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Rigidbody : Component
{
    public Vector3 velocity
    {
        [Rva(0x6f40c70)] [Visual] get { return default; }
        [Rva(0x6f41160)] [Visual] set { }
    }
    public Vector3 angularVelocity
    {
        [Rva(0x6f40970)] [Visual] get { return default; }
        [Rva(0x6f40d10)] [Visual] set { }
    }
    public float mass
    {
        [Rva(0x6f40aa0)] [Visual] get { return default; }
    }
    public bool useGravity
    {
        [Rva(0x6f410c0)] [Visual] set { }
    }
    public float maxDepenetrationVelocity
    {
        [Rva(0x6f40f30)] [Visual] set { }
    }
    public bool isKinematic
    {
        [Rva(0x6f40a60)] [Visual] get { return default; }
        [Rva(0x6f40e90)] [Visual] set { }
    }
    public Vector3 centerOfMass
    {
        [Rva(0x6f40a10)] [Visual] get { return default; }
        [Rva(0x6f40db0)] [Visual] set { }
    }
    public bool detectCollisions
    {
        [Rva(0x6f40e00)] [Visual] set { }
    }
    public Vector3 position
    {
        [Rva(0x6f40b30)] [Visual] get { return default; }
        [Rva(0x6f40fd0)] [Visual] set { }
    }
    public Quaternion rotation
    {
        [Rva(0x6f40bd0)] [Visual] get { return default; }
        [Rva(0x6f41070)] [Visual] set { }
    }
    public RigidbodyInterpolation interpolation
    {
        [Rva(0x6f40e50)] [Visual] set { }
    }
    public float maxAngularVelocity
    {
        [Rva(0x6f40ee0)] [Visual] set { }
    }
    [Rva(0x6f407f0)] [Visual] public void MovePosition(Vector3 position) { }
    [Rva(0x6f40890)] [Visual] public void MoveRotation(Quaternion rot) { }
    [Rva(0x6f408e0)] [Visual] public void WakeUp() { }
    [Rva(0x6f40410)] [Visual] public void AddForce(Vector3 force, ForceMode mode) { }
    [Rva(0x6f403c0)] [Visual] public void AddForce(Vector3 force) { }
    [Rva(0x6f40520)] [Visual] public void AddRelativeForce(Vector3 force, ForceMode mode) { }
    [Rva(0x6f404d0)] [Visual] public void AddRelativeForce(Vector3 force) { }
    [Rva(0x6f40740)] [Visual] public void AddTorque(Vector3 torque, ForceMode mode) { }
    [Rva(0x6f406f0)] [Visual] public void AddTorque(Vector3 torque) { }
    [Rva(0x6f40630)] [Visual] public void AddRelativeTorque(Vector3 torque, ForceMode mode) { }
    [Rva(0x6f405e0)] [Visual] public void AddRelativeTorque(Vector3 torque) { }
    [Rva(0x6f402f0)] [Visual] public void AddForceAtPosition(Vector3 force, Vector3 position, ForceMode mode) { }
    [Rva(0x52c1c0)] [Visual] public Rigidbody() { }
}
