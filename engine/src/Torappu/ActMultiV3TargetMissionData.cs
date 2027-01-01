using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class ActMultiV3TargetMissionData
{
    public string id;
    public int sortId;
    public string title;
    public string battleDesc;
    public string description;

    [Rva(0x52acc0)] public ActMultiV3TargetMissionData() { }
}
