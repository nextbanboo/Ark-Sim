using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingTraining
{
    public PlayerBuildingTrainingBuff buff;
    public DateTime lastUpdateTime;
    public PlayerBuildingTrainer trainer;
    public PlayerBuildingTrainee trainee;
    public DateTime completeWorkTime;

    [Rva(0x2252230)] public PlayerBuildingTraining() { throw new NoImpl(0x2252230); }
}
