using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RoguelikeNodeLine
{
    public int x;
    public int y;
    public HiddenType hidden;
    public bool key;

    [Rva(0x52acc0)] public RoguelikeNodeLine() { }

    public enum HiddenType
    {
        SHOW = 0,
        HIDE = 1,
        APPEAR = 2,
    }
}
