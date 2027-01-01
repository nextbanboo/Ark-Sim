using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingManufacture
{
    public PlayerBuildingManufactureBuff buff;
    public PlayerRoomState state;
    public string formulaId;
    public int remainSolutionCnt;
    public int outputSolutionCnt;
    public DateTime lastUpdateTime;
    public double processPoint;
    public long saveTime;
    public DateTime completeWorkTime;
    public int capacity;
    public int apCost;
    public BuildingBuffDisplay display;
    public List<List<int>> presetQueue;

    [Rva(0x2251780)] public PlayerBuildingManufacture() { throw new NoImpl(0x2251780); }
}
