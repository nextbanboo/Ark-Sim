using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class BoundingBoxAttachment : VertexAttachment
{
    [Rva(0x642f7f0)] public BoundingBoxAttachment(string name) { throw new NoImpl(0x642f7f0); }
    [Rva(0x642f740)] public override Attachment Copy() { throw new NoImpl(0x642f740); }
    protected BoundingBoxAttachment() { } // Placeholder: for subclasses and for loading snapshots
}
