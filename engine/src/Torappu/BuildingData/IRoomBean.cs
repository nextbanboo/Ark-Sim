using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torappu;

public partial class BuildingData
{
    public partial interface IRoomBean
    {
        object GetPhaseParam(int phase);
    }
}
