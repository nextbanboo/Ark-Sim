using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerZoneRecordMissionData
{
    public int state;
    public PlayerZoneRecordMissionProcessData process;

    [Rva(0x52acc0)] public PlayerZoneRecordMissionData() { }
}
