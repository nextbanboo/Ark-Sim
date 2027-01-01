using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine;

public partial class EventData
{
    public string name;

    public string Name
    {
        [Rva(0x52e660)] get { return name; }
    }
    public int Int { get; set; }
    public float Float { get; set; }
    public string String { get; set; }
    public string AudioPath { get; set; }
    public float Volume { get; set; }
    public float Balance { get; set; }
    [Rva(0x643a710)] public EventData(string name) { throw new NoImpl(0x643a710); }
    [Rva(0x52e660)] public override string ToString() { return name; }
    protected EventData() { } // Placeholder: for subclasses and for loading snapshots
}
