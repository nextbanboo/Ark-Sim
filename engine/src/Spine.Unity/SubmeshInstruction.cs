using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

public partial struct SubmeshInstruction
{
    public Skeleton skeleton;
    public int startSlot;
    public int endSlot;
    public Material material;
    public bool forceSeparate;
    public int preActiveClippingSlotSource;
    public int rawTriangleCount;
    public int rawVertexCount;
    public int rawFirstVertexIndex;
    public bool hasClipping;

    public int SlotCount
    {
        [Rva(0x877b20)] get { throw new NoImpl(0x877b20); }
    }
    [Rva(0x648c480)] public override string ToString() { throw new NoImpl(0x648c480); }
}
