using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerMedal
{
    public Dictionary<string, PlayerPerMedal> medals;
    public PlayerMedalCustom custom;

    [Rva(0x225b930)] public PlayerMedal() { throw new NoImpl(0x225b930); }
}
