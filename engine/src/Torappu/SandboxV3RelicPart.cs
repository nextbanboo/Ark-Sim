using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3RelicPart
{
    public string key;
    public string selector;
    public bool allowMultiple;
    public Blackboard blackboard;

    [Rva(0x52acc0)] public SandboxV3RelicPart() { }
}
