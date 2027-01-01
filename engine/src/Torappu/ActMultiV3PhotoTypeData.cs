using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3PhotoTypeData
{
    public string photoTypeName;
    public int sortId;
    public string background;
    public string photoDesc;
    public List<ActMultiV3PhotoSlotData> slots;

    [Rva(0x52acc0)] public ActMultiV3PhotoTypeData() { }
}
