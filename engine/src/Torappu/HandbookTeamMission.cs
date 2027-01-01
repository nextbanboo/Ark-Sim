using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class HandbookTeamMission
{
    public string id;
    public int sort;
    public string powerId;
    public string powerName;
    public ItemBundle item;
    public int favorPoint;

    [Rva(0x52acc0)] public HandbookTeamMission() { }
}
