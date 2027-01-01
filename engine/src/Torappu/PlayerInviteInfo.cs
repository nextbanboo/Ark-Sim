using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerInviteInfo
{
    public string uid;
    public int idx;
    public long ts;
    public List<string> msg;

    [Rva(0x52acc0)] public PlayerInviteInfo() { }
}
