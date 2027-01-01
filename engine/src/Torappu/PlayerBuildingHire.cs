using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingHire
{
    public PlayerBuildingHireBuff buff;
    public int recruitSlotId;
    public PlayerBuildingHiringState state;
    public double processPoint;
    public float speed;
    public DateTime lastUpdateTime;
    public int refreshCount;
    public DateTime completeWorkTime;
    public List<List<int>> presetQueue;

    [Rva(0x52acc0)] public PlayerBuildingHire() { }
}
