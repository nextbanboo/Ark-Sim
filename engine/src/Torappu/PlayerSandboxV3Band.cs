using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Band
{
    public int level;
    public List<int> cond;
    public bool badge;

    [Rva(0x52acc0)] public PlayerSandboxV3Band() { }
}
