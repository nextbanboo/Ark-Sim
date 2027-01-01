using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3TitleData
{
    public int order;
    public string titleDesc;
    public bool isBack;

    [Rva(0x52acc0)] public ActMultiV3TitleData() { }
}
