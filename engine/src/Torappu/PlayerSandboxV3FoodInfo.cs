using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3FoodInfo
{
    public string id;
    public List<string> sub;

    [Rva(0x52acc0)] public PlayerSandboxV3FoodInfo() { }
}
