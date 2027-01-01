using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class PlayerBuildingDIYSolution
{
    public string wallPaper;
    public string floor;
    public List<PlayerBuildingFurniturePositionInfo> carpet;
    public List<PlayerBuildingFurniturePositionInfo> other;

    [Rva(0x22516c0)] public PlayerBuildingDIYSolution() { throw new NoImpl(0x22516c0); }
}
