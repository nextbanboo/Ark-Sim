using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerRetroBlock
{
    public bool locked;
    public bool open;

    [Rva(0x52acc0)] public PlayerRetroBlock() { }
}
