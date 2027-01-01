using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3SubStageRoomConstraint
{
    public Dictionary<string, int> top;
    public Dictionary<string, int> bottom;
    public Dictionary<string, int> left;
    public Dictionary<string, int> right;

    [Rva(0x52acc0)] public SandboxV3SubStageRoomConstraint() { }
}
