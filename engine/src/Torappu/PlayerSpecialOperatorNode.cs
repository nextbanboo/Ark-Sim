using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSpecialOperatorNode
{
    public string id;
    public State state;
    public string type;

    [Rva(0x52acc0)] public PlayerSpecialOperatorNode() { }

    public enum State
    {
        LOCK = 0,
        CONFIRMED = 1,
    }
}
