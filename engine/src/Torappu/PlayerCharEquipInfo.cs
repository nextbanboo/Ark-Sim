using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerCharEquipInfo
{
    public bool hide;
    public bool locked;
    public int level;

    public bool isEquipAvail
    {
        [Rva(0x2252f10)] get { throw new NoImpl(0x2252f10); }
    }
    [Rva(0x52acc0)] public PlayerCharEquipInfo() { }
}
