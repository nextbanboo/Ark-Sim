using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerEquipment
{
    public ListDict<string, PlayerEquipMission> missions;

    [Rva(0x225a3a0)] public PlayerEquipment() { throw new NoImpl(0x225a3a0); }
}
