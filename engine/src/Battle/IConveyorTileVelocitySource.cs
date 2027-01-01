using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu.Battle;

public partial interface IConveyorTileVelocitySource
{
    void AccumulateConveyorVelocityForEntity(Entity entity, Tile tile, ref Vector2 sumPerSecond);
}
