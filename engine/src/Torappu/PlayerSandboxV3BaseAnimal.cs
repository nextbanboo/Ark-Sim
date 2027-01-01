using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3BaseAnimal
{
    public List<int> pos;
    public Dictionary<string, int> enemy;

    [Rva(0x52acc0)] public PlayerSandboxV3BaseAnimal() { }
}
