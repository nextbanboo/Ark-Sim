using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerAvatarBlock
{
    public long ts;
    public string src;

    [Rva(0x52acc0)] public PlayerAvatarBlock() { }
}
