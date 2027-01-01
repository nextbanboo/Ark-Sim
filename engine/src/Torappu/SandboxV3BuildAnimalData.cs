using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3BuildAnimalData
{
    public string itemId;
    public string enemyId;
    public bool isLegend;
    public bool isShiny;

    [Rva(0x52acc0)] public SandboxV3BuildAnimalData() { }
}
