using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSkins
{
    public ListDict<string, int> characterSkins;
    public ListDict<string, long> skinTs;
    public ListDict<string, bool> skinSp;

    [Rva(0x225fc20)] public PlayerSkins() { throw new NoImpl(0x225fc20); }
}
