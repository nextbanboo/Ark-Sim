using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingRoomSlot
{
    public int level;
    public PlayerRoomSlotState state;
    public BuildingData.RoomType roomId;
    public int[] charInstIds;
    public DateTime completeConstructTime;

    [Rva(0x52acc0)] public PlayerBuildingRoomSlot() { }
}
