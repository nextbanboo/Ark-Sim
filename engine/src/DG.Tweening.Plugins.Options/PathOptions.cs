using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DG.Tweening.Plugins.Options;

public partial struct PathOptions : IPlugOptions
{
    public PathMode mode;
    public OrientType orientType;
    public AxisConstraint lockPositionAxis;
    public AxisConstraint lockRotationAxis;
    public bool isClosedPath;
    public Vector3 lookAtPosition;
    public Transform lookAtTransform;
    public float lookAhead;
    public bool hasCustomForwardDirection;
    public Quaternion forward;
    public bool useLocalPosition;
    public Transform parent;
    public bool isRigidbody;
    public bool isRigidbody2D;
    public bool stableZRotation;
    public Quaternion startupRot;
    public float startupZRot;
    public bool addedExtraStartWp;
    public bool addedExtraEndWp;

    [Rva(0x45138e0)] public void Reset() { throw new NoImpl(0x45138e0); }
}
