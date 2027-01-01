using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerArkOdc
{
    public Dictionary<string, PlayerArkOdcTopic> topics;

    [Rva(0x2250d40)] public PlayerArkOdc() { throw new NoImpl(0x2250d40); }
}
