using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3MapGridPos
{
    public int x;
    public int y;

    [Rva(0x52acc0)] public SandboxV3MapGridPos() { }
    [Rva(0x765880)] public SandboxV3MapGridPos(int x, int y) { throw new NoImpl(0x765880); }
}
