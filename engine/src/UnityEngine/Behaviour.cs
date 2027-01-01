using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UnityEngine;

public partial class Behaviour : Component
{
    public bool enabled
    {
        [Rva(0x6eccec0)] get { return _enabled; }
        [Rva(0x6eccf40)] set { if (_enabled == value) return; _enabled = value; _Life.Enabled?.Invoke(this, value); }
    }
    public bool isActiveAndEnabled
    {
        [Rva(0x6eccf00)] get { return _enabled && _go is not null && _go._inHierarchy; }
    }
    [Rva(0x6ecce70)] public Behaviour() { }
}
