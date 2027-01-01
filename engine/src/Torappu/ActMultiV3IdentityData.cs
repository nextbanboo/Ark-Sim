using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3IdentityData
{
    public string id;
    public int sortId;
    public string picId;
    public ActMultiV3IdentityType type;
    public int maxNum;
    public string color;

    [Rva(0x52acc0)] public ActMultiV3IdentityData() { }
}
