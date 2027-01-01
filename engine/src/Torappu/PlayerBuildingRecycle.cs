using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingRecycle
{
    public PlayerBuildingRecycleBuff buff;
    public PlayerRoomState state;
    public DateTime lastUpdateTime;
    public DateTime completeWorkTime;
    public List<ItemBundle> productList;
    public int capacity;
    public double processedPoint;
    public double totalPoint;
    public int boostRemainTime;
    public float totalSpeed;
    public string poolId;
    public BuildingBuffDisplay display;
    public List<List<int>> presetQueue;

    [Rva(0x2251b30)] public PlayerBuildingRecycle() { throw new NoImpl(0x2251b30); }
}
