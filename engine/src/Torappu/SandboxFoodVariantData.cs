using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxFoodVariantData
{
    public SandboxFoodVariantType type;
    public string name;
    public string usage;

    [Rva(0x52acc0)] public SandboxFoodVariantData() { }
}
