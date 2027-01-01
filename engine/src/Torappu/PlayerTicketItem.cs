using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerTicketItem
{
    public long ts;
    public int count;

    [Rva(0x52acc0)] public PlayerTicketItem() { }
}
