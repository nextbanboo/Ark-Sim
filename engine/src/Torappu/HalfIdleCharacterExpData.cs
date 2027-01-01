using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HalfIdleCharacterExpData
{
    public int level;
    public int exp;

    [Rva(0x52acc0)] public HalfIdleCharacterExpData() { }
}
