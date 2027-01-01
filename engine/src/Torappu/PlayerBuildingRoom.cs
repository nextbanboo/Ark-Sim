using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingRoom
{
    public ListDict<string, PlayerBuildingManufacture> manufact;
    public ListDict<string, PlayerBuildingShop> shop;
    public ListDict<string, PlayerBuildingPower> power;
    public ListDict<string, PlayerBuildingControl> control;
    public ListDict<string, PlayerBuildingMeeting> meeting;
    public ListDict<string, PlayerBuildingHire> hire;
    public ListDict<string, PlayerBuildingDormitory> dorm;
    public ListDict<string, PlayerBuildingPrivate> privateDorm;
    public ListDict<string, PlayerBuildingTraining> training;
    public ListDict<string, PlayerBuildingWorkshop> workshop;
    public ListDict<string, PlayerBuildingTrading> trading;
    public ListDict<string, PlayerBuildingRecycle> recycle;

    [Rva(0x2251bb0)] public PlayerBuildingRoom() { throw new NoImpl(0x2251bb0); }
}
