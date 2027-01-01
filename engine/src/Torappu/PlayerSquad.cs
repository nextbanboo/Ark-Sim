using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSquad
{
    public int squadId;
    public string name;
    public PlayerSquadItem[] slots;

    [Rva(0x52acc0)] public PlayerSquad() { }
}
