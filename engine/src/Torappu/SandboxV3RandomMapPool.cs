using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3RandomMapPool
{
    public Dictionary<string, SandboxV3SubStageRoomConstraint> elements;

    [Rva(0x52acc0)] public SandboxV3RandomMapPool() { }
}
