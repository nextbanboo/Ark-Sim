using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerEvents
{
    public DateTime building;
    public long status;

    [Rva(0x225a430)] public PlayerEvents() { throw new NoImpl(0x225a430); }
}
