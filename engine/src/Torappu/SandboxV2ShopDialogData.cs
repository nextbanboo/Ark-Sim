using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SandboxV2ShopDialogData
{
    public Dictionary<string, List<string>> seasonDialogs;
    public List<string> afterBuyDialogs;
    public List<string> shopEmptyDialogs;

    [Rva(0x2577520)] public SandboxV2ShopDialogData() { throw new NoImpl(0x2577520); }
}
