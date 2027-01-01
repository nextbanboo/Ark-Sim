using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingControlBuff
{
    public Global global;

    [Rva(0x2251570)] public PlayerBuildingControlBuff() { throw new NoImpl(0x2251570); }

    public partial class Global
    {
        public int apCost;

        [Rva(0x52acc0)] public Global() { }
    }
}
