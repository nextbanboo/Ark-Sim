using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Inventory
{
    public Dictionary<string, int> coin;
    public Dictionary<string, int> trap;
    public List<string> cookbook;

    [Rva(0x52acc0)] public PlayerSandboxV3Inventory() { }
}
