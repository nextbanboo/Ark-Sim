using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerHomeTheme
{
    public string selectedId;
    public Dictionary<string, PlayerHomeUnlockStatus> themes;

    [Rva(0x225b230)] public PlayerHomeTheme() { throw new NoImpl(0x225b230); }
}
