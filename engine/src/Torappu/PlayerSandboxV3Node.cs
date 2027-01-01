using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Node
{
    public State state;

    [Rva(0x52acc0)] public PlayerSandboxV3Node() { }

    public enum State
    {
        UNLOCK = 0,
        PLAYED = 1,
        PASSED = 2,
    }
}
