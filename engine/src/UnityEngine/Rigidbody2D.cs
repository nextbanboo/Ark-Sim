using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public sealed partial class Rigidbody2D : Component
{
    public Vector2 position
    {
        [Rva(0x6f3b1a0)] set { throw new NoImpl(0x6f3b1a0); }
    }
    public float rotation
    {
        [Rva(0x6f3b1e0)] set { throw new NoImpl(0x6f3b1e0); }
    }
    public Vector2 velocity
    {
        [Rva(0x6f3b020)] get { _Need(0x6f3b020); return _velocity; }
        [Rva(0x6f3b2c0)] set { _Need(0x6f3b2c0); if (_type == 2) return; _velocity = value; if (value.x * value.x + value.y * value.y > 0f) _asleep = false; }
    }
    public float mass
    {
        [Rva(0x6f3af90)] get { _Need(0x6f3af90); return _mass; }
    }
    public float gravityScale
    {
        [Rva(0x6f3b0b0)] set { _Need(0x6f3b0b0); _gravity = value; }
    }
    public RigidbodyType2D bodyType
    {
        [Rva(0x6f3af10)] get { _Need(0x6f3af10); return (RigidbodyType2D)_type; }
        [Rva(0x6f3b070)] set { throw new NoImpl(0x6f3b070); }
    }
    public bool isKinematic
    {
        [Rva(0x6f3af50)] get { throw new NoImpl(0x6f3af50); }
        [Rva(0x6f3b100)] set { throw new NoImpl(0x6f3b100); }
    }
    public RigidbodySleepMode2D sleepMode
    {
        [Rva(0x6f3b230)] set { _Need(0x6f3b230); _sleepMode = (int)value; }
    }
    [Rva(0x6f3ae50)] public void MovePosition(Vector2 position) { throw new NoImpl(0x6f3ae50); }
    [Rva(0x6f3adc0)] public bool IsSleeping() { _Need(0x6f3adc0); return _asleep; }
    [Rva(0x6f3ae90)] public void Sleep() { _Need(0x6f3ae90); _asleep = true; _velocity = default; _angular = 0f; }
    [Rva(0x6f3aed0)] public void WakeUp() { _Need(0x6f3aed0); _asleep = false; }
    [Rva(0x6f3ad20)] public void AddForce(Vector2 force, ForceMode2D mode)
    { // 0xb61440 in the engine
        _Need(0x6f3ad20); if (_type != 0 || !_go._inHierarchy || !_simulated) return; _asleep = false;
        if (mode == ForceMode2D.Force) _force = new Vector2(force.x + _force.x, force.y + _force.y);
        else { float inv = 1f / _mass; _velocity = new Vector2(force.x * inv + _velocity.x, force.y * inv + _velocity.y); }
    }
    [Rva(0x6f3ad70)] public int GetAttachedColliders(Collider2D[] results) { _Need(0x6f3ad70); return _Attached(results); }
    [Rva(0x6f3ad70)] public int GetAttachedCollidersArray_Internal(Collider2D[] results) { _Need(0x6f3ad70); return _Attached(results); }
    [Rva(0x52c1c0)] public Rigidbody2D() { }
}
