using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuilding
{
    public PlayerBuildingStatus status;
    public Dictionary<string, PlayerBuildingChar> chars;
    public List<int> assist;
    public Dictionary<string, PlayerBuildingRoomSlot> roomSlots;
    public PlayerBuildingRoom rooms;
    public Dictionary<string, PlayerBuildingFurnitureInfo> furniture;
    public Dictionary<string, PlayerBuildingDIYPreset> diyPresetSolutions;
    public PlayerBuildingSolution solution;
    public BuildingMusic music;

    [Rva(0x22525e0)] public PlayerBuilding() { throw new NoImpl(0x22525e0); }

    public partial class PlayerBuildingSolution
    {
        public Dictionary<string, long> furnitureTs;

        [Rva(0x2252030)] public PlayerBuildingSolution() { throw new NoImpl(0x2252030); }
    }
}
