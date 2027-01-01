using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerFormulaUnlockRecord
{
    public Dictionary<string, int> manufacture;
    public Dictionary<string, int> workshop;

    [Rva(0x225a7d0)] public PlayerFormulaUnlockRecord() { throw new NoImpl(0x225a7d0); }
}
