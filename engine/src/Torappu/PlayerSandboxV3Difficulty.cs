using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Difficulty
{
    public State state;
    public List<bool> cond;

    [Rva(0x52acc0)] public PlayerSandboxV3Difficulty() { }

    public enum State
    {
        LOCK = 0,
        UNLOCK = 1,
        PASSED = 2,
    }
}
