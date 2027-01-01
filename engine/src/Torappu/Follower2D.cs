using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class Follower2D : MonoBehaviour
{
    public Vector2 _moveThreshold;
    public bool _inactiveWhenUnFollow;
    public bool _followOnce;
    public Transform _targetOnStart;
    public Transform m_target;
    public Vector2 m_offset;
    public Vector2 m_lastPos;

    [Rva(0x1e3fc90)] public void Follow(Transform target, Vector2 offset) { throw new NoImpl(0x1e3fc90); }
    [Rva(0x1e3fe70)] public void UnFollow(Transform target) { throw new NoImpl(0x1e3fe70); }
    [Rva(0x1e3ff20)] public void UnFollow() { throw new NoImpl(0x1e3ff20); }
    [Rva(0x1e3ff70)] public void UpdatePosition() { throw new NoImpl(0x1e3ff70); }
    [Rva(0x1e40080)] public Vector2 _GetTargetPosition() { throw new NoImpl(0x1e40080); }
    [Rva(0x1e400e0)] public void _SetPosition(Vector2 pos) { throw new NoImpl(0x1e400e0); }
    [Rva(0x1e400c0)] public float _GetValue(float newVal, float oldVal, float threshold) { throw new NoImpl(0x1e400c0); }
    [Rva(0x1e3ff70)] public void Update() { throw new NoImpl(0x1e3ff70); }
    [Rva(0x1e3fd30)] public void Start() { throw new NoImpl(0x1e3fd30); }
    [Rva(0x1e40170)] public Follower2D() { throw new NoImpl(0x1e40170); }
}
