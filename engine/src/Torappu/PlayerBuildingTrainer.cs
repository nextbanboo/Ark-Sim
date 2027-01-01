using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingTrainer
{
    public PlayerBuildingTrainerState state;
    public int charInstId;

    [Rva(0x52acc0)] public PlayerBuildingTrainer() { }
}
