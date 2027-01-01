using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class AvatarInfo
{
    public PlayerAvatarType type;
    public string id;

    [Rva(0x52acc0)] public AvatarInfo() { }
}
