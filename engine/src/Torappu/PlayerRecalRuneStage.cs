using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRecalRuneStage
{
    public State state;
    public int record;
    public List<string> passedRunes;

    [Rva(0x225cc70)] public PlayerRecalRuneStage() { throw new NoImpl(0x225cc70); }

    public enum State
    {
        NO_PASS = 0,
        PASSED = 1,
    }
}
