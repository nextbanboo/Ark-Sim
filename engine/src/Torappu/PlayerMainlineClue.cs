using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerMainlineClue
{
    public bool unlock;
    public Dictionary<string, int> state;
    public Dictionary<string, int> reward;

    [Rva(0x225b560)] public PlayerMainlineClue() { throw new NoImpl(0x225b560); }
}
