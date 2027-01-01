using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3CookSpiceData
{
    public string itemId;
    public string buffDesc;
    public SandboxFoodAttribute attrType;
    public RuneTable.PackedRuneData runeData;

    [Rva(0x52acc0)] public SandboxV3CookSpiceData() { }
}
