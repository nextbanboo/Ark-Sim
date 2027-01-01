using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class PathConstraint : IUpdatable
{
    public const int NONE = -1;
    public const int BEFORE = -2;
    public const int AFTER = -3;
    public const float Epsilon = 9.99999975e-06f;
    public PathConstraintData data;
    public ExposedList<Bone> bones;
    public Slot target;
    public float position;
    public float spacing;
    public float rotateMix;
    public float translateMix;
    public bool active;
    public ExposedList<float> spaces;
    public ExposedList<float> positions;
    public ExposedList<float> world;
    public ExposedList<float> curves;
    public ExposedList<float> lengths;
    public float[] segments;

    public float Position
    {
        [Rva(0x877d80)] get { return position; }
        [Rva(0x877d90)] set { throw new NoImpl(0x877d90); }
    }
    public float Spacing
    {
        [Rva(0xb024d0)] get { return spacing; }
        [Rva(0xb02530)] set { throw new NoImpl(0xb02530); }
    }
    public float RotateMix
    {
        [Rva(0x5398d0)] get { return rotateMix; }
        [Rva(0xb024e0)] set { throw new NoImpl(0xb024e0); }
    }
    public float TranslateMix
    {
        [Rva(0x18b7100)] get { return translateMix; }
        [Rva(0x18b75d0)] set { throw new NoImpl(0x18b75d0); }
    }
    public ExposedList<Bone> Bones
    {
        [Rva(0x523c50)] get { return bones; }
    }
    public Slot Target
    {
        [Rva(0x523c40)] get { return target; }
        [Rva(0x525050)] set { throw new NoImpl(0x525050); }
    }
    public bool Active
    {
        [Rva(0x53ebb0)] get { return active; }
    }
    public PathConstraintData Data
    {
        [Rva(0x52e660)] get { return data; }
    }
    [Rva(0x643fdb0)] public PathConstraint(PathConstraintData data, Skeleton skeleton) { throw new NoImpl(0x643fdb0); }
    [Rva(0x6440310)] public PathConstraint(PathConstraint constraint, Skeleton skeleton) { throw new NoImpl(0x6440310); }
    [Rva(0x643de80)] public void Apply() { throw new NoImpl(0x643de80); }
    [Rva(0x643f260)] public void Update() { throw new NoImpl(0x643f260); }
    [Rva(0x643de90)] public float[] ComputeWorldPositions(PathAttachment path, int spacesCount, bool tangents, bool percentPosition, bool percentSpacing) { throw new NoImpl(0x643de90); }
    [Rva(0x643d900)] public static void AddBeforePosition(float p, float[] temp, int i, float[] output, int o) { throw new NoImpl(0x643d900); }
    [Rva(0x643d6d0)] public static void AddAfterPosition(float p, float[] temp, int i, float[] output, int o) { throw new NoImpl(0x643d6d0); }
    [Rva(0x643db20)] public static void AddCurvePosition(float p, float x1, float y1, float cx1, float cy1, float cx2, float cy2, float x2, float y2, float[] output, int o, bool tangents) { throw new NoImpl(0x643db20); }
    protected PathConstraint() { } // Placeholder: for subclasses and for loading snapshots
}
