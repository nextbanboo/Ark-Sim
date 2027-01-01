using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class ClippingAttachment : VertexAttachment
{
    public SlotData endSlot;

    public SlotData EndSlot
    {
        [Rva(0x5307e0)] get { return endSlot; }
        [Rva(0x841020)] set { throw new NoImpl(0x841020); }
    }
    [Rva(0x642f910)] public ClippingAttachment(string name) { throw new NoImpl(0x642f910); }
    [Rva(0x642f850)] public override Attachment Copy() { throw new NoImpl(0x642f850); }
    protected ClippingAttachment() { } // Placeholder: for subclasses and for loading snapshots
}
