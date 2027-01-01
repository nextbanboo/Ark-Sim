using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingTrading
{
    public PlayerBuildingTradingBuff buff;
    public PlayerRoomState state;
    public DateTime lastUpdateTime;
    public BuildingData.OrderType strategy;
    public int stockLimit;
    public int apCost;
    public List<PlayerBuildingTradingOrder> stock;
    public PlayerBuildingTradingNext next;
    public BuildingBuffDisplay display;
    public List<List<int>> presetQueue;

    [Rva(0x2252170)] public PlayerBuildingTrading() { throw new NoImpl(0x2252170); }
}
