using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public abstract partial class ConstraintData
{
    public string name;
    public int order;
    public bool skinRequired;

    public string Name
    {
        [Rva(0x52e660)] get { return name; }
    }
    public int Order
    {
        [Rva(0x52cd30)] get { return order; }
        [Rva(0x52ce50)] set { throw new NoImpl(0x52ce50); }
    }
    public bool SkinRequired
    {
        [Rva(0x1af60e0)] get { return skinRequired; }
        [Rva(0x1af6100)] set { throw new NoImpl(0x1af6100); }
    }
    [Rva(0x643a670)] public ConstraintData(string name) { throw new NoImpl(0x643a670); }
    [Rva(0x52e660)] public override string ToString() { return name; }
    protected ConstraintData() { } // Placeholder: for subclasses and for loading snapshots
}
