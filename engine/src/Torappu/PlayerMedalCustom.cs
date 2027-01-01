using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerMedalCustom
{
    public string currentIndex;
    public Dictionary<string, PlayerMedalCustomLayout> customs;

    [Rva(0x225b8a0)] public PlayerMedalCustom() { throw new NoImpl(0x225b8a0); }
}
