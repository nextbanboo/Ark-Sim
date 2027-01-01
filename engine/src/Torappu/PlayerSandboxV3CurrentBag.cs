using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3CurrentBag
{
    public Dictionary<string, int> coin;
    public Dictionary<string, int> material;
    public List<string> relic;
    public List<string> recipe;
    public Dictionary<string, int> trap;

    [Rva(0x52acc0)] public PlayerSandboxV3CurrentBag() { }
}
