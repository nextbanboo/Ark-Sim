using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerTrainingCamp
{
    public Dictionary<string, PlayerTrainingCampStage> stages;

    [Rva(0x52acc0)] public PlayerTrainingCamp() { }
}
