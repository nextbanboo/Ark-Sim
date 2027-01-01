using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV3CookbookData
{
    public string itemId;
    public List<string> attrList;
    public List<string> mainMatList;
    public string itemUsage;
    public string itemName;
    public RuneTable.PackedRuneData runeData;

    [Rva(0x52acc0)] public SandboxV3CookbookData() { }
}
