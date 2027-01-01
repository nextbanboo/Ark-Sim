using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class SubProfessionData
{
    public string subProfessionId;
    public string subProfessionName;
    public int subProfessionCatagory;

    [Rva(0x52acc0)] public SubProfessionData() { }
}
