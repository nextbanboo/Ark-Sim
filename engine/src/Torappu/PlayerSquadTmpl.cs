using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSquadTmpl
{
    public int skillIndex;
    public string currentEquip;

    [Rva(0x52acc0)] public PlayerSquadTmpl() { }
}
