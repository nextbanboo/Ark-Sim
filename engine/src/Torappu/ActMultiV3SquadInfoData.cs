using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3SquadInfoData
{
    public string id;
    public int sortId;
    public string name;
    public ActMultiV3MapModeType modeType;

    [Rva(0x52acc0)] public ActMultiV3SquadInfoData() { }
}
