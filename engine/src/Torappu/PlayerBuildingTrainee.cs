using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingTrainee
{
    public PlayerBuildingTraineeState state;
    public int charInstId;
    public double processPoint;
    public float speed;
    public int targetSkill;

    [Rva(0x52acc0)] public PlayerBuildingTrainee() { }
}
