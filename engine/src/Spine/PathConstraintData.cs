using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class PathConstraintData : ConstraintData
{
    public ExposedList<BoneData> bones;
    public SlotData target;
    public PositionMode positionMode;
    public SpacingMode spacingMode;
    public RotateMode rotateMode;
    public float offsetRotation;
    public float position;
    public float spacing;
    public float rotateMix;
    public float translateMix;

    public ExposedList<BoneData> Bones
    {
        [Rva(0x523c40)] get { return bones; }
    }
    public SlotData Target
    {
        [Rva(0x5222c0)] get { return target; }
        [Rva(0x525040)] set { throw new NoImpl(0x525040); }
    }
    public PositionMode PositionMode
    {
        [Rva(0x12a93c0)] get { return positionMode; }
        [Rva(0x166bad0)] set { throw new NoImpl(0x166bad0); }
    }
    public SpacingMode SpacingMode
    {
        [Rva(0x876660)] get { return spacingMode; }
        [Rva(0x876930)] set { throw new NoImpl(0x876930); }
    }
    public RotateMode RotateMode
    {
        [Rva(0xd7d850)] get { return rotateMode; }
        [Rva(0xd7d920)] set { throw new NoImpl(0xd7d920); }
    }
    public float OffsetRotation
    {
        [Rva(0xb7e9d0)] get { return offsetRotation; }
        [Rva(0x18b7590)] set { throw new NoImpl(0x18b7590); }
    }
    public float Position
    {
        [Rva(0xe3a240)] get { return position; }
        [Rva(0x2ba8d50)] set { throw new NoImpl(0x2ba8d50); }
    }
    public float Spacing
    {
        [Rva(0xe3a170)] get { return spacing; }
        [Rva(0x278cfc0)] set { throw new NoImpl(0x278cfc0); }
    }
    public float RotateMix
    {
        [Rva(0x623080)] get { return rotateMix; }
        [Rva(0x20d7550)] set { throw new NoImpl(0x20d7550); }
    }
    public float TranslateMix
    {
        [Rva(0x20d7560)] get { return translateMix; }
        [Rva(0x20d7570)] set { throw new NoImpl(0x20d7570); }
    }
    [Rva(0x643d5c0)] public PathConstraintData(string name) { throw new NoImpl(0x643d5c0); }
    protected PathConstraintData() { } // Placeholder: for subclasses and for loading snapshots
}
