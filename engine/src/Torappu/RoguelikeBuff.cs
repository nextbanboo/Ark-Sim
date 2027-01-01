using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class RoguelikeBuff
{
    public string key;
    public Blackboard blackboard;

    [Rva(0x52acc0)] public RoguelikeBuff() { }
}
