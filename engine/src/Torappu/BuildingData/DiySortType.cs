using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public enum DiySortType
    {
        NONE = 0,
        THEME = 1,
        FURNITURE = 2,
        FURNITURE_IN_THEME = 3,
        RECENT_THEME = 4,
        RECENT_FURNITURE = 5,
        MEETING_THEME = 6,
        MEETING_FURNITURE = 7,
        MEETING_FURNITURE_IN_THEME = 8,
        MEETING_RECENT_THEME = 9,
        MEETING_RECENT_FURNITURE = 10,
    }
}
