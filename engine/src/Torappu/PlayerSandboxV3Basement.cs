using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerSandboxV3Basement
{
    public int level;
    public List<PlayerSandboxV3BasementCond> cond;
    public List<string> wonder;
    public PlayerSandboxV3BaseShop shop;
    public Dictionary<string, List<PlayerSandboxV3BaseBuilding>> building;
    public List<PlayerSandboxV3BaseAnimal> animal;
    public List<List<int>> debris;
    public long score;
    public PlayerSandboxV3Harvest harvest;

    [Rva(0x52acc0)] public PlayerSandboxV3Basement() { }
}
