using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingFurniturePositionInfo
{
    public string id;
    public PlayerBuildingGridPosition coordinate;

    [Rva(0x52acc0)] public PlayerBuildingFurniturePositionInfo() { }
}
