using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingShopStock
{
    public float buffSpeed;
    public PlayerRoomState state;
    public string formulaId;
    public int itemCnt;
    public double processPoint;
    public DateTime lastUpdateTime;
    public long saveTime;
    public DateTime completeWorkTime;

    [Rva(0x52acc0)] public PlayerBuildingShopStock() { }
}
