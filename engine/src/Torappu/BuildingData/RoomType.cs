using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public enum RoomType
    {
        NONE = 0,
        CONTROL = 1,
        POWER = 2,
        MANUFACTURE = 4,
        SHOP = 8,
        DORMITORY = 16,
        MEETING = 32,
        HIRE = 64,
        ELEVATOR = 128,
        CORRIDOR = 256,
        TRADING = 512,
        WORKSHOP = 1024,
        TRAINING = 2048,
        PRIVATE = 4096,
        RECYCLE = 8192,
        FUNCTIONAL = 11902,
        ALL = 16383,
    }
}
