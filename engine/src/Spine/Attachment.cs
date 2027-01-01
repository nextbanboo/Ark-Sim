using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public abstract partial class Attachment
{
    public string Name { get; set; }
    [Rva(0x642f6a0)] public Attachment(string name) { throw new NoImpl(0x642f6a0); }
    [Rva(0x52e660)] public override string ToString() { return Name; }
    public abstract Attachment Copy();
    protected Attachment() { } // Placeholder: for subclasses and for loading snapshots
}
