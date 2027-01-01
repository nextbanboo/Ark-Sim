using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerTrainingCampStage
{
    public string stageId;
    public int state;
    public long rts;

    [Rva(0x52acc0)] public PlayerTrainingCampStage() { }
}
